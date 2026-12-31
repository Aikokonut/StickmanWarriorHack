using System;
using System.Collections;
using GooglePlayGames.OurUtils;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames
{
	public class PlayGamesUserProfile : IUserProfile
	{
		private string mDisplayName;

		private string mPlayerId;

		private string mAvatarUrl;

		private bool mIsFriend;

		private bool mImageLoading;

		private Texture2D mImage;

		public string userName => mDisplayName;

		public string id => mPlayerId;

		public string gameId => mPlayerId;

		public bool isFriend => mIsFriend;

		public UserState state => UserState.Online;

		public Texture2D image
		{
			get
			{
				if (!mImageLoading && mImage == null && !string.IsNullOrEmpty(mAvatarUrl))
				{
					GooglePlayGames.OurUtils.Logger.d("Starting to load image: " + mAvatarUrl);
					mImageLoading = true;
					PlayGamesHelperObject.RunCoroutine(LoadImage());
				}
				return mImage;
			}
		}

		public string AvatarURL => mAvatarUrl;

		internal PlayGamesUserProfile(string displayName, string playerId, string avatarUrl)
		{
			mDisplayName = displayName;
			mPlayerId = playerId;
			setAvatarUrl(avatarUrl);
			mIsFriend = false;
			mImageLoading = false;
		}

		internal PlayGamesUserProfile(string displayName, string playerId, string avatarUrl, bool isFriend)
		{
			mDisplayName = displayName;
			mPlayerId = playerId;
			mAvatarUrl = avatarUrl;
			mIsFriend = isFriend;
			mImageLoading = false;
		}

		protected void ResetIdentity(string displayName, string playerId, string avatarUrl)
		{
			mDisplayName = displayName;
			mPlayerId = playerId;
			string text = mAvatarUrl;
			mIsFriend = false;
			if (text != avatarUrl)
			{
				mImage = null;
				setAvatarUrl(avatarUrl);
			}
			mImageLoading = false;
		}

		internal IEnumerator LoadImage()
		{
			if (string.IsNullOrEmpty(mAvatarUrl))
			{
				GooglePlayGames.OurUtils.Logger.e("No URL found.");
				mImage = Texture2D.blackTexture;
				mImageLoading = false;
				yield break;
			}
			UnityWebRequest www = UnityWebRequestTexture.GetTexture(mAvatarUrl);
			www.SendWebRequest();
			while (!www.isDone)
			{
				yield return null;
			}
			if (www.error != null)
			{
				mImage = Texture2D.blackTexture;
				GooglePlayGames.OurUtils.Logger.e("Error downloading image: " + www.error);
			}
			else
			{
				mImage = DownloadHandlerTexture.GetContent(www);
			}
			mImageLoading = false;
		}

		public override bool Equals(object obj)
		{
			if (obj != null)
			{
				if (this == obj)
				{
					return true;
				}
				if (obj is PlayGamesUserProfile && obj is PlayGamesUserProfile)
				{
					StringComparer ordinal = StringComparer.Ordinal;
					return ordinal.Equals(mPlayerId, ((PlayGamesUserProfile)obj).mPlayerId);
				}
			}
			return false;
		}

		public override int GetHashCode()
		{
			Type typeFromHandle = typeof(PlayGamesUserProfile);
			int hashCode = typeFromHandle.GetHashCode();
			string text = mPlayerId;
			return text.GetHashCode() ^ hashCode;
		}

		public override string ToString()
		{
			return $"[Player: '{mDisplayName}' (id {mPlayerId})]";
		}

		private void setAvatarUrl(string avatarUrl)
		{
			mAvatarUrl = avatarUrl;
			if (!avatarUrl.StartsWith("https") && avatarUrl.StartsWith("http"))
			{
				mAvatarUrl = avatarUrl.Insert(4, "s");
			}
		}
	}
}
