using TMPro;
using UnityEngine;

namespace Unity2DTemplate.Features
{
    /// <summary>クレジットの1区切り。見出しとその中身を出す。</summary>
    public sealed class CreditSectionView : MonoBehaviour
    {
        [SerializeField] private TMP_Text headingText;
        [SerializeField] private TMP_Text linesText;

        public void Bind(CreditSection section)
        {
            headingText.text = section.heading;
            linesText.text = string.Join("\n", section.lines);
        }
    }
}
