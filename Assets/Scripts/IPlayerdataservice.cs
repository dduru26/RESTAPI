using System;

/// <summary>
/// Contract for anything that can supply PlayerData.
///
/// The UI depends on THIS, not on the concrete jsonbin implementation. That
/// means we could swap in a LocalFilePlayerDataService or a MockPlayerDataService
/// for testing without touching a single line of UI code.
/// </summary>
public interface IPlayerDataService
{
    /// <summary>Raised when data has been fetched and parsed successfully.</summary>
    event Action<PlayerData> OnDataLoaded;

    /// <summary>Raised when the fetch or the parse fails. Carries a readable message.</summary>
    event Action<string> OnLoadFailed;

    /// <summary>True while a request is in flight - used to stop double-clicks on Refresh.</summary>
    bool IsLoading { get; }

    /// <summary>Kick off a fetch. Results come back through the events above.</summary>
    void FetchData();
}