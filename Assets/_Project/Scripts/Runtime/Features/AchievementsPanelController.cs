using System.Collections.Generic;
using UnityEngine;

namespace Unity2DTemplate.Features
{
    public sealed class AchievementsPanelController : MonoBehaviour
    {
        [SerializeField] private AchievementCatalog catalog;
        [SerializeField, Tooltip("1行分のプレハブ")] private AchievementRowView rowPrefab;
        [SerializeField, Tooltip("行を並べる場所")] private Transform content;

        private readonly List<AchievementRowView> rows = new List<AchievementRowView>();

        private void OnEnable()
        {
            if (GameProfile.Instance != null)
            {
                GameProfile.Instance.AchievementUnlocked += HandleAchievementUnlocked;
                GameProfile.Instance.Cleared += Refresh;
            }

            Refresh();
        }

        private void OnDisable()
        {
            if (GameProfile.Instance != null)
            {
                GameProfile.Instance.AchievementUnlocked -= HandleAchievementUnlocked;
                GameProfile.Instance.Cleared -= Refresh;
            }
        }

        public void Refresh()
        {
            if (catalog == null)
            {
                Debug.LogWarning("AchievementCatalog が設定されていない", this);
                return;
            }

            RowList.Resize(rows, catalog.Definitions.Count, rowPrefab, content);
            for (int index = 0; index < rows.Count; index++)
            {
                AchievementDefinition definition = catalog.Definitions[index];
                bool unlocked = GameProfile.Instance?.IsAchievementUnlocked(definition.id) ?? false;
                rows[index].Bind(
                    definition,
                    unlocked,
                    GameProfile.Instance?.GetAchievementUnlockedAtUtc(definition.id));
            }
        }

        private void HandleAchievementUnlocked(string _)
        {
            Refresh();
        }
    }
}
