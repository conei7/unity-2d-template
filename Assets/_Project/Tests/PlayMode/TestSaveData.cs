using NUnit.Framework;
using Unity2DTemplate;
using Unity2DTemplate.Features;
using UnityEngine;

/// <summary>
/// テストが本物の記録と設定を書き換えないようにする。
/// 記録は別の名前で保存し、設定は全部のテストが終わったあとに元の値へ戻す。
/// </summary>
// どの名前空間のテストにも効くように、名前空間に入れない。
[SetUpFixture]
public sealed class TestSaveData
{
    private float? bgmVolume;
    private float? seVolume;
    private float? shakeStrength;
    private int? reduceFlash;

    [OneTimeSetUp]
    public void UseTestSave()
    {
        ProfileStorage.TestPrefix = "test-";
        ProfileStorage.Delete();
        bgmVolume = ReadFloat(AudioManager.BgmVolumeKey);
        seVolume = ReadFloat(AudioManager.SeVolumeKey);
        shakeStrength = ReadFloat(GameSettings.ShakeKey);
        reduceFlash = PlayerPrefs.HasKey(GameSettings.ReduceFlashKey)
            ? PlayerPrefs.GetInt(GameSettings.ReduceFlashKey)
            : null;
    }

    [OneTimeTearDown]
    public void ReturnToRealSave()
    {
        // 先に消しておかないと、あとで消えるときにテストの記録を本物へ書き込む。
        if (GameProfile.Instance != null)
        {
            Object.DestroyImmediate(GameProfile.Instance.gameObject);
        }

        ProfileStorage.Delete();
        ProfileStorage.TestPrefix = string.Empty;

        WriteFloat(AudioManager.BgmVolumeKey, bgmVolume);
        WriteFloat(AudioManager.SeVolumeKey, seVolume);
        WriteFloat(GameSettings.ShakeKey, shakeStrength);
        PlayerPrefs.DeleteKey(GameSettings.ReduceFlashKey);
        if (reduceFlash.HasValue)
        {
            PlayerPrefs.SetInt(GameSettings.ReduceFlashKey, reduceFlash.Value);
        }

        PlayerPrefs.Save();
    }

    private static float? ReadFloat(string key)
    {
        return PlayerPrefs.HasKey(key) ? PlayerPrefs.GetFloat(key) : null;
    }

    private static void WriteFloat(string key, float? value)
    {
        PlayerPrefs.DeleteKey(key);
        if (value.HasValue)
        {
            PlayerPrefs.SetFloat(key, value.Value);
        }
    }
}
