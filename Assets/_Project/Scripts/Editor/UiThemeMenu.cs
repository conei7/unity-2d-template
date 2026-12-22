using UnityEditor;
using UnityEngine;

namespace Unity2DTemplate.Editor
{
    /// <summary>
    /// 画面の配色をメニューから切り替える。Play 中でも切り替わる。
    /// 自分で作った見た目は UiThemeSettings の Inspector で選ぶ。
    /// </summary>
    internal static class UiThemeMenu
    {
        private const string Root = "Tools/Unity 2D Template/画面の見た目/";
        private const string ThemeFolder = "Assets/_Project/Data/UiThemes/";
        private const string Night = "夜";
        private const string Paper = "紙";
        private const string Pop = "ポップ";

        [MenuItem(Root + Night, false, 0)]
        private static void UseNight() => Use("Night");

        [MenuItem(Root + Paper, false, 1)]
        private static void UsePaper() => Use("Paper");

        [MenuItem(Root + Pop, false, 2)]
        private static void UsePop() => Use("Pop");

        [MenuItem(Root + Night, true)]
        private static bool CheckNight() => ShowCheck(Night, "Night");

        [MenuItem(Root + Paper, true)]
        private static bool CheckPaper() => ShowCheck(Paper, "Paper");

        [MenuItem(Root + Pop, true)]
        private static bool CheckPop() => ShowCheck(Pop, "Pop");

        [MenuItem(Root + "設定ファイルを選ぶ", false, 20)]
        private static void SelectSettings()
        {
            Selection.activeObject = UiThemeSettings.Instance;
            EditorGUIUtility.PingObject(UiThemeSettings.Instance);
        }

        private static void Use(string fileName)
        {
            UiThemeSettings settings = UiThemeSettings.Instance;
            UiTheme theme = AssetDatabase.LoadAssetAtPath<UiTheme>(ThemeFolder + fileName + ".asset");
            if (settings == null || theme == null)
            {
                Debug.LogWarning($"見た目の設定が見つからない: {fileName}");
                return;
            }

            Undo.RecordObject(settings, "画面の見た目を切り替える");
            settings.Use(theme);
            EditorUtility.SetDirty(settings);
            AssetDatabase.SaveAssetIfDirty(settings);
        }

        private static bool ShowCheck(string label, string fileName)
        {
            UiTheme current = UiThemeSettings.Current;
            Menu.SetChecked(Root + label, current != null && current.name == fileName);
            return true;
        }
    }
}
