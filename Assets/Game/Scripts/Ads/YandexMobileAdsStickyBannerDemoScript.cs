using System;
using UnityEngine;
using YandexMobileAds;
using YandexMobileAds.Base;


namespace Game.Scripts.Ads
{
    public class YandexMobileAdsStickyBannerDemoScript : MonoBehaviour
    {
        private Banner _banner;

        void Start()
        {
            RequestStickyBanner();
        }
        
        
        private int GetScreenWidthDp()
        {
            int screenWidth = (int)Screen.safeArea.width;
            return ScreenUtils.ConvertPixelsToDp(screenWidth);
        }

        private void RequestStickyBanner()
        {   
            BannerAdSize bannerMaxSize = BannerAdSize.Sticky(GetScreenWidthDp());
            _banner = new Banner(bannerMaxSize, AdPosition.BottomCenter);
            
            string adUnitId = "demo-banner-yandex";
            AdRequest request = new AdRequest(adUnitId);
            _banner.LoadAd(request);
            
            _banner.OnAdLoaded += HandleAdLoaded;

            _banner.OnAdFailedToLoad += HandleAdFailedToLoad;
        }
        
        private void HandleAdLoaded(object sender, EventArgs args)
        {
            Debug.Log("AdLoaded event received");
            _banner.Show();
        }

        private void HandleAdFailedToLoad(object sender, AdFailureEventArgs args)
        {
            Debug.Log($"AdFailedToLoad event received with message: {args.Message}");
        }
        
    }
}