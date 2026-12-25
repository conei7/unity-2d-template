using System;
using System.Collections.Generic;
using UnityEngine;

namespace Unity2DTemplate.Features
{
    /// <summary>ステージ1つ。並べた順に、上から1、2、3の番号が付く。</summary>
    [Serializable]
    public sealed class StageDefinition
    {
        [Tooltip("記録を残すときの名前。並べ替えても記録が入れ替わらないように、公開したあとは変えない")] public string id;
        [Tooltip("選んだときに画面の下へ出す名前。空なら「ステージ 1」のように出る")] public string label;
        [Tooltip("遊ぶシーンの名前。空なら Game Scene を開く。ステージごとにシーンを分けるときだけ書く")] public string scene;
    }

    /// <summary>ステージの一覧。ここに足すと、ステージを選ぶ画面の札も増える。</summary>
    [CreateAssetMenu(fileName = "StageCatalog", menuName = "Unity 2D Template/Stage Catalog")]
    public sealed class StageCatalog : ScriptableObject
    {
        [SerializeField, Tooltip("ステージを遊ぶシーンの名前")] private string gameScene = "Game";
        [SerializeField, Tooltip("ステージを選ぶシーンの名前")] private string selectScene = "StageSelect";
        [SerializeField, Min(1), Tooltip("まだクリアしていないステージを、いくつまで遊べるか。1 なら順番に1つずつ開く。2 にすると、難しいステージを1つ飛ばせる")]
        private int openAtOnce = 1;
        [SerializeField, Tooltip("札に出す記録。名前と見せ方は Result View の Best と同じにする。ID が空なら記録を分けず、札にも出さない")]
        private StatisticDefinition best = new StatisticDefinition { id = "best", label = "最高点" };
        [SerializeField] private List<StageDefinition> stages = new List<StageDefinition>();

        public string SelectScene => selectScene;

        public int OpenAtOnce => openAtOnce;

        public StatisticDefinition Best => best;

        public IReadOnlyList<StageDefinition> Stages => stages;

        /// <summary>そのステージを遊ぶシーンの名前。番号は1から。</summary>
        public string SceneOf(int number)
        {
            string scene = stages[number - 1].scene;
            return string.IsNullOrWhiteSpace(scene) ? gameScene : scene;
        }

        /// <summary>クリアしたことを残す統計の ID。例：stage_1_cleared</summary>
        public string ClearedIdOf(int number)
        {
            return $"stage_{stages[number - 1].id}_cleared";
        }

        /// <summary>最高点を残す統計の ID。例：stage_1_best。記録を分けないなら null。</summary>
        public string BestIdOf(int number)
        {
            return string.IsNullOrWhiteSpace(best.id) ? null : $"stage_{stages[number - 1].id}_{best.id}";
        }
    }
}
