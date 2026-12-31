using System;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.SavedGame;
using GooglePlayGames.OurUtils;
using UnityEngine;

namespace GooglePlayGames.Android
{
	internal class AndroidHelperFragment
	{
		private const string HelperFragmentClass = "com.google.games.bridge.HelperFragment";

		public static AndroidJavaObject GetActivity()
		{
			long num = 0L;
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			long bits;
			using (androidJavaClass)
			{
				androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
				bits = num;
			}
			return __Rewind.Reference<AndroidJavaObject>(bits);
		}

		public static AndroidJavaObject GetDefaultPopupView()
		{
			long num = 0L;
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.games.bridge.HelperFragment");
			long bits;
			using (AndroidJavaClass androidJavaClass2 = androidJavaClass)
			{
				long num2;
				using (AndroidJavaObject androidJavaObject = GetActivity())
				{
					androidJavaClass2.CallStatic<AndroidJavaObject>("getDecorView", new object[1] { androidJavaObject });
					num2 = num;
				}
				bits = num2;
			}
			return __Rewind.Reference<AndroidJavaObject>(bits);
		}

		public static void ShowAchievementsUI(Action<UIStatus> cb)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.games.bridge.HelperFragment");
			AndroidJavaClass androidJavaClass2 = androidJavaClass;
			Exception ex = null;
			try
			{
				androidJavaClass.CallStatic<AndroidJavaObject>("showAchievementUi", new object[1] { GetActivity() });
				Exception ex2 = null;
				Exception ex3 = ex2;
				Exception ex5;
				try
				{
					Action<int> callback = (int uiCode) =>
					{
						__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%1267 Add)");
						int num = uiCode;
						GooglePlayGames.OurUtils.Logger.d("ShowAchievementsUI result " + num);
						Action<UIStatus> action = cb;
						action((UIStatus)__Rewind.Opaque<int>("__frame()"));
					};
					AndroidTaskUtils.AddOnSuccessListener((AndroidJavaObject)(object)ex2, callback);
					Action<AndroidJavaObject> callback2 = (AndroidJavaObject exception) =>
					{
						__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%974 Add)");
						long num = 0L;
						GooglePlayGames.OurUtils.Logger.e("ShowAchievementsUI failed with exception");
						Action<UIStatus> action = cb;
						num = (num & 0xFFFFFFFFL) | -8589934592L;
						action((UIStatus)__Rewind.Opaque<int>("__frame()"));
					};
					AndroidTaskUtils.AddOnFailureListener((AndroidJavaObject)(object)ex3, callback2);
				}
				catch (Exception ex4)
				{
					ex2 = ex4;
					ex5 = ex4;
					goto IL_008b;
				}
				ex5 = null;
				goto IL_008b;
				IL_008b:
				((IDisposable)ex3)?.Dispose();
				if (ex5 != null)
				{
					throw ex5;
				}
			}
			catch (Exception ex6)
			{
				ex = ex6;
			}
			((IDisposable)androidJavaClass2)?.Dispose();
			if (ex == null)
			{
				return;
			}
			throw ex;
		}

		public static void ShowCaptureOverlayUI()
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.games.bridge.HelperFragment");
			using (androidJavaClass)
			{
				androidJavaClass.CallStatic("showCaptureOverlayUi", GetActivity());
			}
		}

		public static void ShowAllLeaderboardsUI(Action<UIStatus> cb)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.games.bridge.HelperFragment");
			AndroidJavaClass androidJavaClass2 = androidJavaClass;
			Exception ex = null;
			try
			{
				androidJavaClass.CallStatic<AndroidJavaObject>("showAllLeaderboardsUi", new object[1] { GetActivity() });
				Exception ex2 = null;
				Exception ex3 = ex2;
				Exception ex5;
				try
				{
					Action<int> callback = (int uiCode) =>
					{
						__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%1267 Add)");
						int num = uiCode;
						GooglePlayGames.OurUtils.Logger.d("ShowAllLeaderboardsUI result " + num);
						Action<UIStatus> action = cb;
						action((UIStatus)__Rewind.Opaque<int>("__frame()"));
					};
					AndroidTaskUtils.AddOnSuccessListener((AndroidJavaObject)(object)ex2, callback);
					Action<AndroidJavaObject> callback2 = (AndroidJavaObject exception) =>
					{
						__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%974 Add)");
						long num = 0L;
						GooglePlayGames.OurUtils.Logger.e("ShowAllLeaderboardsUI failed with exception");
						Action<UIStatus> action = cb;
						num = (num & 0xFFFFFFFFL) | -8589934592L;
						action((UIStatus)__Rewind.Opaque<int>("__frame()"));
					};
					AndroidTaskUtils.AddOnFailureListener((AndroidJavaObject)(object)ex3, callback2);
				}
				catch (Exception ex4)
				{
					ex2 = ex4;
					ex5 = ex4;
					goto IL_008b;
				}
				ex5 = null;
				goto IL_008b;
				IL_008b:
				((IDisposable)ex3)?.Dispose();
				if (ex5 != null)
				{
					throw ex5;
				}
			}
			catch (Exception ex6)
			{
				ex = ex6;
			}
			((IDisposable)androidJavaClass2)?.Dispose();
			if (ex == null)
			{
				return;
			}
			throw ex;
		}

		public static void ShowLeaderboardUI(string leaderboardId, LeaderboardTimeSpan timeSpan, Action<UIStatus> cb)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.games.bridge.HelperFragment");
			AndroidJavaClass androidJavaClass2 = androidJavaClass;
			Exception ex = null;
			try
			{
				object[] array = new object[3]
				{
					GetActivity(),
					leaderboardId,
					null
				};
				int num = AndroidJavaConverter.ToLeaderboardVariantTimeSpan(timeSpan);
				array[2] = num;
				androidJavaClass.CallStatic<AndroidJavaObject>("showLeaderboardUi", array);
				Exception ex2 = null;
				Exception ex3 = ex2;
				Exception ex5;
				try
				{
					Action<int> callback = (int uiCode) =>
					{
						__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%1267 Add)");
						int num2 = uiCode;
						GooglePlayGames.OurUtils.Logger.d("ShowLeaderboardUI result " + num2);
						Action<UIStatus> action = cb;
						action((UIStatus)__Rewind.Opaque<int>("__frame()"));
					};
					AndroidTaskUtils.AddOnSuccessListener((AndroidJavaObject)(object)ex2, callback);
					Action<AndroidJavaObject> callback2 = (AndroidJavaObject exception) =>
					{
						__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%974 Add)");
						long num2 = 0L;
						GooglePlayGames.OurUtils.Logger.e("ShowLeaderboardUI failed with exception");
						Action<UIStatus> action = cb;
						num2 = (num2 & 0xFFFFFFFFL) | -8589934592L;
						action((UIStatus)__Rewind.Opaque<int>("__frame()"));
					};
					AndroidTaskUtils.AddOnFailureListener((AndroidJavaObject)(object)ex3, callback2);
				}
				catch (Exception ex4)
				{
					ex2 = ex4;
					ex5 = ex4;
					goto IL_00ab;
				}
				ex5 = null;
				goto IL_00ab;
				IL_00ab:
				((IDisposable)ex3)?.Dispose();
				if (ex5 != null)
				{
					throw ex5;
				}
			}
			catch (Exception ex6)
			{
				ex = ex6;
			}
			((IDisposable)androidJavaClass2)?.Dispose();
			if (ex == null)
			{
				return;
			}
			throw ex;
		}

		public static void ShowCompareProfileWithAlternativeNameHintsUI(string playerId, string otherPlayerInGameName, string currentPlayerInGameName, Action<UIStatus> cb)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.games.bridge.HelperFragment");
			AndroidJavaClass androidJavaClass2 = androidJavaClass;
			Exception ex = null;
			try
			{
				androidJavaClass.CallStatic<AndroidJavaObject>("showCompareProfileWithAlternativeNameHintsUI", new object[4]
				{
					GetActivity(),
					playerId,
					otherPlayerInGameName,
					currentPlayerInGameName
				});
				Exception ex2 = null;
				Exception ex3 = ex2;
				Exception ex5;
				try
				{
					Action<int> callback = (int uiCode) =>
					{
						__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%1267 Add)");
						int num = uiCode;
						GooglePlayGames.OurUtils.Logger.d("ShowCompareProfileWithAlternativeNameHintsUI result " + num);
						Action<UIStatus> action = cb;
						action((UIStatus)__Rewind.Opaque<int>("__frame()"));
					};
					AndroidTaskUtils.AddOnSuccessListener((AndroidJavaObject)(object)ex2, callback);
					Action<AndroidJavaObject> callback2 = (AndroidJavaObject exception) =>
					{
						__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%974 Add)");
						long num = 0L;
						GooglePlayGames.OurUtils.Logger.e("ShowCompareProfileWithAlternativeNameHintsUI failed with exception");
						Action<UIStatus> action = cb;
						num = (num & 0xFFFFFFFFL) | -8589934592L;
						action((UIStatus)__Rewind.Opaque<int>("__frame()"));
					};
					AndroidTaskUtils.AddOnFailureListener((AndroidJavaObject)(object)ex3, callback2);
				}
				catch (Exception ex4)
				{
					ex2 = ex4;
					ex5 = ex4;
					goto IL_00a6;
				}
				ex5 = null;
				goto IL_00a6;
				IL_00a6:
				((IDisposable)ex3)?.Dispose();
				if (ex5 != null)
				{
					throw ex5;
				}
			}
			catch (Exception ex6)
			{
				ex = ex6;
			}
			((IDisposable)androidJavaClass2)?.Dispose();
			if (ex == null)
			{
				return;
			}
			throw ex;
		}

		public static void IsResolutionRequired(AndroidJavaObject friendsSharingConsentException, Action<bool> cb)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%3777 Add)");
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.games.bridge.HelperFragment");
			using (androidJavaClass)
			{
				androidJavaClass.CallStatic<bool>("isResolutionRequired", new object[1] { friendsSharingConsentException });
				cb(__Rewind.Opaque<byte>("__frame()") != 0);
			}
		}

		public static void AskForLoadFriendsResolution(AndroidJavaObject friendsSharingConsentException, Action<UIStatus> cb)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.games.bridge.HelperFragment");
			AndroidJavaClass androidJavaClass2 = androidJavaClass;
			Exception ex = null;
			try
			{
				androidJavaClass.CallStatic<AndroidJavaObject>("askForLoadFriendsResolution", new object[2]
				{
					GetActivity(),
					friendsSharingConsentException
				});
				Exception ex2 = null;
				Exception ex3 = ex2;
				Exception ex5;
				try
				{
					Action<int> callback = (int uiCode) =>
					{
						__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%1266 Add)");
						int num = uiCode;
						GooglePlayGames.OurUtils.Logger.d("AskForLoadFriendsResolution result " + num);
						Action<UIStatus> action = cb;
						action((UIStatus)__Rewind.Opaque<int>("__frame()"));
					};
					AndroidTaskUtils.AddOnSuccessListener((AndroidJavaObject)(object)ex2, callback);
					Action<AndroidJavaObject> callback2 = (AndroidJavaObject exception) =>
					{
						__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%974 Add)");
						long num = 0L;
						GooglePlayGames.OurUtils.Logger.e("AskForLoadFriendsResolution failed with exception");
						Action<UIStatus> action = cb;
						num = (num & 0xFFFFFFFFL) | -8589934592L;
						action((UIStatus)__Rewind.Opaque<int>("__frame()"));
					};
					AndroidTaskUtils.AddOnFailureListener((AndroidJavaObject)(object)ex3, callback2);
				}
				catch (Exception ex4)
				{
					ex2 = ex4;
					ex5 = ex4;
					goto IL_0094;
				}
				ex5 = null;
				goto IL_0094;
				IL_0094:
				((IDisposable)ex3)?.Dispose();
				if (ex5 != null)
				{
					throw ex5;
				}
			}
			catch (Exception ex6)
			{
				ex = ex6;
			}
			((IDisposable)androidJavaClass2)?.Dispose();
			if (ex == null)
			{
				return;
			}
			throw ex;
		}

		public static void ShowSelectSnapshotUI(bool showCreateSaveUI, bool showDeleteSaveUI, int maxDisplayedSavedGames, string uiTitle, Action<SelectUIStatus, ISavedGameMetadata> cb)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.games.bridge.HelperFragment");
			AndroidJavaClass androidJavaClass2 = androidJavaClass;
			Exception ex = null;
			try
			{
				object[] array = new object[5]
				{
					GetActivity(),
					uiTitle,
					null,
					null,
					null
				};
				bool flag = showCreateSaveUI;
				array[2] = flag;
				bool flag2 = showDeleteSaveUI;
				array[3] = flag2;
				array[4] = maxDisplayedSavedGames;
				androidJavaClass.CallStatic<AndroidJavaObject>("showSelectSnapshotUi", array);
				Exception ex2 = null;
				Exception ex3 = ex2;
				Exception ex5;
				try
				{
					Action<AndroidJavaObject> callback = (AndroidJavaObject result) =>
					{
						//IL_00a5: Expected I4, but got Obj
						long num = 0L;
						long num2 = 0L;
						result.Get<int>("status");
						int num3 = (int)num;
						SelectUIStatus selectUIStatus = (SelectUIStatus)num3;
						GooglePlayGames.OurUtils.Logger.d("ShowSelectSnapshotUI result " + selectUIStatus);
						result.Get<AndroidJavaObject>("metadata");
						AndroidSnapshotMetadata arg;
						if (num2 != 0L)
						{
							AndroidSnapshotMetadata androidSnapshotMetadata = new AndroidSnapshotMetadata(__Rewind.Reference<AndroidJavaObject>(num2), null);
							arg = androidSnapshotMetadata;
						}
						else
						{
							arg = null;
						}
						Action<SelectUIStatus, ISavedGameMetadata> action = cb;
						num = (num & -4294967296L) | (long)((ulong)(uint)num3 & 0xFFFFFFFFuL);
						action((SelectUIStatus)(object)selectUIStatus, arg);
					};
					AndroidTaskUtils.AddOnSuccessListener((AndroidJavaObject)(object)ex2, callback);
					Action<AndroidJavaObject> callback2 = (AndroidJavaObject exception) =>
					{
						__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%976 Add)");
						long num = 0L;
						GooglePlayGames.OurUtils.Logger.e("ShowSelectSnapshotUI failed with exception");
						Action<SelectUIStatus, ISavedGameMetadata> action = cb;
						num = (num & 0xFFFFFFFFL) | -4294967296L;
						action((SelectUIStatus)__Rewind.Opaque<int>("__frame()"), null);
					};
					AndroidTaskUtils.AddOnFailureListener((AndroidJavaObject)(object)ex3, callback2);
				}
				catch (Exception ex4)
				{
					ex2 = ex4;
					ex5 = ex4;
					goto IL_00cb;
				}
				ex5 = null;
				goto IL_00cb;
				IL_00cb:
				((IDisposable)ex3)?.Dispose();
				if (ex5 != null)
				{
					throw ex5;
				}
			}
			catch (Exception ex6)
			{
				ex = ex6;
			}
			((IDisposable)androidJavaClass2)?.Dispose();
			if (ex == null)
			{
				return;
			}
			throw ex;
		}
	}
}
