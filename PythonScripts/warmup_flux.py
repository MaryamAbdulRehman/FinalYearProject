import torch
from diffusers import FluxPipeline
import sys

def download_model():
    model_id = "black-forest-labs/FLUX.1-schnell"
    print(f"Starting download for {model_id}...")
    print("This may take a while depending on your internet connection (approx 15-20GB).")
    
    try:
        # This will download the model weights into the Hugging Face cache
        pipe = FluxPipeline.from_pretrained(
            model_id, 
            torch_dtype=torch.bfloat16 if torch.cuda.is_available() else torch.float32
        )
        print("\n✅ FLUX.1-schnell model and all required components downloaded successfully!")
        return True
    except Exception as e:
        print(f"\n❌ Error downloading model: {e}")
        return False

if __name__ == "__main__":
    download_model()
