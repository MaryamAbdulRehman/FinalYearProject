#!/usr/bin/env python3
"""
MIND2DECK - IMAGE GENERATION SERVICE
Uses Pollinations.ai API - Free, No Login Required
"""

import sys
import os
import argparse
import logging
import requests
import time
from pathlib import Path
from urllib.parse import quote
from PIL import Image, ImageDraw, ImageFont

# ========== LOGGING SETUP ==========
logging.basicConfig(level=logging.INFO, format='[%(levelname)s] %(message)s')
logger = logging.getLogger(__name__)

# ========== CONFIGURATION ==========
OUTPUT_FOLDER = Path(__file__).parent.parent / "wwwroot" / "GeneratedImages"
STYLE_PRESETS = {
    "professional": "professional corporate photography, clean studio lighting, business setting, high-resolution",
    "creative": "creative digital art, vibrant colors, imaginative concept, stunning illustration",
    "realistic": "photorealistic, cinematic quality, sharp focus, natural lighting, highly detailed",
    "minimal": "minimalist design, clean background, elegant, simple composition",
    "technical": "technical diagram, blueprint style, precise infographic, clean lines",
    "casual": "casual lifestyle photography, warm lighting, authentic, friendly",
    "education": "educational illustration, clear diagrams, informative visuals",
}

ASPECT_RATIOS = {
    "16:9": (1280, 720),
    "1:1": (1024, 1024),
    "4:3": (1024, 768),
    "9:16": (720, 1280),
    "21:9": (1344, 576),
    "3:4": (768, 1024)
}

def ensure_folders():
    """Create output directory if needed"""
    OUTPUT_FOLDER.mkdir(parents=True, exist_ok=True)

def generate_with_pollinations(prompt: str, style: str, output_path: Path, aspect_ratio: str = "16:9", seed: int = 42) -> bool:
    """Generate image using Pollinations.ai API - Completely free, no authentication needed"""

    # Enhance prompt with style
    style_preset = STYLE_PRESETS.get(style.lower(), STYLE_PRESETS["professional"])
    enhanced_prompt = f"{prompt}, {style_preset}, 8k resolution, professional photography"
    encoded_prompt = quote(enhanced_prompt, safe='')

    # Get dimensions from aspect ratio
    width, height = ASPECT_RATIOS.get(aspect_ratio, (1280, 720))

    # Try multiple models and attempts
    models = ["flux", "flux-pro", "sana"]

    for model in models:
        for attempt in range(3):
            try:
                logger.info(f"🎨 Generating with {model} (Attempt {attempt+1}/3)...")

                current_seed = seed + (attempt * 100)
                url = f"https://image.pollinations.ai/prompt/{encoded_prompt}?width={width}&height={height}&model={model}&nologo=true&seed={current_seed}&enhance=true"

                response = requests.get(url, timeout=45)
                content_size = len(response.content) if response.content else 0

                logger.info(f"Response: {response.status_code}, Size: {content_size} bytes")

                # Successful image (usually > 5KB)
                if response.status_code == 200 and content_size > 5000:
                    with open(output_path, 'wb') as f:
                        f.write(response.content)
                    logger.info(f"✅ Success! Generated with {model} ({content_size} bytes)")
                    return True

                # Rate limit - exponential backoff
                if response.status_code in [429, 402]:
                    wait_time = 3 * (2 ** attempt)
                    logger.warning(f"⚠️ Rate limited. Waiting {wait_time}s...")
                    time.sleep(wait_time)
                    continue

                # Server errors - retry
                if response.status_code in [500, 502, 503, 504]:
                    wait_time = 2 * (2 ** attempt)
                    logger.warning(f"⚠️ Server error {response.status_code}. Retrying in {wait_time}s...")
                    time.sleep(wait_time)
                    continue

            except requests.Timeout:
                logger.warning(f"⏱️ Timeout. Retrying...")
                time.sleep(2)
                continue
            except Exception as e:
                logger.error(f"Error: {e}")
                time.sleep(1)
                continue

    return False

def generate_fallback_image(prompt: str, output_path: Path) -> bool:
    """Generate a fallback placeholder image when API fails"""
    try:
        logger.info("📝 Generating fallback placeholder...")

        # Create colorful placeholder with text
        width, height = 1280, 720
        colors = [
            ((25, 35, 50), (255, 200, 0)),    # Dark blue/Gold
            ((40, 30, 60), (180, 150, 255)),  # Purple
            ((20, 50, 35), (100, 240, 150)),  # Green
        ]
        import hashlib
        color_idx = int(hashlib.md5(prompt.encode()).hexdigest(), 16) % len(colors)
        bg_color, accent_color = colors[color_idx]

        # Create image
        img = Image.new("RGB", (width, height), bg_color)
        draw = ImageDraw.Draw(img)

        # Draw decorative elements
        for i in range(8):
            x = (i * 180 + 100) % width
            y = (i * 150 + 100) % height
            draw.ellipse([x-50, y-50, x+50, y+50], fill=accent_color, outline=accent_color)

        # Draw border
        draw.rectangle([30, 30, width-30, height-30], outline=accent_color, width=4)

        # Add text
        try:
            from PIL import ImageFont
            font = ImageFont.load_default()
        except:
            font = None

        text_pos = (width//2, height//2)
        draw.text(text_pos, "AI Generated", fill=(255, 255, 255), font=font, anchor="mm")

        img.save(output_path, "PNG")
        logger.info("✅ Placeholder created successfully")
        return True

    except Exception as e:
        logger.error(f"Placeholder generation failed: {e}")
        return False

def main():
    """Main entry point"""
    parser = argparse.ArgumentParser(description="MIND2DECK Image Generator")
    parser.add_argument("prompt", help="Image prompt description")
    parser.add_argument("--output", type=str, required=True, help="Output filename")
    parser.add_argument("--style", type=str, default="realistic", help="Style preset")
    parser.add_argument("--aspect-ratio", type=str, default="16:9", help="Aspect ratio")
    parser.add_argument("--quality", type=str, default="high", help="Quality level")
    parser.add_argument("--seed", type=int, default=42, help="Random seed")

    args = parser.parse_args()

    ensure_folders()
    output_path = OUTPUT_FOLDER / args.output

    logger.info(f"📌 Prompt: {args.prompt}")
    logger.info(f"🎨 Style: {args.style}")
    logger.info(f"📐 Aspect Ratio: {args.aspect_ratio}")
    logger.info(f"💾 Output: {output_path}")

    # Try API generation
    if generate_with_pollinations(args.prompt, args.style, output_path, args.aspect_ratio, args.seed):
        print(f"SUCCESS: {args.output}")
        return 0

    # Fallback to placeholder
    logger.warning("⚠️ API generation failed, creating fallback image...")
    if generate_fallback_image(args.prompt, output_path):
        print(f"PLACEHOLDER: {args.output}")
        return 0

    logger.error("❌ Image generation completely failed")
    return 1

if __name__ == "__main__":
    sys.exit(main())
