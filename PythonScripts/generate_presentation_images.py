#!/usr/bin/env python3
"""
MIND2DECK - PRESENTATION IMAGE GENERATION
Converts presentation slides into AI-generated visuals
"""

import sys
import json
import argparse
import logging
import time
from pathlib import Path
from typing import List, Dict, Optional
from datetime import datetime

logging.basicConfig(level=logging.INFO, format='[%(levelname)s] %(message)s')
logger = logging.getLogger(__name__)

# Import image generation functions
try:
    from generate_image import (
        generate_image,
        ensure_folders,
        get_device_info,
        STYLE_PRESETS,
        ASPECT_RATIOS
    )
except ImportError:
    logger.error("Could not import generate_image. Make sure generate_image.py is in the same directory.")
    sys.exit(1)

OUTPUT_FOLDER = Path(__file__).parent.parent / "wwwroot" / "GeneratedImages"

class PresentationImageGenerator:
    """Generate images for presentation slides"""
    
    def __init__(self, presentation_data: Dict):
        self.presentation = presentation_data
        self.slides = presentation_data.get("slides", [])
        self.device_info = get_device_info()
        self.generated_images = {}
        
    def create_slide_prompt(self, slide: Dict, index: int) -> tuple[str, str]:
        """Create enhanced slide prompt with topic context"""
        title = slide.get("title", f"Slide {index + 1}")
        content = slide.get("content", "")
        presentation_topic = self.presentation.get("topic", "")
        
        # Topic-first structure for relevance
        topic_context = presentation_topic if presentation_topic else "business presentation"
        
        # Summarize content
        content_summary = ""
        if content:
            # Simple summarization: take first two sentences
            sentences = content.split('.')[:2]
            content_summary = '. '.join([s.strip() for s in sentences if s.strip()])[:120]
        
        main_prompt = f"{title}"
        if content_summary:
            main_prompt += f": {content_summary}"
        
        return main_prompt, topic_context
        
    def select_style(self, index: int) -> str:
        style_options = ["professional", "creative", "technical", "minimal"]
        return style_options[index % len(style_options)]
    
    def generate_slide_images(
        self,
        max_slides: Optional[int] = None,
        quality: str = "standard",
        aspect_ratio: str = "16:9"
    ) -> Dict[str, str]:
        
        ensure_folders()
        
        if max_slides is None:
            max_slides = len(self.slides)
        else:
            max_slides = min(max_slides, len(self.slides))
        
        logger.info(f"Processing {max_slides} slides...")
        
        results = {}
        successful = 0
        failed = 0
        
        for i, slide in enumerate(self.slides[:max_slides]):
            try:
                main_prompt, topic_context = self.create_slide_prompt(slide, i)
                style = self.select_style(i)
                
                # Generate filename
                timestamp = datetime.now().strftime("%Y%m%d_%H%M%S")
                output_filename = f"presentation_{self.presentation.get('id', 'unknown')}_slide{i+1}_{timestamp}.png"
                
                logger.info(f"Generating image for slide {i + 1}: {main_prompt[:50]}...")
                result = generate_image(
                    prompt=main_prompt,
                    style=style,
                    aspect_ratio=aspect_ratio,
                    quality=quality,
                    output_filename=output_filename,
                    topic_context=topic_context
                )
                
                if result:
                    results[str(i)] = result
                    successful += 1
                else:
                    failed += 1
                    results[str(i)] = None
                    
            except Exception as e:
                logger.error(f"Error processing slide {i + 1}: {e}")
                failed += 1
                results[str(i)] = None
        
        self.generated_images = results
        return results
    
    def get_summary(self) -> Dict:
        return {
            "presentation_id": self.presentation.get("id"),
            "presentation_title": self.presentation.get("title"),
            "total_slides": len(self.slides),
            "generated_images": self.generated_images,
            "successful_count": sum(1 for v in self.generated_images.values() if v),
            "failed_count": sum(1 for v in self.generated_images.values() if not v),
            "timestamp": datetime.now().isoformat()
        }

def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--json", required=True)
    parser.add_argument("--max-slides", type=int)
    parser.add_argument("--quality", default="standard")
    parser.add_argument("--aspect-ratio", default="16:9")
    parser.add_argument("--output-json")
    
    args = parser.parse_args()
    
    try:
        with open(args.json, 'r', encoding='utf-8') as f:
            presentation_data = json.load(f)
    except Exception as e:
        logger.error(f"Failed to load JSON: {e}")
        sys.exit(1)
    
    generator = PresentationImageGenerator(presentation_data)
    results = generator.generate_slide_images(
        max_slides=args.max_slides,
        quality=args.quality,
        aspect_ratio=args.aspect_ratio
    )
    
    if args.output_json:
        try:
            summary = generator.get_summary()
            with open(args.output_json, 'w', encoding='utf-8') as f:
                json.dump(summary, f, indent=2)
        except Exception as e:
            logger.error(f"Failed to save results: {e}")
    
    successful = sum(1 for v in results.values() if v)
    if successful > 0:
        print(f"SUCCESS: {successful} images generated")
        sys.exit(0)
    else:
        print("FAILED: No images generated")
        sys.exit(1)

if __name__ == "__main__":
    main()
