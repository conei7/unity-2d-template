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
        // Unity が終わるときの保存では OnWillSaveAssets が呼ばれないので、終わる合図でも消す。
        [InitializeOnLoadMethod]
        private static void CleanWhenQuitting()
        {
            EditorApplication.quitting += () =>
            {
                foreach (string guid in AssetDatabase.FindAssets("t:" + nameof(TMP_FontAsset)))
                {
                    Clean(AssetDatabase.GUIDToAssetPath(guid));
                }
            };
        }

        private static string[] OnWillSaveAssets(string[] paths)
        {
            foreach (string path in paths)
            {
                if (path.EndsWith(".asset"))
                {
                    Clean(path);
                }
            }

            return paths;
        }

        // 終わるときは TextMesh Pro が文字の表だけを先に消すことがあるので、絵の大きさも見る。
        private static void Clean(string path)
        {
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            if (font != null && font.atlasPopulationMode == AtlasPopulationMode.Dynamic
                && (font.characterTable.Count > 0 || font.atlasTexture.width > 1))
            {
                font.ClearFontAssetData(true);
            }
        }
    }
}
