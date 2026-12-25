using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace Unity2DTemplate.Editor
{
    /// <summary>
    /// 画面の文字を、別のフォントに替える。
    /// GameFont と GameFontBold の中身を替え、どの配色でもその2つを使うようにする。
    /// </summary>
    public static class FontMenu
    {
        private const string Item = "Tools/Unity 2D Template/選んだフォントに替える";

        private const string BoldAsset = "Assets/_Project/Fonts/GameFontBold.asset";
        private const string BoldMaterial = "Assets/_Project/Fonts/GameFontBold-UI.mat";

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
            foreach (string guid in AssetDatabase.FindAssets("t:" + nameof(UiTheme)))
            {
                UseGameFontBold(AssetDatabase.LoadAssetAtPath<UiTheme>(AssetDatabase.GUIDToAssetPath(guid)));
            }
        }

        // 紙とポップは見出しに別の書体を使っている。残すと、見出しだけが前の書体のままになる。
        private static void UseGameFontBold(UiTheme theme)
        {
            var data = new SerializedObject(theme);
            data.FindProperty("headingFont").objectReferenceValue = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(BoldAsset);
            data.FindProperty("headingMaterial").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Material>(BoldMaterial);
            data.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssetIfDirty(theme);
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
