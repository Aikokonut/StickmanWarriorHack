using System;
using GooglePlayGames.BasicApi.Events;
using GooglePlayGames.BasicApi.SavedGame;
using GooglePlayGames.BasicApi.Video;
using GooglePlayGames.OurUtils;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames.BasicApi
{
	public class DummyClient : IPlayGamesClient
	{
		public void Authenticate(bool silent, Action<SignInStatus> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%367 Add)");
			long num = 0L;
			LogUsage();
			if (callback != null)
			{
				num = (num & 0xFFFFFFFFL) | 0x700000000L;
				callback((SignInStatus)__Rewind.Opaque<int>("__frame()"));
			}
		}

		public bool IsAuthenticated()
		{
			LogUsage();
			return false;
		}

		public void SignOut()
		{
			LogUsage();
		}

		public string GetIdToken()
		{
			LogUsage();
			return null;
		}

		public string GetUserId()
		{
			LogUsage();
			return "DummyID";
		}

		public string GetServerAuthCode()
		{
			LogUsage();
			return null;
		}

		public void GetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback)
		{
			LogUsage();
			callback(null);
		}

		public string GetUserEmail()
		{
			return string.Empty;
		}

		public void GetPlayerStats(Action<CommonStatusCodes, PlayerStats> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%954 Add)");
			long num = 0L;
			LogUsage();
			PlayerStats arg = new PlayerStats();
			num = (num & 0xFFFFFFFFL) | 0x1100000000L;
			callback((CommonStatusCodes)__Rewind.Opaque<int>("__frame()"), arg);
		}

		public string GetUserDisplayName()
		{
			LogUsage();
			return "Player";
		}

		public string GetUserImageUrl()
		{
			LogUsage();
			return null;
		}

		public void LoadUsers(string[] userIds, Action<IUserProfile[]> callback)
		{
			LogUsage();
			callback?.Invoke(null);
		}

		public void LoadAchievements(Action<Achievement[]> callback)
		{
			LogUsage();
			callback?.Invoke(null);
		}

		public void UnlockAchievement(string achId, Action<bool> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%366 Add)");
			long num = 0L;
			LogUsage();
			if (callback != null)
			{
				num &= -1095216660481L;
				callback(__Rewind.Opaque<byte>("__frame()") != 0);
			}
		}

		public void RevealAchievement(string achId, Action<bool> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%366 Add)");
			long num = 0L;
			LogUsage();
			if (callback != null)
			{
				num &= -1095216660481L;
				callback(__Rewind.Opaque<byte>("__frame()") != 0);
			}
		}

		public void IncrementAchievement(string achId, int steps, Action<bool> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%366 Add)");
			long num = 0L;
			LogUsage();
			if (callback != null)
			{
				num &= -1095216660481L;
				callback(__Rewind.Opaque<byte>("__frame()") != 0);
			}
		}

		public void SetStepsAtLeast(string achId, int steps, Action<bool> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%366 Add)");
			long num = 0L;
			LogUsage();
			if (callback != null)
			{
				num &= -1095216660481L;
				callback(__Rewind.Opaque<byte>("__frame()") != 0);
			}
		}

		public void ShowAchievementsUI(Action<UIStatus> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%367 Add)");
			long num = 0L;
			LogUsage();
			if (callback != null)
			{
				num = (num & 0xFFFFFFFFL) | -17179869184L;
				callback((UIStatus)__Rewind.Opaque<int>("__frame()"));
			}
		}

		public void AskForLoadFriendsResolution(Action<UIStatus> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%367 Add)");
			long num = 0L;
			LogUsage();
			if (callback != null)
			{
				num = (num & 0xFFFFFFFFL) | -17179869184L;
				callback((UIStatus)__Rewind.Opaque<int>("__frame()"));
			}
		}

		public LoadFriendsStatus GetLastLoadFriendsStatus()
		{
			LogUsage();
			return LoadFriendsStatus.Unknown;
		}

		public void LoadFriends(int pageSize, bool forceReload, Action<LoadFriendsStatus> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%366 Add)");
			long num = 0L;
			LogUsage();
			if (callback != null)
			{
				num &= 0xFFFFFFFFL;
				callback((LoadFriendsStatus)__Rewind.Opaque<int>("__frame()"));
			}
		}

		public void LoadMoreFriends(int pageSize, Action<LoadFriendsStatus> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%366 Add)");
			long num = 0L;
			LogUsage();
			if (callback != null)
			{
				num &= 0xFFFFFFFFL;
				callback((LoadFriendsStatus)__Rewind.Opaque<int>("__frame()"));
			}
		}

		public void ShowCompareProfileWithAlternativeNameHintsUI(string userId, string otherPlayerInGameName, string currentPlayerInGameName, Action<UIStatus> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%367 Add)");
			long num = 0L;
			LogUsage();
			if (callback != null)
			{
				num = (num & 0xFFFFFFFFL) | -17179869184L;
				callback((UIStatus)__Rewind.Opaque<int>("__frame()"));
			}
		}

		public void GetFriendsListVisibility(bool forceReload, Action<FriendsListVisibilityStatus> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%366 Add)");
			long num = 0L;
			LogUsage();
			if (callback != null)
			{
				num &= 0xFFFFFFFFL;
				callback((FriendsListVisibilityStatus)__Rewind.Opaque<int>("__frame()"));
			}
		}

		public void ShowLeaderboardUI(string leaderboardId, LeaderboardTimeSpan span, Action<UIStatus> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%367 Add)");
			long num = 0L;
			LogUsage();
			if (callback != null)
			{
				num = (num & 0xFFFFFFFFL) | -17179869184L;
				callback((UIStatus)__Rewind.Opaque<int>("__frame()"));
			}
		}

		public int LeaderboardMaxResults()
		{
			return 25;
		}

		public void LoadScores(string leaderboardId, LeaderboardStart start, int rowCount, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan, Action<LeaderboardScoreData> callback)
		{
			LogUsage();
			if (callback != null)
			{
				LeaderboardScoreData obj = new LeaderboardScoreData(leaderboardId, ResponseStatus.LicenseCheckFailed);
				callback(obj);
			}
		}

		public void LoadMoreScores(ScorePageToken token, int rowCount, Action<LeaderboardScoreData> callback)
		{
			LogUsage();
			if (callback != null)
			{
				string leaderboardId = token.LeaderboardId;
				LeaderboardScoreData obj = new LeaderboardScoreData(leaderboardId, ResponseStatus.LicenseCheckFailed);
				callback(obj);
			}
		}

		public void SubmitScore(string leaderboardId, long score, Action<bool> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%366 Add)");
			long num = 0L;
			LogUsage();
			if (callback != null)
			{
				num &= -1095216660481L;
				callback(__Rewind.Opaque<byte>("__frame()") != 0);
			}
		}

		public void SubmitScore(string leaderboardId, long score, string metadata, Action<bool> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%366 Add)");
			long num = 0L;
			LogUsage();
			if (callback != null)
			{
				num &= -1095216660481L;
				callback(__Rewind.Opaque<byte>("__frame()") != 0);
			}
		}

		public void RequestPermissions(string[] scopes, Action<SignInStatus> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%367 Add)");
			long num = 0L;
			LogUsage();
			if (callback != null)
			{
				num = (num & 0xFFFFFFFFL) | 0x700000000L;
				callback((SignInStatus)__Rewind.Opaque<int>("__frame()"));
			}
		}

		public bool HasPermissions(string[] scopes)
		{
			LogUsage();
			return false;
		}

		public ISavedGameClient GetSavedGameClient()
		{
			LogUsage();
			return null;
		}

		public IEventsClient GetEventsClient()
		{
			LogUsage();
			return null;
		}

		public IVideoClient GetVideoClient()
		{
			LogUsage();
			return null;
		}

		public void LoadFriends(Action<bool> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%489 Add)");
			long num = 0L;
			LogUsage();
			num &= -1095216660481L;
			callback(__Rewind.Opaque<byte>("__frame()") != 0);
		}

		public IUserProfile[] GetFriends()
		{
			LogUsage();
			return new IUserProfile[0];
		}

		public void SetGravityForPopups(Gravity gravity)
		{
			LogUsage();
		}

		private static void LogUsage()
		{
			Logger.d("Received method call on DummyClient - using stub implementation.");
		}
	}
}
