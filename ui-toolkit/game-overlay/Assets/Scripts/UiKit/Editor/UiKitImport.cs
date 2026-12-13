using UnityEditor;
using UnityEngine;

namespace FlyManFly.EditorTools
{
    /// UiKit 자원을 넣으면 가져오기 설정을 자동으로 맞춘다(손으로 바꿀 필요 없음).
    ///  - Resources/Icons, Resources/Title: 압축 없음, 밉맵 끔, 투명 가장자리 정리 → 작은 크기에서도 또렷하게
    ///  - Resources/Particles: 밉맵 끔, 가벼운 압축
    ///  - Resources/Sfx: 모노, 짧은 소리는 미리 풀어 두기(지연 없음)
    ///  - Resources/Bgm: 스트리밍(메모리 절약)
    /// 이미 들어온 파일에 적용하려면 해당 폴더를 오른쪽 클릭 → Reimport.
    class UiKitImport : AssetPostprocessor
    {
        static bool Under(string path, string folder) => path.Replace('\\', '/').Contains("/Resources/" + folder + "/");

        void OnPreprocessTexture()
        {
            bool icon = Under(assetPath, "Icons") || Under(assetPath, "Title");
            bool particle = Under(assetPath, "Particles");
            if (!icon && !particle) return;
            var ti = (TextureImporter)assetImporter;
            ti.textureType = TextureImporterType.Default;
            ti.alphaIsTransparency = true;
            ti.mipmapEnabled = false;
            ti.npotScale = TextureImporterNPOTScale.None;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.filterMode = FilterMode.Bilinear;
            ti.sRGBTexture = true;
            ti.textureCompression = icon ? TextureImporterCompression.Uncompressed : TextureImporterCompression.Compressed;
            ti.maxTextureSize = icon ? 1024 : 256;
        }

        void OnPreprocessAudio()
        {
            bool sfx = Under(assetPath, "Sfx"), bgm = Under(assetPath, "Bgm");
            if (!sfx && !bgm) return;
            var ai = (AudioImporter)assetImporter;
            ai.forceToMono = sfx;
            var s = ai.defaultSampleSettings;
            s.loadType = sfx ? AudioClipLoadType.DecompressOnLoad : AudioClipLoadType.Streaming;
            s.compressionFormat = AudioCompressionFormat.Vorbis;
            s.quality = sfx ? 0.6f : 0.5f;
            ai.defaultSampleSettings = s;
        }
    }
}
