using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

namespace Unity2DTemplate
{
    /// <summary>
    /// 曲と効果音を鳴らし、設定の音量を覚える。シーンが替わっても1つだけ残る。
    /// </summary>
    // ほかのスクリプトが Awake や OnEnable で使えるように、先に作る。
    [DefaultExecutionOrder(-300)]
    public sealed class AudioManager : MonoBehaviour
    {
        internal const string BgmVolumeKey = "Audio.BgmVolume";
        internal const string SeVolumeKey = "Audio.SeVolume";

        private const string BgmVolumeParameter = "BGMVolume";
        private const string SeVolumeParameter = "SEVolume";
        private const float DefaultVolume = 0.8f;
        private const float MutedDecibels = -80f;

        // ポーズ中の曲の大きさと、そこまで変えるのにかける秒数。
        private const float QuietScale = 0.5f;
        private const float QuietSeconds = 0.2f;

        // 同じ音がこの秒数のうちに重なったら、この数より多くは鳴らさない。
        private const float SameSoundSeconds = 0.05f;
        private const int SameSoundLimit = 2;

        [SerializeField] private AudioMixer audioMixer;
        [SerializeField] private AudioSource bgmSource;
        [SerializeField, Tooltip("同時に鳴らせる効果音の数だけ置く。足すときは Output を SE にする")] private AudioSource[] seSources;

        private Coroutine bgmChange;
        private float songVolume;
        private float quiet = 1f;
        private bool isQuiet;
        private int nextSe;

        public static AudioManager Instance { get; private set; }

        public float BgmVolume { get; private set; }
        public float SeVolume { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            BgmVolume = PlayerPrefs.GetFloat(BgmVolumeKey, DefaultVolume);
            SeVolume = PlayerPrefs.GetFloat(SeVolumeKey, DefaultVolume);
        }

        private void Start()
        {
            ApplyMixerVolume(BgmVolumeParameter, BgmVolume);
            ApplyMixerVolume(SeVolumeParameter, SeVolume);
        }

        private void Update()
        {
            float goal = isQuiet ? QuietScale : 1f;
            if (!Mathf.Approximately(quiet, goal))
            {
                quiet = Mathf.MoveTowards(quiet, goal, (1f - QuietScale) * GameTime.RealDeltaTime / QuietSeconds);
                SetSongVolume(songVolume);
            }
        }

        /// <summary>ポーズ中に曲を小さくする。設定の音量は変えない。</summary>
        internal void SetBgmQuiet(bool value)
        {
            isQuiet = value;
        }

        public void SetBgmVolume(float volume)
        {
            BgmVolume = Mathf.Clamp01(volume);
            PlayerPrefs.SetFloat(BgmVolumeKey, BgmVolume);
            ApplyMixerVolume(BgmVolumeParameter, BgmVolume);
        }

        public void SetSeVolume(float volume)
        {
            SeVolume = Mathf.Clamp01(volume);
            PlayerPrefs.SetFloat(SeVolumeKey, SeVolume);
            ApplyMixerVolume(SeVolumeParameter, SeVolume);
        }

        /// <summary>
        /// 曲をくり返し流す。同じ曲が鳴っていれば、そのまま続ける。
        /// fadeSeconds を入れると、前の曲を少しずつ小さくしてから始める。
        /// </summary>
        public void PlayBgm(AudioClip clip, float volume = 1f, float fadeSeconds = 0f)
        {
            if (clip != null)
            {
                ChangeBgm(clip, volume, fadeSeconds);
            }
        }

        /// <summary>曲を止める。fadeSeconds を入れると、少しずつ小さくしてから止める。</summary>
        public void StopBgm(float fadeSeconds = 0f)
        {
            ChangeBgm(null, 0f, fadeSeconds);
        }

        /// <summary>
        /// 効果音を鳴らす。pitch は音の高さで、1 が元の高さ。
        /// 何度も鳴る音は、0.95〜1.05 くらいの間で少しずつ変えると単調にならない。
        /// 同じ音がいちどに何度も呼ばれたら、音が割れないように2つまでにする。
        /// </summary>
        public void PlaySe(AudioClip clip, float volume = 1f, float pitch = 1f)
        {
            if (clip == null || seSources.Length == 0 || IsPlayingEnough(clip))
            {
                return;
            }

            // 鳴っていないものを使う。全部鳴っていたら、順番が回ってきたものを止めて使う。
            AudioSource source = System.Array.Find(seSources, candidate => !candidate.isPlaying);
            if (source == null)
            {
                source = seSources[nextSe];
                nextSe = (nextSe + 1) % seSources.Length;
            }

            source.clip = clip;
            source.volume = volume;
            source.pitch = pitch;
            source.Play();
        }

        private bool IsPlayingEnough(AudioClip clip)
        {
            int count = 0;
            foreach (AudioSource source in seSources)
            {
                if (source.clip == clip && source.isPlaying && source.time < SameSoundSeconds)
                {
                    count++;
                }
            }

            return count >= SameSoundLimit;
        }

        public void SaveVolumeSettings()
        {
            PlayerPrefs.Save();
        }

        private void ChangeBgm(AudioClip next, float volume, float fadeSeconds)
        {
            if (bgmSource == null)
            {
                return;
            }

            if (bgmChange != null)
            {
                StopCoroutine(bgmChange);
            }

            bgmChange = StartCoroutine(FadeAndChangeBgm(next, volume, fadeSeconds));
        }

        private IEnumerator FadeAndChangeBgm(AudioClip next, float volume, float fadeSeconds)
        {
            bool isSameSong = next != null && bgmSource.clip == next && bgmSource.isPlaying;
            while (!isSameSong && fadeSeconds > 0f && bgmSource.isPlaying && songVolume > 0f)
            {
                SetSongVolume(songVolume - GameTime.RealDeltaTime / fadeSeconds);
                yield return null;
            }

            SetSongVolume(volume);
            if (isSameSong)
            {
                yield break;
            }

            bgmSource.Stop();
            bgmSource.clip = next;
            if (next != null)
            {
                bgmSource.Play();
            }
        }

        private void SetSongVolume(float volume)
        {
            songVolume = volume;
            bgmSource.volume = volume * quiet;
        }

        private void ApplyMixerVolume(string parameterName, float volume)
        {
            if (audioMixer == null)
            {
                return;
            }

            float decibels = volume <= 0.0001f
                ? MutedDecibels
                : Mathf.Log10(volume) * 20f;

            audioMixer.SetFloat(parameterName, decibels);
        }

        // ほかの窓やブラウザの別のタブへ移っている間は鳴らさない。Editor では Console などを触っても続ける。
        private void OnApplicationFocus(bool hasFocus)
        {
            if (!Application.isEditor)
            {
                AudioListener.pause = !hasFocus;
            }
        }

        private void OnApplicationPause(bool isPaused)
        {
            if (isPaused)
            {
                SaveVolumeSettings();
            }
        }

        private void OnApplicationQuit()
        {
            SaveVolumeSettings();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}
