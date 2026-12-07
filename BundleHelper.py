import UnityPy
import os
import argparse
import io
import base64
import json
#import shutil

def extract_images_from_asset_bundle(asset_dir: str, output_dir: str) -> None:

    if not os.path.exists(output_dir) and output_dir == "extracted_images":
        os.makedirs(output_dir)

    json_list = []

    for bundle_file in os.listdir(asset_dir):
        if ".bundle" in bundle_file:
            env = UnityPy.load(os.path.join(asset_dir, bundle_file))

            # Iterate through all objects in the asset bundle
            for obj in env.objects:
                if obj.type.name == "Texture2D":
                        # Get the texture data
                    data = obj.read()

                    if data.m_Width == 300 and data.m_Height == 900:
                        left = 0
                        top = data.m_Height - 300 # new height
                        right = data.m_Width
                        bottom = data.m_Height

                        data.image = data.image.crop((left, top, right, bottom))
                        
                    if data.m_Width == 256 and data.m_Height == 1024:
                        # Calculate to get the top of the image (Item)
                        left = 0
                        top = 0
                        right = data.m_Width
                        bottom = data.m_Height // 2

                        itemImg = data.image.crop((left, top, right, bottom)) # foreground
                        #clrImg = data.image.crop(((data.m_Width - 256) // 2, (data.m_Height - 256) // 2, (data.m_Width + 256) // 2, (data.m_Height + 256) // 2)) # clr 4 foreground
                        avatarImg = data.image.crop((0, data.m_Height - 256, data.m_Width, data.m_Height)) # background

                        # Overlay the items
                        #itemImg.paste(clrImg, (0, 0), clrImg)
                        avatarImg.paste(itemImg, (0, 0), itemImg)
                        data.image = avatarImg

                    path = os.path.join(output_dir, f"{data.m_Name}.png")
                    b = io.BytesIO()
                    
                    if output_dir == "extracted_images":
                        data.image.save(path, "PNG")
                        os.chmod(path, 0o666)
                        print(f"Extracted texture {data.m_Name} | {data.m_Width}x{data.m_Height}")
                    else:
                        data.image.save(b, "PNG")
                        json_list.append({
                            "file_name": f"{data.m_Name}.png",
                            "data": base64.b64encode(b.getvalue()).decode('utf-8')
                        })
            
    if len(json_list) > 0:
        print(json.dumps(json_list))

if __name__ == "__main__":
    parser = argparse.ArgumentParser(description='Process a directory of unity bundle files from MSP2 and properly convert them to images to display elsewhere.')
    
    parser.add_argument('InDirectory', type=str, help='Existing directory containing the bundle files.')
    parser.add_argument('-o', '--outDir', nargs='?', default='extracted_images', type=str, help='Output directory to place the images.')

    args = parser.parse_args()
    extract_images_from_asset_bundle(args.InDirectory, args.outDir)

    # Add post production
    #shutil.rmtree(args.InDirectory)