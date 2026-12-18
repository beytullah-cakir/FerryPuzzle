using System;
using CrazyGames;
using UnityEngine;

// The game's only door to the CrazyGames SDK. Every call is safe when the SDK is missing
// (other domains, before Init finishes): gameplay events are skipped, ads finish at once,
// saves fall back to PlayerPrefs.
public static class CrazyGamesBridge
{
    static bool Ready => CrazySDK.IsAvailable && CrazySDK.IsInitialized;

    // Boot calls this once; `done` runs when the SDK is ready or not available.
    public static void Init(Action done)
    {
        if (CrazySDK.IsAvailable) CrazySDK.Init(done);
        else done();
    }

    public static void GameplayStart()
    {
        if (Ready) CrazySDK.Game.GameplayStart();
    }

    public static void GameplayStop()
    {
        if (Ready) CrazySDK.Game.GameplayStop();
    }

    // Midgame ad between levels. `done` runs once, after the ad, on error (no fill, adblock, cooldown)
    // or at once without the SDK. The SDK itself pauses time and mutes audio while the ad plays.
    public static void Midgame(Action done)
    {
        if (!Ready) { done(); return; }
        CrazySDK.Ad.RequestAd(CrazyAdType.Midgame, null, _ => done(), done);
    }

    // Progress lives in the SDK's Data module on CrazyGames (synced for guests and logged-in players).
    public static int GetInt(string key, int defaultValue) =>
        Ready ? CrazySDK.Data.GetInt(key, defaultValue) : PlayerPrefs.GetInt(key, defaultValue);

    public static void SetInt(string key, int value)
    {
        if (Ready) CrazySDK.Data.SetInt(key, value);
        else { PlayerPrefs.SetInt(key, value); PlayerPrefs.Save(); }
    }
}
