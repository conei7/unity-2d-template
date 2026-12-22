using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Unity2DTemplate
{
    /// <summary>名前・スライダー・数字を並べた行。数字は 0〜100 で出す。</summary>
    public sealed class UiSliderRow : MonoBehaviour
    {
        [SerializeField] private Slider slider;
        [SerializeField] private TMP_Text valueLabel;

        private void OnEnable()
        {
            slider.onValueChanged.AddListener(ShowValue);
            ShowValue(slider.value);
        }

        private void OnDisable()
        {
            slider.onValueChanged.RemoveListener(ShowValue);
        }

        public void SetValueWithoutNotify(float value)
        {
            slider.SetValueWithoutNotify(value);
            ShowValue(value);
        }

        private void ShowValue(float value)
        {
            valueLabel.text = Mathf.RoundToInt(value * 100f).ToString();
        }
    }
}
