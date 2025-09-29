using UnityEngine;
using UnityEngine.Advertisements; // Import Unity Ads namespace

public class AdsManager : MonoBehaviour, IUnityAdsInitializationListener, IUnityAdsLoadListener, IUnityAdsShowListener
{
    // Replace with your actual Game IDs
#if UNITY_ANDROID
    private string gameId = "5955554"; // Android Game ID
#elif UNITY_IOS
    private string gameId = "5955555"; // iOS Game ID
#else
    private string gameId = "5955554"; // Default for Editor testing
#endif

    private string adUnitId = "Interstitial_Android"; // Default placement ID
    private bool testMode = true; // Keep true for testing
    private bool isAdReady = false;
    void Start()
    {
        // Initialize Unity Ads
        Advertisement.Initialize(gameId, testMode, this);
    }

    // Load an ad
    public void LoadAd()
    {
        Debug.Log("Loading Ad: " + adUnitId);
        Advertisement.Load(adUnitId, this);
    }

   

    // ---------------------------
    // Callbacks for initialization
    public void OnInitializationComplete()
    {
        Debug.Log("Unity Ads Initialization complete.");
        LoadAd();
    }

    public void OnInitializationFailed(UnityAdsInitializationError error, string message)
    {
        Debug.Log($"Unity Ads Initialization Failed: {error.ToString()} - {message}");
    }

    // ---------------------------
    // Callbacks for loading ads
    public void OnUnityAdsAdLoaded(string placementId)
    {
        Debug.Log("Ad Loaded: " + placementId);
        isAdReady = true;
    }

    // Show an ad
    public void ShowAd()
    {
        Debug.Log("Trying to show Ad: " + adUnitId);
        if (isAdReady)
        {
            Advertisement.Show(adUnitId, this);
            isAdReady = false; // reset until next load
        }
        else
        {
            Debug.Log("Ad not ready yet!");
        }
    }
    public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message)
    {
        Debug.Log($"Failed to load Ad Unit {placementId}: {error.ToString()} - {message}");
    }

    // ---------------------------
    // Callbacks for showing ads
    public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message)
    {
        Debug.Log($"Error showing Ad Unit {placementId}: {error.ToString()} - {message}");
    }

    public void OnUnityAdsShowStart(string placementId) {
        Debug.Log("Ad started showing: " + placementId);
    }
    public void OnUnityAdsShowClick(string placementId) {
        Debug.Log("Ad clicked: " + placementId);
    }
    public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState showCompletionState)
    {
        Debug.Log($"Ad finished: {showCompletionState}");

        // After an ad finishes, load the next one for future use
        LoadAd();
    }
}
