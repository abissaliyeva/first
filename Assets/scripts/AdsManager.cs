using System;
using UnityEngine;
using GoogleMobileAds.Api;

public class AdsManager : MonoBehaviour
{
    public static AdsManager Instance { get; private set; }

    const string BannerId       = "ca-app-pub-3940256099942544/6300978111";
    const string InterstitialId = "ca-app-pub-3940256099942544/1033173712";
    const string RewardedId     = "ca-app-pub-3940256099942544/5224354917";

    [SerializeField] float interstitialCooldown = 180f;
    float lastInterstitialTime = -9999f;

    BannerView banner;
    InterstitialAd interstitial;
    RewardedAd rewarded;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        MobileAds.RaiseAdEventsOnUnityMainThread = true;
        MobileAds.Initialize(_ => { LoadInterstitial(); LoadRewarded(); });
    }

    public void ShowBanner()
    {
        if (banner != null) return;
        banner = new BannerView(BannerId, AdSize.Banner, AdPosition.Bottom);
        banner.LoadAd(new AdRequest());
    }

    public void HideBanner()
    {
        if (banner == null) return;
        banner.Destroy();
        banner = null;
    }

    void LoadInterstitial()
    {
        InterstitialAd.Load(InterstitialId, new AdRequest(), (ad, error) =>
        {
            if (error != null || ad == null) return;
            interstitial = ad;
        });
    }

    public void ShowInterstitial(Action onDone)
    {
        bool cooledDown = Time.realtimeSinceStartup - lastInterstitialTime >= interstitialCooldown;
        if (interstitial != null && interstitial.CanShowAd() && cooledDown)
        {
            lastInterstitialTime = Time.realtimeSinceStartup;
            var ad = interstitial;
            interstitial = null;
            ad.OnAdFullScreenContentClosed += () => { LoadInterstitial(); onDone?.Invoke(); };
            ad.OnAdFullScreenContentFailed += _ => { LoadInterstitial(); onDone?.Invoke(); };
            ad.Show();
        }
        else onDone?.Invoke();
    }

    void LoadRewarded()
    {
        RewardedAd.Load(RewardedId, new AdRequest(), (ad, error) =>
        {
            if (error != null || ad == null) return;
            rewarded = ad;
        });
    }

    public bool IsRewardedReady => rewarded != null && rewarded.CanShowAd();

    public void ShowRewarded(Action onReward, Action onNotAvailable = null)
    {
        if (!IsRewardedReady) { onNotAvailable?.Invoke(); return; }
        var ad = rewarded;
        rewarded = null;
        ad.OnAdFullScreenContentClosed += LoadRewarded;
        ad.OnAdFullScreenContentFailed += _ => LoadRewarded();
        ad.Show(reward => onReward?.Invoke());
    }
}