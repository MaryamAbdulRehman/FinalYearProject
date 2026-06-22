#!/usr/bin/env python3
"""
LTX-VIDEO SETUP VERIFICATION SCRIPT
Tests all LTX-Video components and generates system report
"""

import sys
import platform
import subprocess
from pathlib import Path

def print_header(text):
    print("\n" + "="*60)
    print(f"  {text}")
    print("="*60 + "\n")

def test_import(module_name, friendly_name=""):
    """Test if a module can be imported"""
    friendly = friendly_name or module_name
    try:
        __import__(module_name)
        print(f"✅ {friendly:<30} OK")
        return True
    except ImportError as e:
        print(f"❌ {friendly:<30} FAILED - {e}")
        return False

def check_system():
    """Check system information"""
    print_header("SYSTEM INFORMATION")
    print(f"OS:              {platform.system()} {platform.release()}")
    print(f"Python:          {sys.version.split()[0]}")
    print(f"Platform:        {platform.platform()}")
    print(f"Processor:       {platform.processor()}")

def check_python_packages():
    """Check all required Python packages"""
    print_header("PYTHON PACKAGES")
    
    packages = [
        ("torch", "PyTorch"),
        ("transformers", "Transformers"),
        ("diffusers", "Diffusers"),
        ("accelerate", "Accelerate"),
        ("safetensors", "SafeTensors"),
        ("peft", "PEFT"),
        ("einops", "EinOps"),
        ("cv2", "OpenCV"),
        ("edge_tts", "Edge-TTS"),
        ("moviepy", "MoviePy"),
        ("PIL", "Pillow"),
        ("requests", "Requests"),
        ("pollinations_api", "Pollinations API"),
    ]
    
    results = {}
    for module, name in packages:
        results[name] = test_import(module, name)
    
    return results

def check_torch_cuda():
    """Check PyTorch CUDA support"""
    print_header("PYTORCH & GPU")
    
    try:
        import torch
        print(f"PyTorch version: {torch.__version__}")
        print(f"CUDA available:  {torch.cuda.is_available()}")
        
        if torch.cuda.is_available():
            print(f"CUDA version:    {torch.version.cuda}")
            print(f"GPU count:       {torch.cuda.device_count()}")
            for i in range(torch.cuda.device_count()):
                props = torch.cuda.get_device_properties(i)
                vram_gb = torch.cuda.get_device_properties(i).total_memory / (1024**3)
                print(f"  GPU {i}: {props.name} ({vram_gb:.1f} GB VRAM)")
        else:
            print("⚠️  CUDA not available - GPU acceleration disabled")
            print("   CPU-only mode: Video generation will be very slow")
    except Exception as e:
        print(f"❌ Error checking PyTorch: {e}")

def check_scripts():
    """Check if generation scripts exist"""
    print_header("GENERATION SCRIPTS")
    
    scripts = [
        ("generate_video.py", "Main video generation"),
        ("generate_presentation_video.py", "Presentation-to-video"),
    ]
    
    script_dir = Path(__file__).parent
    for script, description in scripts:
        script_path = script_dir / script
        if script_path.exists():
            size_kb = script_path.stat().st_size / 1024
            print(f"✅ {script:<35} ({size_kb:.1f}KB)")
        else:
            print(f"❌ {script:<35} NOT FOUND")

def main():
    print("\n" + "="*60)
    print("  LTX-VIDEO SYSTEM VERIFICATION")
    print("  Lightricks/LTX-Video Integration for Mind2Deck")
    print("="*60)
    
    # Run checks
    check_system()
    packages = check_python_packages()
    check_torch_cuda()
    check_scripts()
    
    # Summary
    print_header("SUMMARY")
    
    required = ["PyTorch", "Transformers", "Diffusers", "Accelerate", "Pollinations API"]
    optional = ["Edge-TTS", "MoviePy", "OpenCV"]
    
    required_ok = all(packages.get(p, False) for p in required)
    optional_ok = sum(1 for p in optional if packages.get(p, False))
    
    print(f"Required packages: {sum(1 for p in required if packages.get(p, False))}/{len(required)} {'✅' if required_ok else '❌'}")
    print(f"Optional packages: {optional_ok}/{len(optional)} (for enhanced features)")
    
    if required_ok:
        print("\n✅ System is ready for LTX-Video generation!")
        print("\nNext steps:")
        print("1. Download LTX-Video model (first run takes 30-60 min)")
        print("   python generate_video.py 'test prompt' test.mp4 --mode ltx")
        print("\n2. Test presentation video generation")
        print("   python generate_presentation_video.py --json test_presentation.json")
        print("\n3. Start Mind2Deck application and test video generation")
    else:
        print("\n❌ Missing required packages!")
        print("\nInstall missing packages:")
        print("pip install -r requirements.txt")
    
    print("\n" + "="*60 + "\n")

if __name__ == "__main__":
    main()
