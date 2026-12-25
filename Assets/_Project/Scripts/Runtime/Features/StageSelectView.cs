using System.Collections.Generic;
using UnityEngine;

namespace Unity2DTemplate.Features
{
    /// <summary>ステージの一覧から札を並べ、押されたステージを始める。開くと、次に遊ぶステージが選ばれている。</summary>
    public sealed class StageSelectView : MonoBehaviour
    {
        [SerializeField] private StageCatalog catalog;
        [SerializeField, Tooltip("札のプレハブ")] private StageCard cardPrefab;
        [SerializeField, Tooltip("札を並べる場所")] private Transform content;
        [SerializeField] private UiMenu menu;
        [SerializeField] private SceneLoader sceneLoader;
        [SerializeField, Tooltip("まだ遊べないステージを押したときに鳴らす。空でもよい")] private AudioClip lockedSound;

        private readonly List<StageCard> cards = new List<StageCard>();

        private void OnEnable()
        {
            if (GameProfile.Instance != null)
            {
                GameProfile.Instance.Cleared += Refresh;
            }

            Refresh();
        }

        private void OnDisable()
        {
            if (GameProfile.Instance != null)
            {
                GameProfile.Instance.Cleared -= Refresh;
            }
        }

        private void Start()
        {
            if (cards.Count > 0)
            {
                menu.First = cards[StageProgress.NumberToPlayNext(catalog) - 1].Button;
            }
        }

        private void Refresh()
        {
            int before = cards.Count;
            RowList.Resize(cards, catalog.Stages.Count, cardPrefab, content);
            for (int index = 0; index < cards.Count; index++)
            {
                int number = index + 1;
                cards[index].Bind(catalog, number);
                if (index >= before)
                {
                    cards[index].Button.onClick.AddListener(() => Play(number));
                }
            }
        }

        private void Play(int number)
        {
            if (StageProgress.IsOpen(catalog, number))
            {
                sceneLoader.LoadScene(StageProgress.Choose(catalog, number));
            }
            else
            {
                AudioManager.Instance?.PlaySe(lockedSound);
            }
        }
    }
}
