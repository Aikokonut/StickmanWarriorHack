using System;
using GooglePlayGames.BasicApi.SavedGame;
using UnityEngine;

namespace GooglePlayGames.Android
{
	internal class AndroidSnapshotMetadata : ISavedGameMetadata
	{
		private AndroidJavaObject mJavaSnapshot;

		private AndroidJavaObject mJavaMetadata;

		private AndroidJavaObject mJavaContents;

		public AndroidJavaObject JavaSnapshot => mJavaSnapshot;

		public AndroidJavaObject JavaMetadata => mJavaMetadata;

		public AndroidJavaObject JavaContents => mJavaContents;

		public bool IsOpen
		{
			get
			{
				byte b = 0;
				AndroidJavaObject androidJavaObject = mJavaContents;
				if (androidJavaObject != null)
				{
					androidJavaObject.Call<bool>("isClosed", Array.Empty<object>());
					return b == 0;
				}
				return false;
			}
		}

		public string Filename
		{
			get
			{
				long bits = 0L;
				mJavaMetadata.Call<string>("getUniqueName", Array.Empty<object>());
				return __Rewind.Reference<string>(bits);
			}
		}

		public string Description
		{
			get
			{
				long bits = 0L;
				mJavaMetadata.Call<string>("getDescription", Array.Empty<object>());
				return __Rewind.Reference<string>(bits);
			}
		}

		public string CoverImageURL
		{
			get
			{
				long bits = 0L;
				mJavaMetadata.Call<string>("getCoverImageUrl", Array.Empty<object>());
				return __Rewind.Reference<string>(bits);
			}
		}

		public TimeSpan TotalTimePlayed
		{
			get
			{
				long num = 0L;
				mJavaMetadata.Call<long>("getPlayedTime", Array.Empty<object>());
				double value = num;
				return TimeSpan.FromMilliseconds(value);
			}
		}

		public DateTime LastModifiedTimestamp
		{
			get
			{
				long milliseconds = 0L;
				mJavaMetadata.Call<long>("getLastModifiedTimestamp", Array.Empty<object>());
				return AndroidJavaConverter.ToDateTime(milliseconds);
			}
		}

		public AndroidSnapshotMetadata(AndroidJavaObject javaSnapshot)
		{
			long bits = 0L;
			mJavaSnapshot = javaSnapshot;
			javaSnapshot.Call<AndroidJavaObject>("getMetadata", Array.Empty<object>());
			mJavaMetadata = __Rewind.Reference<AndroidJavaObject>(bits);
			javaSnapshot.Call<AndroidJavaObject>("getSnapshotContents", Array.Empty<object>());
			mJavaContents = __Rewind.Reference<AndroidJavaObject>(bits);
		}

		public AndroidSnapshotMetadata(AndroidJavaObject javaMetadata, AndroidJavaObject javaContents)
		{
			mJavaSnapshot = null;
			mJavaMetadata = javaMetadata;
			mJavaContents = javaContents;
		}
	}
}
