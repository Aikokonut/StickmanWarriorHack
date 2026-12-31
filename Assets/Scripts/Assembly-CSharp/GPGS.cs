
using System;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.SavedGame;

public static class GPGS
{
	public static bool IsLogEnabled { get; set; }

	public static bool IsInited { get; private set; }

	public static bool IsLogined => false;

	public static string UserDisplayName => string.Empty;

	public static ISavedGameMetadata GameData { get; private set; }

	public static void Init(bool isLogEnabled = false)
	{
		IsInited = true;
		IsLogEnabled = isLogEnabled;
	}

	public static void Login(SignInInteractivity type, Action<bool> callback = null)
	{
		callback?.Invoke(false);
	}

	public static void Logout()
	{
		GameData = null;
	}

	public static void LoadGameData(Action<SavedGameRequestStatus> callback = null)
	{
		callback?.Invoke(SavedGameRequestStatus.AuthenticationError);
	}

	public static void SaveGameData(
		byte[] bytes,
		TimeSpan playedTime,
		Action<SavedGameRequestStatus> callback = null)
	{
		callback?.Invoke(SavedGameRequestStatus.AuthenticationError);
	}

	public static void ReadGameDataBytes(
		Action<SavedGameRequestStatus, byte[]> callback)
	{
		callback?.Invoke(SavedGameRequestStatus.AuthenticationError, null);
	}

	public static void ReportAchievement(string id, float progress)
	{
	}

	public static void ShowAchievements(Action<UIStatus> callback = null)
	{
		callback?.Invoke(UIStatus.NotAuthorized);
	}
}
