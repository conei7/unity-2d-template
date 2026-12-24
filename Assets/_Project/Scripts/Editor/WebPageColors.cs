using System;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Unity2DTemplate.Editor
{
    /// <summary>
    /// Web 版を書き出したとき、ページの色を選んである配色に合わせる。
    /// ページの中で「--Accent: #ffc857」のように、役割の名前（<see cref="UiColorRole"/>）を付けた色だけを替える。
    /// </summary>
    internal sealed class WebPageColors : IPostprocessBuildWithReport
    {
        public int callbackOrder => 0;

        public void OnPostprocessBuild(BuildReport report)
        {
            UiTheme theme = UiThemeSettings.Current;
            string page = Path.Combine(report.summary.outputPath, "index.html");
            if (report.summary.platform != BuildTarget.WebGL || theme == null || !File.Exists(page))
            {
                return;
            }

            string html = File.ReadAllText(page);
            foreach (UiColorRole role in Enum.GetValues(typeof(UiColorRole)))
            {
                string color = ColorUtility.ToHtmlStringRGB(theme.GetColor(role));
                html = Regex.Replace(html, $"--{role}: #[0-9a-fA-F]{{6}}", $"--{role}: #{color}");
            }

            File.WriteAllText(page, html);
        }
    }
}
