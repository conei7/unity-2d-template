using UnityEngine;

namespace Unity2DTemplate
{
    /// <summary>
    /// このシーンの曲。シーンが開くと、前のシーンの曲と入れ替わる。空なら前の曲を止める。
    /// これを置かないシーンでは、前のシーンの曲がそのまま続く。
    /// </summary>
    // ゲームのスクリプトが Start で別の曲を流したら、そちらが勝つように先に動く。
    [DefaultExecutionOrder(-50)]
    [DisallowMultipleComponent]
    public sealed class SceneBgm : MonoBehaviour
    {
        [SerializeField, Tooltip("空なら前の曲を止める")] private AudioClip clip;
        [SerializeField, Range(0f, 1f), Tooltip("曲ごとの音の大きさをそろえる")] private float volume = 1f;
        [SerializeField, Min(0f), Tooltip("前の曲を消すのにかける秒数")] private float fadeSeconds = 0.3f;

        private void Start()
        {
            if (AudioManager.Instance == null)
            {
                return;
            }

            if (clip != null)
            {
                AudioManager.Instance.PlayBgm(clip, volume, fadeSeconds);
            }
            else
            {
                AudioManager.Instance.StopBgm(fadeSeconds);
            }
        }
    }
}
