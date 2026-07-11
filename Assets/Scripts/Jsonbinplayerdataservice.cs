using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;


public class JsonBinPlayerDataService : MonoBehaviour, IPlayerDataService
{
    [Header("API")]
    [Tooltip("The jsonbin.io endpoint. This bin is public, so no API key is required.")]
    [SerializeField]
    private string apiUrl = "https://api.jsonbin.io/v3/b/6686a992e41b4d34e40d06fa";

    [Tooltip("How long to wait before giving up on the request, in seconds.")]
    [SerializeField] private int timeoutSeconds = 10;

    [Header("Testing")]
    [Tooltip("Tick this to deliberately break the URL, so you can demo error handling.")]
    [SerializeField] private bool simulateFailure = false;

    // --- IPlayerDataService ------------------------------------------------

    public event Action<PlayerData> OnDataLoaded;
    public event Action<string> OnLoadFailed;

    public bool IsLoading { get; private set; }

    public void FetchData()
    {
        // Guard against a second request being fired while one is already running
        // (e.g. the user mashing the Refresh button).
        if (IsLoading)
        {
            Debug.LogWarning("[JsonBinPlayerDataService] Fetch ignored - already loading.");
            return;
        }

        StartCoroutine(FetchRoutine());
    }


    private IEnumerator FetchRoutine()
    {
        IsLoading = true;

        string url = simulateFailure ? apiUrl + "-this-bin-does-not-exist" : apiUrl;

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            request.timeout = timeoutSeconds;

           
            request.SetRequestHeader("X-Bin-Meta", "true");

        
            yield return request.SendWebRequest();

            // ---- Network / HTTP failure ----
            if (request.result != UnityWebRequest.Result.Success)
            {
                IsLoading = false;
                Fail($"Could not reach the server.\n{request.responseCode}: {request.error}");
                yield break;
            }

            string json = request.downloadHandler.text;

           
            BinResponse response;
            try
            {
                response = JsonUtility.FromJson<BinResponse>(json);
            }
            catch (Exception e)
            {
                IsLoading = false;
                Fail($"The server replied, but the JSON could not be read.\n{e.Message}");
                yield break;
            }

   
            if (response?.record == null || string.IsNullOrEmpty(response.record.playerName))
            {
                IsLoading = false;
                Fail("The data arrived but was empty or in an unexpected format.");
                yield break;
            }

            IsLoading = false;

            Debug.Log($"[JsonBinPlayerDataService] Loaded '{response.record.playerName}' " +
                      $"with {response.record.inventory?.Count ?? 0} inventory item(s).");

            
            OnDataLoaded?.Invoke(response.record);
        }
    }

    /// Log the problem and notify listeners.
    private void Fail(string message)
    {
        Debug.LogError($"[JsonBinPlayerDataService] {message}");
        OnLoadFailed?.Invoke(message);
    }
}