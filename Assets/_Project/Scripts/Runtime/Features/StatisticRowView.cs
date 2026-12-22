using TMPro;
using UnityEngine;

namespace Unity2DTemplate.Features
{
    public sealed class StatisticRowView : MonoBehaviour
    {
        [SerializeField] private TMP_Text labelText;
        [SerializeField] private TMP_Text valueText;

        public void Bind(string label, string value)
        {
            gameObject.SetActive(true);
            labelText.text = label;
            valueText.text = value;
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
