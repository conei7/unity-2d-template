using TMPro;
using UnityEditor;

namespace Unity2DTemplate.Editor
{
    /// <summary>
    /// Dynamic のフォントには、画面に出した文字の絵が書き足されていく。
    /// Git の差分が毎回出ないように、保存する直前に消す。文字は次に出すときに作り直される。
    /// </summary>
    internal sealed class DynamicFontAssetCleaner : AssetModificationProcessor
    {
        private static string[] OnWillSaveAssets(string[] paths)
        {
            foreach (string path in paths)
            {
                var font = path.EndsWith(".asset") ? AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path) : null;
                if (font != null && font.atlasPopulationMode == AtlasPopulationMode.Dynamic
                    && (font.characterTable.Count > 0 || font.glyphTable.Count > 0))
                {
                    font.ClearFontAssetData(true);
                }
            }

            return paths;
        }
    }
}
