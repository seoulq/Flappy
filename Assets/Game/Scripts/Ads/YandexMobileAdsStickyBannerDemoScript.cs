using System;
using UnityEngine;
using YandexMobileAds;
using YandexMobileAds.Base;


namespace Game.Scripts.Ads
{
    public class YandexMobileAdsStickyBannerDemoScript : MonoBehaviour
    {
        private Banner _banner;

        private const string adUnitId = "demo-banner-yandex";
        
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
            
            AdRequest request = new AdRequest(adUnitId);
            _banner.LoadAd(request);
            
            _banner.OnAdLoaded += HandleAdLoaded;

            _banner.OnAdFailedToLoad += HandleAdFailedToLoad;
        }

        private void OnDestroy()
        {
            if (_banner != null)
            {
                _banner.OnAdLoaded -= HandleAdLoaded;
                _banner.OnAdFailedToLoad -= HandleAdFailedToLoad;
                
                _banner.Destroy();
            }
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