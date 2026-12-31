using System;
using GooglePlayGames.BasicApi;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames
{
	public class PlayGamesLocalUser : PlayGamesUserProfile, ILocalUser, IUserProfile
	{
		internal PlayGamesPlatform mPlatform;

		private string emailAddress;

		private PlayerStats mStats;

		public IUserProfile[] friends => mPlatform.GetFriends();

		public bool authenticated => mPlatform.IsAuthenticated();

		public bool underage => true;

		public new string userName
		{
			get
			{
				string empty = string.Empty;
				if (mPlatform.IsAuthenticated())
				{
					string userDisplayName = mPlatform.GetUserDisplayName();
					if (!((PlayGamesUserProfile)this).userName.Equals(userDisplayName))
					{
						string userId = mPlatform.GetUserId();
						ResetIdentity(userDisplayName, userId, mPlatform.GetUserImageUrl());
						return userDisplayName;
					}
					return userDisplayName;
				}
				return empty;
			}
		}

		public new string id
		{
			get
			{
				string empty = string.Empty;
				if (mPlatform.IsAuthenticated())
				{
					string userId = mPlatform.GetUserId();
					if (!((PlayGamesUserProfile)this).id.Equals(userId))
					{
						string userDisplayName = mPlatform.GetUserDisplayName();
						ResetIdentity(userDisplayName, userId, mPlatform.GetUserImageUrl());
						return userId;
					}
					return userId;
				}
				return empty;
			}
		}

		public new bool isFriend => true;

		public new UserState state => UserState.Online;

		public new string AvatarURL
		{
			get
			{
				string empty = string.Empty;
				if (mPlatform.IsAuthenticated())
				{
					string userImageUrl = mPlatform.GetUserImageUrl();
					if (!((PlayGamesUserProfile)this).id.Equals(userImageUrl))
					{
						string userDisplayName = mPlatform.GetUserDisplayName();
						ResetIdentity(userDisplayName, mPlatform.GetUserId(), userImageUrl);
						return userImageUrl;
					}
					return userImageUrl;
				}
				return empty;
			}
		}

		public string Email
		{
			get
			{
				if (mPlatform.IsAuthenticated() && string.IsNullOrEmpty(emailAddress))
				{
					emailAddress = mPlatform.GetUserEmail();
					string text = emailAddress;
					string text2 = ((text != null) ? text : string.Empty);
					emailAddress = text2;
				}
				if (mPlatform.IsAuthenticated())
				{
					return emailAddress;
				}
				return string.Empty;
			}
		}

		internal PlayGamesLocalUser(PlayGamesPlatform plaf)
			: base("localUser", string.Empty, string.Empty)
		{
			mPlatform = plaf;
			emailAddress = null;
			mStats = null;
		}

		public void Authenticate(Action<bool> callback)
		{
			mPlatform.Authenticate(callback, silent: false);
		}

		public void Authenticate(Action<bool, string> callback)
		{
			mPlatform.Authenticate(callback, silent: false);
		}

		public void Authenticate(Action<bool> callback, bool silent)
		{
			mPlatform.Authenticate(callback, silent);
		}

		public void Authenticate(Action<bool, string> callback, bool silent)
		{
			mPlatform.Authenticate(callback, silent);
		}

		public void LoadFriends(Action<bool> callback)
		{
			mPlatform.LoadFriends(this, callback);
		}

		public string GetIdToken()
		{
			return mPlatform.GetIdToken();
		}

		public void GetStats(Action<CommonStatusCodes, PlayerStats> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%1712 Add)");
			long num = 0L;
			PlayerStats playerStats = mStats;
			if (playerStats != null && playerStats.Valid)
			{
				Action<CommonStatusCodes, PlayerStats> action = callback;
				num &= 0xFFFFFFFFL;
				action((CommonStatusCodes)__Rewind.Opaque<int>("__frame()"), playerStats);
				return;
			}
			PlayGamesPlatform playGamesPlatform = mPlatform;
			Action<CommonStatusCodes, PlayerStats> callback2 = (CommonStatusCodes rc, PlayerStats stats) =>
			{
				__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%525 Add)");
				long num2 = 0L;
				mStats = stats;
				Action<CommonStatusCodes, PlayerStats> action2 = callback;
				num2 = (num2 & 0xFFFFFFFFL) | (long)(((ulong)(uint)rc & 0xFFFFFFFFuL) << 32);
				action2((CommonStatusCodes)__Rewind.Opaque<int>("__frame()"), stats);
			};
			playGamesPlatform.GetPlayerStats(callback2);
		}
	}
}
