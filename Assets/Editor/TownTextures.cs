using UnityEditor;
public class TownTextures:AssetPostprocessor {
 void OnPreprocessTexture(){
  if(!assetPath.StartsWith("Assets/Resources/"))return;
  var tex=(TextureImporter)assetImporter;
  tex.npotScale=TextureImporterNPOTScale.None;
  tex.alphaIsTransparency=true;
  tex.textureCompression=TextureImporterCompression.Uncompressed;
 }
}
