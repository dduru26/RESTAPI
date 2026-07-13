using System;

public interface IPlayerDataService
{
    event Action<PlayerData> OnDataLoaded;
    event Action<string> OnLoadFailed;
    bool IsLoading { get; }
    void FetchData();
}