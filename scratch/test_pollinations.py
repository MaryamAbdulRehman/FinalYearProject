import requests
import sys

def test_pollinations():
    prompt = "trees in forest"
    encoded_prompt = requests.utils.quote(prompt)
    url = f"https://image.pollinations.ai/prompt/{encoded_prompt}?width=1024&height=1024&model=flux&nologo=true"
    
    print(f"Testing URL: {url}")
    try:
        response = requests.get(url, timeout=30)
        print(f"Status Code: {response.status_code}")
        if response.status_code == 200:
            with open("test_image.png", "wb") as f:
                f.write(response.content)
            print("Successfully saved test_image.png")
            return True
        else:
            print(f"Error Content: {response.text[:200]}")
            return False
    except Exception as e:
        print(f"Request failed: {e}")
        return False

if __name__ == "__main__":
    if test_pollinations():
        sys.exit(0)
    else:
        sys.exit(1)
