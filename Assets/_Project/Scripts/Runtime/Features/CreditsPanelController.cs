using System.Collections.Generic;
using UnityEngine;

namespace Unity2DTemplate.Features
{
    public sealed class CreditsPanelController : MonoBehaviour
    {
        [SerializeField] private CreditsCatalog catalog;
        [SerializeField, Tooltip("1区切り分のプレハブ")] private CreditSectionView sectionPrefab;
        [SerializeField, Tooltip("区切りを並べる場所")] private Transform content;

        private readonly List<CreditSectionView> views = new List<CreditSectionView>();

        private void OnEnable()
        {
            Refresh();
        }

        public void Refresh()
        {
            foreach (CreditSectionView view in views)
            {
                Destroy(view.gameObject);
            }

            views.Clear();
            if (catalog == null)
            {
                Debug.LogWarning("CreditsCatalog が設定されていない", this);
                return;
            }

            foreach (CreditSection section in catalog.Sections)
            {
                if (section == null)
                {
                    continue;
                }

                CreditSectionView view = Instantiate(sectionPrefab, content);
                view.Bind(section);
                views.Add(view);
            }
        }
    }
}
