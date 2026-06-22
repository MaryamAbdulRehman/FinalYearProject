import torch
import sys
import logging
from diffusers import FluxPipeline, AutoPipelineForText2Image
from PIL import Image
from pathlib import Path

logging.basicConfig(level=logging.INFO)
logger = logging.getLogger("Diagnostic")

def test_flux():
    print("\n--- Testing FLUX Klein 4B ---")
    try:
        print("Loading FluxPipeline...")
        pipe = FluxPipeline.from_pretrained(
            "black-forest-labs/FLUX.2-klein-4B", 
            torch_dtype=torch.float32, # CPU safety
            low_cpu_mem_usage=True
        )
        print("Pipeline loaded. Testing 1 step...")
        # Just 1 step for quick test
        image = pipe("test", num_inference_steps=1).images[0]
        print("SUCCESS: Flux worked.")
    except Exception as e:
        print(f"FAILED: Flux error: {e}")
        import traceback
        traceback.print_exc()

def test_sdxl():
    print("\n--- Testing SDXL Turbo ---")
    try:
        print("Loading SDXL Turbo...")
        pipe = AutoPipelineForText2Image.from_pretrained(
            "stabilityai/sdxl-turbo", 
            torch_dtype=torch.float32
        )
        print("Pipeline loaded. Testing 1 step...")
        image = pipe("test", num_inference_steps=1).images[0]
        print("SUCCESS: SDXL Turbo worked.")
    except Exception as e:
        print(f"FAILED: SDXL Turbo error: {e}")
        import traceback
        traceback.print_exc()

if __name__ == "__main__":
    print(f"Python: {sys.version}")
    print(f"PyTorch: {torch.__version__}")
    print(f"CUDA Available: {torch.cuda.is_available()}")
    
    test_flux()
    test_sdxl()
