using Unity2DTemplate.Features;
using UnityEditor;
using UnityEngine;
#if UNITY_EDITOR_WIN
using Microsoft.Win32;
#endif

namespace Unity2DTemplate.Editor
{
    /// <summary>試しに遊んだ記録を消す。メニューからは確かめてから消す。</summary>
    public static class SaveDataMenu
    {
        [MenuItem("Tools/Unity 2D Template/記録と設定を消す")]
        private static void AskAndDelete()
        {
            if (!EditorUtility.DisplayDialog(
                "記録と設定を消す",
                "この PC に残っているこの作品の統計・実績と、音量などの設定を消す。書き出したゲームの分も消える。元には戻せない。",
                "消す",
                "やめる"))
            {
                return;
            }

            DeleteAll();
        }

        /// <summary>
        /// 聞かずに全部消す。書き出したゲームの分も消えるので、GameProfile.DeleteAll だけのときのように記録が戻ってこない。
        /// </summary>
        public static void DeleteAll()
        {
            GameProfile.DeleteAll();
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
#if UNITY_EDITOR_WIN
            DeletePlayerPrefsOfBuiltGame();
#endif
        }

#if UNITY_EDITOR_WIN
        // Windows では、書き出したゲームの PlayerPrefs は Editor と別の場所にある。
        // 残しておくと、消した記録がそこから戻ってくる。
        private static void DeletePlayerPrefsOfBuiltGame()
        {
            string path = $@"Software\{Application.companyName}\{Application.productName}";
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(path, true))
            {
                foreach (string name in key?.GetValueNames() ?? new string[0])
                {
                    key.DeleteValue(name);
                }
            }
        }
#endif
    }
}
