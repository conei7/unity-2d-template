using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace Unity2DTemplate.Editor
{
    /// <summary>
    /// 画面の文字を、別のフォントに替える。
    /// どの文字も GameFont か GameFontBold を使っているので、その中身を替えると全部の画面が一度に替わる。
    /// </summary>
    public static class FontMenu
    {
        private const string Item = "Tools/Unity 2D Template/選んだフォントに替える";

        private const string BoldAsset = "Assets/_Project/Fonts/GameFontBold.asset";

        [MenuItem(Item, false, 40)]
        private static void ReplaceBySelected()
        {
            string[] paths = Selection.GetFiltered<Font>(SelectionMode.Assets).Select(AssetDatabase.GetAssetPath).ToArray();
            string bold = paths.FirstOrDefault(path =>
                System.IO.Path.GetFileNameWithoutExtension(path).Contains("Bold", System.StringComparison.OrdinalIgnoreCase));
            string regular = paths.FirstOrDefault(path => path != bold) ?? bold;
            Replace(regular, bold);
        }

        [MenuItem(Item, true)]
        private static bool IsFontSelected() => Selection.activeObject is Font;

        /// <summary>
        /// Assets の下に置いた ttf か otf の場所を渡す。前のフォントのファイルは消さない。
        /// 見出しとボタンは太字のフォントを使う。太字のファイルが無ければ、どちらも同じ太さになる。
        /// </summary>
        public static void Replace(string fontPath, string boldPath = null)
        {
            Replace(TMP_Settings.defaultFontAsset, fontPath);
            Replace(AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(BoldAsset), string.IsNullOrEmpty(boldPath) ? fontPath : boldPath);
        }

        private static void Replace(TMP_FontAsset asset, string fontPath)
        {
            var font = AssetDatabase.LoadAssetAtPath<Font>(fontPath);
            if (font == null || asset == null)
            {
                Debug.LogError($"フォントが見つからない: {fontPath}");
                return;
            }

            // Inspector で Source Font File を替えて Apply を押したときと同じことをする。
            // 文字の高さなどは元に戻す操作の対象にならない。参照だけが戻ると文字がずれるので、全部を対象から外す。
            var data = new SerializedObject(asset);
            data.FindProperty("m_SourceFontFile").objectReferenceValue = font;
            data.FindProperty("m_SourceFontFileGUID").stringValue = AssetDatabase.AssetPathToGUID(fontPath);
            data.ApplyModifiedPropertiesWithoutUndo();
            FontEngine.LoadFontFace(font, (int)asset.faceInfo.pointSize);
            asset.faceInfo = FontEngine.GetFaceInfo();
            asset.ClearFontAssetData(true);
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssetIfDirty(asset);
        }
    }
}
