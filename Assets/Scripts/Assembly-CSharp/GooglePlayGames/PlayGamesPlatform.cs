using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.Events;
using GooglePlayGames.BasicApi.Nearby;
using GooglePlayGames.BasicApi.SavedGame;
using GooglePlayGames.BasicApi.Video;
using GooglePlayGames.OurUtils;
using UnityEngine;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames
{
	public class PlayGamesPlatform : ISocialPlatform
	{
		[CompilerGenerated]
		private sealed class __c__DisplayClass87_0<T>
		{
			public Action<T> toConvert;

			internal void ToOnGameThread__b__1(T val)
			{
				__c__DisplayClass87_1<T> CS_8__locals3 = (__c__DisplayClass87_1<T>)FormatterServices.GetUninitializedObject(typeof(__c__DisplayClass87_1<T>));
				CS_8__locals3.CS_8__locals1 = this;
				CS_8__locals3.val = val;
				Action action = () =>
				{
					__Rewind.Note("1 part(s) of this method were not recovered: SharedPassed value used as data (%539 Phi)");
					Action<T> action2 = CS_8__locals3.CS_8__locals1.toConvert;
					if (!typeof(T).IsValueType)
					{
					}
					action2(__Rewind.Opaque<T>("__sharedpassed()"));
				};
				PlayGamesHelperObject.RunOnGameThread(action);
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass87_1<T>
		{
			public T val;

			public __c__DisplayClass87_0<T> CS_8__locals1;

			internal void ToOnGameThread__b__2()
			{
				__Rewind.Note("1 part(s) of this method were not recovered: SharedPassed value used as data (%539 Phi)");
				Action<T> action = CS_8__locals1.toConvert;
				if (!typeof(T).IsValueType)
				{
				}
				action(__Rewind.Opaque<T>("__sharedpassed()"));
			}
		}

		private static PlayGamesPlatform sInstance;

		private static bool sNearbyInitializePending;

		private static INearbyConnectionClient sNearbyConnectionClient;

		private readonly PlayGamesClientConfiguration mConfiguration;

		private PlayGamesLocalUser mLocalUser;

		private IPlayGamesClient mClient;

		private string mDefaultLbUi;

		private Dictionary<string, string> mIdMap = new Dictionary<string, string>();

		public static bool DebugLogEnabled
		{
			get
			{
				return GooglePlayGames.OurUtils.Logger.DebugLogEnabled;
			}
			set
			{
				GooglePlayGames.OurUtils.Logger.DebugLogEnabled = value;
			}
		}

		public static PlayGamesPlatform Instance
		{
			get
			{
				if (sInstance == null)
				{
					GooglePlayGames.OurUtils.Logger.d("Instance was not initialized, using default configuration.");
					PlayGamesClientConfiguration defaultConfiguration = PlayGamesClientConfiguration.DefaultConfiguration;
					InitializeInstance(defaultConfiguration);
				}
				return sInstance;
			}
		}

		public static INearbyConnectionClient Nearby
		{
			get
			{
				if (sNearbyConnectionClient == null && !sNearbyInitializePending)
				{
					sNearbyInitializePending = true;
					InitializeNearby(null);
				}
				return sNearbyConnectionClient;
			}
		}

		public ISavedGameClient SavedGame
		{
			get
			{
				IPlayGamesClient playGamesClient = mClient;
				return playGamesClient.GetSavedGameClient();
			}
		}

		public IEventsClient Events
		{
			get
			{
				IPlayGamesClient playGamesClient = mClient;
				return playGamesClient.GetEventsClient();
			}
		}

		public IVideoClient Video
		{
			get
			{
				IPlayGamesClient playGamesClient = mClient;
				return playGamesClient.GetVideoClient();
			}
		}

		public ILocalUser localUser => mLocalUser;

		internal PlayGamesPlatform(IPlayGamesClient client)
		{
			long bits = 0L;
			Misc.CheckNotNull(client);
			mClient = __Rewind.Reference<IPlayGamesClient>(bits);
			PlayGamesLocalUser playGamesLocalUser = new PlayGamesLocalUser(this);
			mLocalUser = playGamesLocalUser;
			mConfiguration = PlayGamesClientConfiguration.DefaultConfiguration;
		}

		private PlayGamesPlatform(PlayGamesClientConfiguration configuration)
		{
			GooglePlayGames.OurUtils.Logger.d("Creating new PlayGamesPlatform");
			PlayGamesLocalUser playGamesLocalUser = new PlayGamesLocalUser(this);
			mLocalUser = playGamesLocalUser;
			mConfiguration = configuration;
		}

		public static void InitializeInstance(PlayGamesClientConfiguration configuration)
		{
			if (sInstance != null)
			{
				PlayGamesPlatform playGamesPlatform = sInstance;
				PlayGamesClientConfiguration playGamesClientConfiguration = playGamesPlatform.mConfiguration;
				if (!(playGamesClientConfiguration != configuration))
				{
					GooglePlayGames.OurUtils.Logger.w("PlayGamesPlatform already initialized. Ignoring this call.");
					return;
				}
			}
			PlayGamesPlatform playGamesPlatform2 = new PlayGamesPlatform(configuration);
			sInstance = playGamesPlatform2;
		}

		public static void InitializeNearby(Action<INearbyConnectionClient> callback)
		{
			Debug.Log("Calling InitializeNearby!");
			if (sNearbyConnectionClient != null)
			{
				if (callback != null)
				{
					Debug.Log("Nearby Already initialized: calling callback directly");
					Action<INearbyConnectionClient> action = callback;
					action(sNearbyConnectionClient);
				}
				else
				{
					Debug.Log("Nearby Already initialized");
				}
				return;
			}
			Action<INearbyConnectionClient> callback2 = (INearbyConnectionClient client) =>
			{
				Debug.Log("Nearby Client Created!!");
				sNearbyConnectionClient = client;
				Action<INearbyConnectionClient> action2 = callback;
				if (action2 != null)
				{
					action2(client);
				}
				else
				{
					Debug.Log("Initialize Nearby callback is null");
				}
			};
			NearbyConnectionClientFactory.Create(callback2);
		}

		public static PlayGamesPlatform Activate()
		{
			__Rewind.Note("3 part(s) of this method were not recovered: virtual slot 3 not found on UnityEngine.SocialPlatforms.ISocialPlatform; VTable value used as data (%1172 Load); VTable value used as data (%1176 Load)");
			GooglePlayGames.OurUtils.Logger.d("Activating PlayGamesPlatform.");
			Social.Active = Instance;
			ISocialPlatform active = Social.Active;
			long bits;
			if (active != null)
			{
				long num = __Rewind.Opaque<long>("__call_indirect(__vtable(), t1, __vtable(), 0L, 0L)");
				bits = num;
			}
			else
			{
				bits = 0L;
			}
			GooglePlayGames.OurUtils.Logger.d("PlayGamesPlatform activated: " + __Rewind.Reference<string>(bits));
			return Instance;
		}

		public void SetGravityForPopups(Gravity gravity)
		{
			IPlayGamesClient playGamesClient = mClient;
			playGamesClient.SetGravityForPopups(gravity);
		}

		public void AddIdMapping(string fromId, string toId)
		{
			mIdMap[fromId] = toId;
		}

		public void Authenticate(Action<bool> callback)
		{
			Authenticate(callback, silent: false);
		}

		public void Authenticate(Action<bool, string> callback)
		{
			Authenticate(callback, silent: false);
		}

		public void Authenticate(Action<bool> callback, bool silent)
		{
			Action<bool, string> callback2 = (bool success, string msg) =>
			{
				__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%351 Add)");
				long num = 0L;
				Action<bool> action = callback;
				num = (num & -1095216660481L) | (long)(((success ? 1uL : 0uL) & 0xFFuL) << 32);
				action(__Rewind.Opaque<byte>("__frame()") != 0);
			};
			Authenticate(callback2, silent);
		}

		public void Authenticate(Action<bool, string> callback, bool silent)
		{
			Action<SignInStatus> callback2 = (SignInStatus status) =>
			{
				//IL_00d8: Expected I4, but got I8
				__Rewind.Note("4 part(s) of this method were not recovered: Frame value used as data (%3 Add); Frame value used as data (%979 Add); Frame value used as data (%1005 Add); Frame value used as data (%1031 Add)");
				long num = 0L;
				long num2 = 0L;
				Action<bool, string> action = callback;
				long num3;
				string text;
				switch (status)
				{
				case SignInStatus.Success:
					num = (num & -256L) | 1L;
					action((byte)__Rewind.Opaque<long>("__frame()") != 0, "Authentication succeeded");
					return;
				case SignInStatus.DeveloperError:
					num2 &= -256L;
					num3 = __Rewind.Opaque<long>("__frame()");
					text = "Authentication failed - developer error";
					break;
				case SignInStatus.Canceled:
					num &= -1095216660481L;
					num3 = __Rewind.Opaque<long>("__frame()");
					text = "Authentication canceled";
					break;
				default:
					num2 &= -1095216660481L;
					num3 = __Rewind.Opaque<long>("__frame()");
					text = "Authentication failed";
					break;
				}
				action((byte)num3 != 0, text);
				GooglePlayGames.OurUtils.Logger.d(text);
			};
			Authenticate((SignInInteractivity)(~(silent ? 1u : 0u) & 1), callback2);
		}

		public void Authenticate(SignInInteractivity signInInteractivity, Action<SignInStatus> callback)
		{
			__Rewind.Note("10 part(s) of this method were not recovered: load: address with several index terms; Klass value used as data (%6156 SlotValue); InterfaceEntry value used as data (%6192 Idiom); load: address without a typed base");
			long num = 0L;
			long num2 = 0L;
			long num3 = 0L;
			if (mClient == null)
			{
				GooglePlayGames.OurUtils.Logger.d("Creating platform-specific Play Games client.");
				PlayGamesClientConfiguration config = mConfiguration;
				mClient = PlayGamesClientFactory.GetPlatformPlayGamesClient(config);
			}
			if (callback == null)
			{
				Action<SignInStatus> action = (SignInStatus status) =>
				{
				};
				callback = action;
			}
			IPlayGamesClient playGamesClient3;
			Action<SignInStatus> action5;
			IPlayGamesClient playGamesClient4;
			Action<SignInStatus> action6;
			IPlayGamesClient playGamesClient5;
			Action<SignInStatus> action7;
			IPlayGamesClient playGamesClient6;
			Action<SignInStatus> action8;
			long num4;
			long num5;
			Action<SignInStatus> action3;
			IPlayGamesClient playGamesClient2;
			int num6;
			if (signInInteractivity != SignInInteractivity.CanPromptOnce)
			{
				if (signInInteractivity == SignInInteractivity.CanPromptAlways)
				{
					IPlayGamesClient playGamesClient = mClient;
					Action<SignInStatus> action2 = (SignInStatus code) =>
					{
						__Rewind.Note("2 part(s) of this method were not recovered: Frame value used as data (%1093 Add); Frame value used as data (%1096 Add)");
						long num17 = 0L;
						if (code != SignInStatus.Canceled || Application.internetReachability != NetworkReachability.NotReachable)
						{
							Action<SignInStatus> action10 = callback;
							num17 = (num17 & 0xFFFFFFFFL) | (long)(((ulong)(uint)code & 0xFFFFFFFFuL) << 32);
							action10((SignInStatus)__Rewind.Opaque<int>("__frame()"));
						}
						else
						{
							Action<SignInStatus> action11 = callback;
							num17 = (num17 & -4294967296L) | 3L;
							action11((SignInStatus)__Rewind.Opaque<int>("__frame()"));
						}
					};
					action3 = action2;
					num4 = __Rewind.Opaque<long>("__vtable()");
					playGamesClient2 = playGamesClient;
					num5 = __Rewind.Opaque<long>("__vtable()");
					num6 = 0;
					goto IL_02bc;
				}
				if (signInInteractivity != SignInInteractivity.NoPrompt)
				{
					Action action4 = () =>
					{
						__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%347 Add)");
						long num17 = 0L;
						Action<SignInStatus> action10 = callback;
						num17 = (num17 & 0xFFFFFFFFL) | 0x700000000L;
						action10((SignInStatus)__Rewind.Opaque<int>("__frame()"));
					};
					PlayGamesHelperObject.RunOnGameThread(action4);
					return;
				}
				playGamesClient3 = mClient;
				action5 = (SignInStatus code) =>
				{
					__Rewind.Note("2 part(s) of this method were not recovered: Frame value used as data (%1093 Add); Frame value used as data (%1096 Add)");
					long num17 = 0L;
					if (code != SignInStatus.UiSignInRequired || Application.internetReachability != NetworkReachability.NotReachable)
					{
						Action<SignInStatus> action10 = callback;
						num17 = (num17 & 0xFFFFFFFFL) | (long)(((ulong)(uint)code & 0xFFFFFFFFuL) << 32);
						action10((SignInStatus)__Rewind.Opaque<int>("__frame()"));
					}
					else
					{
						Action<SignInStatus> action11 = callback;
						num17 = (num17 & -4294967296L) | 3L;
						action11((SignInStatus)__Rewind.Opaque<int>("__frame()"));
					}
				};
				if (__Rewind.Opaque<long>("__undefined()") == 0L)
				{
					playGamesClient4 = playGamesClient3;
					action6 = action5;
					goto IL_0260;
				}
				long num7 = __Rewind.Opaque<long>("__undefined()") + 8L;
				int num8 = 0;
				while (true)
				{
					ulong num9 = (ulong)(num7 + (long)(uint)num8 * 16L);
					if (__Rewind.Opaque<long>("__load8((t86 + -8L))") == __Rewind.Opaque<long>("__klass()"))
					{
						break;
					}
					long num10 = num + -1L;
					int num11 = num8 + 1;
					if (num != 1L)
					{
						num = num10;
						num8 = num11;
						continue;
					}
					goto IL_016a;
				}
				playGamesClient5 = playGamesClient3;
				action7 = action5;
			}
			else
			{
				playGamesClient6 = mClient;
				Action<SignInStatus> action11 = default;
				action8 = (SignInStatus silentSignInResultCode) =>
				{
					//IL_00f7: Expected I4, but got I8
					__Rewind.Note("3 part(s) of this method were not recovered: Frame value used as data (%4199 Add); Frame value used as data (%3422 Add); Frame value used as data (%3742 Add)");
					long num17 = 0L;
					long num18 = 0L;
					Action<SignInStatus> action12;
					long num19;
					if (silentSignInResultCode != SignInStatus.Success)
					{
						if (SignInHelper.ShouldPromptUiSignIn())
						{
							if (Application.internetReachability != NetworkReachability.NotReachable)
							{
								IPlayGamesClient playGamesClient8 = mClient;
								Action<SignInStatus> action10 = action11;
								Action<SignInStatus> callback2 = ((action10 != null) ? action10 : (action11 = (SignInStatus interactiveSignInResultCode) =>
								{
									__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%1469 Add)");
									long num20 = 0L;
									if (interactiveSignInResultCode == SignInStatus.Canceled)
									{
										GooglePlayGames.OurUtils.Logger.d("Cancelled, saving this to a shared pref");
										SignInHelper.SetPromptUiSignIn(value: false);
									}
									Action<SignInStatus> action13 = callback;
									num20 = (num20 & 0xFFFFFFFFL) | (long)(((ulong)(uint)interactiveSignInResultCode & 0xFFFFFFFFuL) << 32);
									action13((SignInStatus)__Rewind.Opaque<int>("__frame()"));
								}));
								playGamesClient8.Authenticate(silent: false, callback2);
							}
							else
							{
								GooglePlayGames.OurUtils.Logger.d("No internet connection");
								action11 = callback;
								num17 = (num17 & 0xFFFFFFFFL) | 0x300000000L;
								action11((SignInStatus)__Rewind.Opaque<int>("__frame()"));
							}
							return;
						}
						GooglePlayGames.OurUtils.Logger.d("User cancelled sign in attempt in the previous attempt. Triggering callback with silentSignInResultCode");
						action12 = callback;
						num17 = (num17 & -4294967296L) | (long)((ulong)(uint)silentSignInResultCode & 0xFFFFFFFFuL);
						num19 = __Rewind.Opaque<long>("__frame()");
					}
					else
					{
						GooglePlayGames.OurUtils.Logger.d("Successful, triggering callback");
						action12 = callback;
						num18 &= 0xFFFFFFFFL;
						num19 = __Rewind.Opaque<long>("__frame()");
					}
					action12((SignInStatus)num19);
				};
				if (__Rewind.Opaque<long>("__undefined()") == 0L)
				{
					playGamesClient4 = playGamesClient6;
					action6 = action8;
					goto IL_0260;
				}
				long num12 = __Rewind.Opaque<long>("__undefined()") + 8L;
				int num13 = 0;
				while (true)
				{
					ulong num14 = (ulong)(num12 + (long)(uint)num13 * 16L);
					if (__Rewind.Opaque<long>("__load8((t95 + -8L))") == __Rewind.Opaque<long>("__klass()"))
					{
						break;
					}
					long num15 = num2 + -1L;
					int num16 = num13 + 1;
					if (num2 == 1L)
					{
						goto IL_0310;
					}
					num2 = num15;
					num13 = num16;
				}
				playGamesClient5 = playGamesClient6;
				action7 = action8;
			}
			IPlayGamesClient playGamesClient7 = playGamesClient5;
			Action<SignInStatus> action9 = action7;
			goto IL_0298;
			IL_0310:
			playGamesClient4 = playGamesClient6;
			action6 = action8;
			goto IL_0260;
			IL_02bc:
			__Rewind.Effect("__call_indirect(m54, m55, conv.u8(m74), m53, m56)");
			return;
			IL_0298:
			num4 = __Rewind.Opaque<long>("__load8(m30)");
			num5 = __Rewind.Opaque<long>("__load8((m30 + 8L))");
			action3 = action9;
			playGamesClient2 = playGamesClient7;
			num6 = 1;
			goto IL_02bc;
			IL_016a:
			playGamesClient4 = playGamesClient3;
			action6 = action5;
			goto IL_0260;
			IL_0260:
			num3 = __Rewind.Opaque<long>("__interfaceentry()");
			playGamesClient7 = playGamesClient4;
			action9 = action6;
			goto IL_0298;
		}

		public void Authenticate(ILocalUser unused, Action<bool> callback)
		{
			Authenticate(callback, silent: false);
		}

		public void Authenticate(ILocalUser unused, Action<bool, string> callback)
		{
			Authenticate(callback, silent: false);
		}

		public bool IsAuthenticated()
		{
			return mClient?.IsAuthenticated() ?? false;
		}

		public void SignOut()
		{
			mClient?.SignOut();
			PlayGamesLocalUser playGamesLocalUser = new PlayGamesLocalUser(this);
			mLocalUser = playGamesLocalUser;
		}

		public void LoadUsers(string[] userIds, Action<IUserProfile[]> callback)
		{
			if (IsAuthenticated())
			{
				IPlayGamesClient playGamesClient = mClient;
				playGamesClient.LoadUsers(userIds, callback);
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.e("GetUserId() can only be called after authentication.");
				IUserProfile[] obj = new IUserProfile[0];
				callback(obj);
			}
		}

		public string GetUserId()
		{
			if (IsAuthenticated())
			{
				IPlayGamesClient playGamesClient = mClient;
				return playGamesClient.GetUserId();
			}
			GooglePlayGames.OurUtils.Logger.e("GetUserId() can only be called after authentication.");
			return "0";
		}

		public string GetIdToken()
		{
			IPlayGamesClient playGamesClient = mClient;
			if (playGamesClient != null)
			{
				return playGamesClient.GetIdToken();
			}
			GooglePlayGames.OurUtils.Logger.e("No client available, returning null.");
			return null;
		}

		public string GetServerAuthCode()
		{
			IPlayGamesClient playGamesClient = mClient;
			if (playGamesClient != null && playGamesClient.IsAuthenticated())
			{
				IPlayGamesClient playGamesClient2 = mClient;
				return playGamesClient2.GetServerAuthCode();
			}
			return null;
		}

		public void GetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback)
		{
			IPlayGamesClient playGamesClient = mClient;
			if (playGamesClient != null)
			{
				bool flag = playGamesClient.IsAuthenticated();
				IPlayGamesClient playGamesClient2 = mClient;
				Action<string> callback2;
				int num;
				int num2;
				if (flag)
				{
					callback2 = callback;
					num = 0;
					num2 = (reAuthenticateIfNeeded ? 1 : 0);
				}
				else
				{
					if (playGamesClient2 == null || !reAuthenticateIfNeeded)
					{
						goto IL_0072;
					}
					Action<SignInStatus> action = (SignInStatus status) =>
					{
						if (status != SignInStatus.Success)
						{
							GooglePlayGames.OurUtils.Logger.e("Re-authentication failed: " + status);
							Action<string> action3 = callback;
							action3(null);
						}
						else
						{
							IPlayGamesClient playGamesClient3 = mClient;
							Action<string> action4 = callback;
							string serverAuthCode = playGamesClient3.GetServerAuthCode();
							action4(serverAuthCode);
						}
					};
					num = 1;
					callback2 = (Action<string>)(object)action;
					num2 = 0;
				}
				if (num == 0)
				{
					playGamesClient2.GetAnotherServerAuthCode((byte)num2 != 0, callback2);
				}
				else
				{
					playGamesClient2.Authenticate((byte)num2 != 0, (Action<SignInStatus>)(object)callback2);
				}
				return;
			}
			goto IL_0072;
			IL_0072:
			GooglePlayGames.OurUtils.Logger.e("Cannot call GetAnotherServerAuthCode: not authenticated");
			Action<string> action2 = callback;
			action2(null);
		}

		public string GetUserEmail()
		{
			IPlayGamesClient playGamesClient = mClient;
			return playGamesClient.GetUserEmail();
		}

		public void GetPlayerStats(Action<CommonStatusCodes, PlayerStats> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%2321 Add)");
			long num = 0L;
			IPlayGamesClient playGamesClient = mClient;
			if (playGamesClient != null && playGamesClient.IsAuthenticated())
			{
				IPlayGamesClient playGamesClient2 = mClient;
				playGamesClient2.GetPlayerStats(callback);
				return;
			}
			GooglePlayGames.OurUtils.Logger.e("GetPlayerStats can only be called after authentication.");
			PlayerStats arg = new PlayerStats();
			num = (num & 0xFFFFFFFFL) | 0x400000000L;
			callback((CommonStatusCodes)__Rewind.Opaque<int>("__frame()"), arg);
		}

		public string GetUserDisplayName()
		{
			if (IsAuthenticated())
			{
				IPlayGamesClient playGamesClient = mClient;
				return playGamesClient.GetUserDisplayName();
			}
			GooglePlayGames.OurUtils.Logger.e("GetUserDisplayName can only be called after authentication.");
			return string.Empty;
		}

		public string GetUserImageUrl()
		{
			if (IsAuthenticated())
			{
				IPlayGamesClient playGamesClient = mClient;
				return playGamesClient.GetUserImageUrl();
			}
			GooglePlayGames.OurUtils.Logger.e("GetUserImageUrl can only be called after authentication.");
			return null;
		}

		public void ReportProgress(string achievementID, double progress, Action<bool> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%5469 Add)");
			long num = 0L;
			callback = ToOnGameThread(callback);
			if (IsAuthenticated())
			{
				string text = achievementID;
				GooglePlayGames.OurUtils.Logger.d("ReportProgress, " + text + ", " + progress);
				achievementID = MapId(achievementID);
				if (progress < 1E-06)
				{
					GooglePlayGames.OurUtils.Logger.d("Progress 0.00 interpreted as request to reveal.");
					IPlayGamesClient playGamesClient = mClient;
					playGamesClient.RevealAchievement(achievementID, callback);
					return;
				}
				IPlayGamesClient playGamesClient2 = mClient;
				Action<Achievement[]> callback2 = (Achievement[] ach) =>
				{
					//IL_009d: Expected I4, but got I8
					__Rewind.Note("2 part(s) of this method were not recovered: Frame value used as data (%3693 Add); Frame value used as data (%5050 Add)");
					long num2 = 0L;
					if (ach.Length < 1)
					{
						goto IL_005f;
					}
					long num3 = 0L;
					while (!(ach[num3].Id == achievementID))
					{
						long num4 = num3 + 1L;
						if (num3 + 1 < ach.Length)
						{
							num3 = num4;
							continue;
						}
						goto IL_005f;
					}
					if (ach[num3].IsIncremental)
					{
						GooglePlayGames.OurUtils.Logger.d("Progress " + progress + " interpreted as incremental target (approximate).");
						double num5 = progress;
						if (0.0 <= num5 && num5 <= 1.0)
						{
							GooglePlayGames.OurUtils.Logger.w("Progress " + progress + " is less than or equal to 1. You might be trying to use values in the range of [0,1], while values are expected to be within the range [0,100]. If you are using the latter, you can safely ignore this message.");
						}
						double num6 = progress;
						IPlayGamesClient playGamesClient3 = mClient;
						int totalSteps = ach[num3].TotalSteps;
						int steps;
						if (!(100.0 <= num6))
						{
							double num7 = num6 * (double)totalSteps / 100.0;
							steps = (int)num7;
						}
						else
						{
							steps = totalSteps;
						}
						playGamesClient3.SetStepsAtLeast(achievementID, steps, callback);
						return;
					}
					double num8 = progress;
					string text2 = progress.ToString();
					if (100.0 <= num8)
					{
						GooglePlayGames.OurUtils.Logger.d("Progress " + text2 + " interpreted as UNLOCK.");
						IPlayGamesClient playGamesClient4 = mClient;
						playGamesClient4.UnlockAchievement(achievementID, callback);
						return;
					}
					GooglePlayGames.OurUtils.Logger.d("Progress " + text2 + " not enough to unlock non-incremental achievement.");
					Action<bool> action2 = callback;
					num2 &= -256L;
					long num9 = __Rewind.Opaque<long>("__frame()");
					goto IL_0095;
					IL_005f:
					GooglePlayGames.OurUtils.Logger.e("Unable to locate achievement " + achievementID);
					action2 = callback;
					num2 &= -1095216660481L;
					num9 = __Rewind.Opaque<long>("__frame()");
					goto IL_0095;
					IL_0095:
					action2((byte)num9 != 0);
				};
				playGamesClient2.LoadAchievements(callback2);
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.e("ReportProgress can only be called after authentication.");
				Action<bool> action = callback;
				num &= -1095216660481L;
				action(__Rewind.Opaque<byte>("__frame()") != 0);
			}
		}

		internal static int progressToSteps(double progress, int totalSteps)
		{
			if (!(100.0 <= progress))
			{
				return (int)((double)totalSteps * progress / 100.0);
			}
			return totalSteps;
		}

		public void RevealAchievement(string achievementID, Action<bool> callback = null)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%2319 Add)");
			long num = 0L;
			if (IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.d("RevealAchievement: " + achievementID);
				string achievementId = MapId(achievementID);
				IPlayGamesClient playGamesClient = mClient;
				playGamesClient.RevealAchievement(achievementId, callback);
				return;
			}
			GooglePlayGames.OurUtils.Logger.e("RevealAchievement can only be called after authentication.");
			if (callback != null)
			{
				num &= -1095216660481L;
				callback(__Rewind.Opaque<byte>("__frame()") != 0);
			}
		}

		public void UnlockAchievement(string achievementID, Action<bool> callback = null)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%2319 Add)");
			long num = 0L;
			if (IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.d("UnlockAchievement: " + achievementID);
				string achievementId = MapId(achievementID);
				IPlayGamesClient playGamesClient = mClient;
				playGamesClient.UnlockAchievement(achievementId, callback);
				return;
			}
			GooglePlayGames.OurUtils.Logger.e("UnlockAchievement can only be called after authentication.");
			if (callback != null)
			{
				num &= -1095216660481L;
				callback(__Rewind.Opaque<byte>("__frame()") != 0);
			}
		}

		public void IncrementAchievement(string achievementID, int steps, Action<bool> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%2753 Add)");
			int steps2 = steps;
			if (IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.d("IncrementAchievement: " + achievementID + ", steps " + steps2);
				string achievementId = MapId(achievementID);
				IPlayGamesClient playGamesClient = mClient;
				playGamesClient.IncrementAchievement(achievementId, steps2, callback);
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.e("IncrementAchievement can only be called after authentication.");
				callback?.Invoke(__Rewind.Opaque<byte>("__frame()") != 0);
			}
		}

		public void SetStepsAtLeast(string achievementID, int steps, Action<bool> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%2753 Add)");
			int steps2 = steps;
			if (IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.d("SetStepsAtLeast: " + achievementID + ", steps " + steps2);
				string achId = MapId(achievementID);
				IPlayGamesClient playGamesClient = mClient;
				playGamesClient.SetStepsAtLeast(achId, steps2, callback);
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.e("SetStepsAtLeast can only be called after authentication.");
				callback?.Invoke(__Rewind.Opaque<byte>("__frame()") != 0);
			}
		}

		public void LoadAchievementDescriptions(Action<IAchievementDescription[]> callback)
		{
			//IL_0048: Expected I, but got I8
			//IL_0059: Expected I, but got I8
			//IL_0083: Expected I8, but got I
			__Rewind.Note("3 part(s) of this method were not recovered: VTable value used as data (%1935 Load); indirect call through Val; VTable value used as data (%1938 Load)");
			if (IsAuthenticated())
			{
				IPlayGamesClient playGamesClient = mClient;
				Action<Achievement[]> action = (Achievement[] ach) =>
				{
					IAchievementDescription[] array = new IAchievementDescription[ach.Length];
					if (array.Length >= 1)
					{
						long num3 = 0L;
						while (true)
						{
							Achievement ach2 = ach[num3];
							PlayGamesAchievement playGamesAchievement = new PlayGamesAchievement(ach2);
							array[num3] = playGamesAchievement;
							long num4 = num3 + 1L;
							if (num4 >= array.Length)
							{
								break;
							}
							num3 = num4;
						}
					}
					Action<IAchievementDescription[]> action4 = callback;
					action4(array);
				};
				playGamesClient.LoadAchievements(action);
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.e("LoadAchievementDescriptions can only be called after authentication.");
				if (callback != null)
				{
					callback(new IAchievementDescription[0]);
				}
			}
		}

		public void LoadAchievements(Action<IAchievement[]> callback)
		{
			//IL_007b: Expected I8, but got I
			//IL_0048: Expected I, but got I8
			//IL_0059: Expected I, but got I8
			__Rewind.Note("3 part(s) of this method were not recovered: VTable value used as data (%1935 Load); indirect call through Val; VTable value used as data (%1938 Load)");
			if (IsAuthenticated())
			{
				IPlayGamesClient playGamesClient = mClient;
				Action<Achievement[]> action = (Achievement[] ach) =>
				{
					IAchievement[] array = new IAchievement[ach.Length];
					if (array.Length >= 1)
					{
						long num3 = 0L;
						while (true)
						{
							Achievement ach2 = ach[num3];
							PlayGamesAchievement playGamesAchievement = new PlayGamesAchievement(ach2);
							array[num3] = playGamesAchievement;
							long num4 = num3 + 1L;
							if (num4 >= array.Length)
							{
								break;
							}
							num3 = num4;
						}
					}
					Action<IAchievement[]> action4 = callback;
					action4(array);
				};
				playGamesClient.LoadAchievements(action);
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.e("LoadAchievements can only be called after authentication.");
				if (callback != null)
				{
					callback(new IAchievement[0]);
				}
			}
		}

		public IAchievement CreateAchievement()
		{
			return new PlayGamesAchievement();
		}

		public void ReportScore(long score, string board, Action<bool> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%2757 Add)");
			long num = 0L;
			long score2 = score;
			if (IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.d("ReportScore: score=" + score2 + ", board=" + board);
				string leaderboardId = MapId(board);
				IPlayGamesClient playGamesClient = mClient;
				playGamesClient.SubmitScore(leaderboardId, score2, callback);
				return;
			}
			GooglePlayGames.OurUtils.Logger.e("ReportScore can only be called after authentication.");
			if (callback != null)
			{
				num &= -1095216660481L;
				callback(__Rewind.Opaque<byte>("__frame()") != 0);
			}
		}

		public void ReportScore(long score, string board, string metadata, Action<bool> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%4227 Add)");
			long num = 0L;
			long score2 = score;
			if (IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.d("ReportScore: score=" + score2 + ", board=" + board + " metadata=" + metadata);
				string leaderboardId = MapId(board);
				IPlayGamesClient playGamesClient = mClient;
				playGamesClient.SubmitScore(leaderboardId, score2, metadata, callback);
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.e("ReportScore can only be called after authentication.");
				if (callback != null)
				{
					num &= -1095216660481L;
					callback(__Rewind.Opaque<byte>("__frame()") != 0);
				}
			}
		}

		public void LoadScores(string leaderboardId, Action<IScore[]> callback)
		{
			IPlayGamesClient playGamesClient = mClient;
			int rowCount = playGamesClient.LeaderboardMaxResults();
			Action<LeaderboardScoreData> callback2 = (LeaderboardScoreData scoreData) =>
			{
				Action<IScore[]> action = callback;
				IScore[] scores = scoreData.Scores;
				action(scores);
			};
			LoadScores(leaderboardId, LeaderboardStart.PlayerCentered, rowCount, LeaderboardCollection.Public, LeaderboardTimeSpan.AllTime, callback2);
		}

		public void LoadScores(string leaderboardId, LeaderboardStart start, int rowCount, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan, Action<LeaderboardScoreData> callback)
		{
			if (IsAuthenticated())
			{
				IPlayGamesClient playGamesClient = mClient;
				playGamesClient.LoadScores(leaderboardId, start, rowCount, collection, timeSpan, callback);
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.e("LoadScores can only be called after authentication.");
				LeaderboardScoreData obj = new LeaderboardScoreData(leaderboardId, ResponseStatus.NotAuthorized);
				callback(obj);
			}
		}

		public void LoadMoreScores(ScorePageToken token, int rowCount, Action<LeaderboardScoreData> callback)
		{
			if (IsAuthenticated())
			{
				IPlayGamesClient playGamesClient = mClient;
				playGamesClient.LoadMoreScores(token, rowCount, callback);
				return;
			}
			GooglePlayGames.OurUtils.Logger.e("LoadMoreScores can only be called after authentication.");
			string leaderboardId = token.LeaderboardId;
			LeaderboardScoreData obj = new LeaderboardScoreData(leaderboardId, ResponseStatus.NotAuthorized);
			callback(obj);
		}

		public ILeaderboard CreateLeaderboard()
		{
			string id = mDefaultLbUi;
			return new PlayGamesLeaderboard(id);
		}

		public void ShowAchievementsUI()
		{
			ShowAchievementsUI(null);
		}

		public void ShowAchievementsUI(Action<UIStatus> callback)
		{
			if (IsAuthenticated())
			{
				string text2;
				if (callback != null)
				{
					string text = callback.ToString();
					text2 = text;
				}
				else
				{
					text2 = null;
				}
				GooglePlayGames.OurUtils.Logger.d("ShowAchievementsUI callback is " + text2);
				IPlayGamesClient playGamesClient = mClient;
				playGamesClient.ShowAchievementsUI(callback);
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.e("ShowAchievementsUI can only be called after authentication.");
			}
		}

		public void ShowLeaderboardUI()
		{
			GooglePlayGames.OurUtils.Logger.d("ShowLeaderboardUI with default ID");
			ShowLeaderboardUI(MapId(mDefaultLbUi), LeaderboardTimeSpan.AllTime, null);
		}

		public void ShowLeaderboardUI(string leaderboardId)
		{
			string leaderboardId2;
			if (leaderboardId != null)
			{
				string text = MapId(leaderboardId);
				leaderboardId2 = text;
			}
			else
			{
				leaderboardId2 = null;
			}
			ShowLeaderboardUI(leaderboardId2, LeaderboardTimeSpan.AllTime, null);
		}

		public void ShowLeaderboardUI(string leaderboardId, Action<UIStatus> callback)
		{
			ShowLeaderboardUI(leaderboardId, LeaderboardTimeSpan.AllTime, callback);
		}

		public void ShowLeaderboardUI(string leaderboardId, LeaderboardTimeSpan span, Action<UIStatus> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%2592 Add)");
			long num = 0L;
			if (IsAuthenticated())
			{
				string text2;
				if (callback != null)
				{
					string text = callback.ToString();
					text2 = text;
				}
				else
				{
					text2 = null;
				}
				GooglePlayGames.OurUtils.Logger.d("ShowLeaderboardUI, lbId=" + leaderboardId + " callback is " + text2);
				IPlayGamesClient playGamesClient = mClient;
				playGamesClient.ShowLeaderboardUI(leaderboardId, span, callback);
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.e("ShowLeaderboardUI can only be called after authentication.");
				if (callback != null)
				{
					num = (num & 0xFFFFFFFFL) | -12884901888L;
					callback((UIStatus)__Rewind.Opaque<int>("__frame()"));
				}
			}
		}

		public void SetDefaultLeaderboardForUI(string lbid)
		{
			GooglePlayGames.OurUtils.Logger.d("SetDefaultLeaderboardForUI: " + lbid);
			string text2;
			if (lbid != null)
			{
				string text = MapId(lbid);
				text2 = text;
			}
			else
			{
				text2 = null;
			}
			mDefaultLbUi = text2;
		}

		public void LoadFriends(ILocalUser user, Action<bool> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%1600 Add)");
			long num = 0L;
			if (IsAuthenticated())
			{
				IPlayGamesClient playGamesClient = mClient;
				playGamesClient.LoadFriends(callback);
				return;
			}
			GooglePlayGames.OurUtils.Logger.e("LoadScores can only be called after authentication.");
			if (callback != null)
			{
				num &= -1095216660481L;
				callback(__Rewind.Opaque<byte>("__frame()") != 0);
			}
		}

		public void LoadScores(ILeaderboard board, Action<bool> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%7523 Add)");
			long num = 0L;
			if (IsAuthenticated())
			{
				ILeaderboard leaderboard = board;
				TimeScope timeScope = leaderboard.timeScope;
				ILeaderboard leaderboard2 = board;
				int timeSpan = timeScope switch
				{
					TimeScope.Week => 2, 
					TimeScope.Today => 1, 
					_ => 3, 
				};
				((PlayGamesLeaderboard)leaderboard2).loading = true;
				string text = leaderboard2.ToString();
				Action<bool> action = callback;
				string text3;
				if (action != null)
				{
					string text2 = action.ToString();
					text3 = text2;
				}
				else
				{
					text3 = null;
				}
				GooglePlayGames.OurUtils.Logger.d("LoadScores, board=" + text + " callback is " + text3);
				ILeaderboard leaderboard3 = board;
				IPlayGamesClient playGamesClient = mClient;
				string id = leaderboard3.id;
				ILeaderboard leaderboard4 = board;
				_ = (uint)leaderboard4.range.count;
				bool flag = leaderboard4.range.count < 1;
				int count = leaderboard4.range.count;
				bool flag2 = 0 < count;
				IPlayGamesClient playGamesClient2 = ((0 >= count) ? playGamesClient : null);
				string text4 = ((0 >= count) ? id : null);
				IPlayGamesClient playGamesClient3 = ((0 >= count) ? null : playGamesClient);
				string text5 = ((0 >= count) ? null : id);
				int start;
				int rowCount;
				IPlayGamesClient playGamesClient4;
				string leaderboardId;
				if (count > 0)
				{
					ILeaderboard leaderboard5 = board;
					start = (int)((flag2 ? 1u : 0u) << 1);
					rowCount = leaderboard5.range.count;
					playGamesClient4 = playGamesClient3;
					leaderboardId = text5;
				}
				else
				{
					IPlayGamesClient playGamesClient5 = mClient;
					start = (int)((flag ? 1u : 0u) << 1);
					rowCount = playGamesClient5.LeaderboardMaxResults();
					playGamesClient4 = playGamesClient2;
					leaderboardId = text4;
				}
				ILeaderboard leaderboard6 = board;
				UserScope userScope = leaderboard6.userScope;
				Action<LeaderboardScoreData> callback2 = (LeaderboardScoreData scoreData) =>
				{
					HandleLoadingScores((PlayGamesLeaderboard)board, scoreData, callback);
				};
				playGamesClient4.LoadScores(leaderboardId, (LeaderboardStart)start, rowCount, (userScope != UserScope.FriendsOnly) ? LeaderboardCollection.Public : LeaderboardCollection.Social, (LeaderboardTimeSpan)timeSpan, callback2);
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.e("LoadScores can only be called after authentication.");
				Action<bool> action2 = callback;
				if (action2 != null)
				{
					num &= -1095216660481L;
					action2(__Rewind.Opaque<byte>("__frame()") != 0);
				}
			}
		}

		public void RequestPermission(string scope, Action<SignInStatus> callback)
		{
			RequestPermissions(new string[1] { scope }, callback);
		}

		public void RequestPermissions(string[] scopes, Action<SignInStatus> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%1595 Add)");
			long num = 0L;
			if (IsAuthenticated())
			{
				IPlayGamesClient playGamesClient = mClient;
				playGamesClient.RequestPermissions(scopes, callback);
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.e("HasPermissions can only be called after authentication.");
				num = (num & 0xFFFFFFFFL) | 0x800000000L;
				callback((SignInStatus)__Rewind.Opaque<int>("__frame()"));
			}
		}

		public bool HasPermission(string scope)
		{
			return HasPermissions(new string[1] { scope });
		}

		public bool HasPermissions(string[] scopes)
		{
			if (IsAuthenticated())
			{
				IPlayGamesClient playGamesClient = mClient;
				return playGamesClient.HasPermissions(scopes);
			}
			GooglePlayGames.OurUtils.Logger.e("HasPermissions can only be called after authentication.");
			return false;
		}

		public bool GetLoading(ILeaderboard board)
		{
			return board?.loading ?? false;
		}

		public void ShowCompareProfileWithAlternativeNameHintsUI(string userId, string otherPlayerInGameName, string currentPlayerInGameName, Action<UIStatus> callback)
		{
			//IL_0067: Expected I4, but got I8
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%2423 Add)");
			long num = 0L;
			if (IsAuthenticated())
			{
				string text2;
				if (callback != null)
				{
					string text = callback.ToString();
					text2 = text;
				}
				else
				{
					text2 = null;
				}
				GooglePlayGames.OurUtils.Logger.d("ShowCompareProfileWithAlternativeNameHintsUI, userId=" + userId + " callback is " + text2);
				IPlayGamesClient playGamesClient = mClient;
				playGamesClient.ShowCompareProfileWithAlternativeNameHintsUI(userId, otherPlayerInGameName, currentPlayerInGameName, callback);
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.e("ShowCompareProfileWithAlternativeNameHintsUI can only be called after authentication.");
				num = (num & 0xFFFFFFFFL) | -12884901888L;
				InvokeCallbackOnGameThread(callback, (UIStatus)__Rewind.Opaque<long>("__frame()"));
			}
		}

		public void GetFriendsListVisibility(bool forceReload, Action<FriendsListVisibilityStatus> callback)
		{
			//IL_0064: Expected I4, but got I8
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%2246 Add)");
			long num = 0L;
			if (IsAuthenticated())
			{
				string text2;
				if (callback != null)
				{
					string text = callback.ToString();
					text2 = text;
				}
				else
				{
					text2 = null;
				}
				GooglePlayGames.OurUtils.Logger.d("GetFriendsListVisibility, callback is " + text2);
				IPlayGamesClient playGamesClient = mClient;
				playGamesClient.GetFriendsListVisibility(forceReload, callback);
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.e("GetFriendsListVisibility can only be called after authentication.");
				num = (num & 0xFFFFFFFFL) | -21474836480L;
				InvokeCallbackOnGameThread(callback, (FriendsListVisibilityStatus)__Rewind.Opaque<long>("__frame()"));
			}
		}

		public void AskForLoadFriendsResolution(Action<UIStatus> callback)
		{
			//IL_0064: Expected I4, but got I8
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%2218 Add)");
			long num = 0L;
			if (IsAuthenticated())
			{
				string text2;
				if (callback != null)
				{
					string text = callback.ToString();
					text2 = text;
				}
				else
				{
					text2 = null;
				}
				GooglePlayGames.OurUtils.Logger.d("AskForLoadFriendsResolution callback is " + text2);
				IPlayGamesClient playGamesClient = mClient;
				playGamesClient.AskForLoadFriendsResolution(callback);
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.e("AskForLoadFriendsResolution can only be called after authentication.");
				num = (num & 0xFFFFFFFFL) | -12884901888L;
				InvokeCallbackOnGameThread(callback, (UIStatus)__Rewind.Opaque<long>("__frame()"));
			}
		}

		public LoadFriendsStatus GetLastLoadFriendsStatus()
		{
			if (IsAuthenticated())
			{
				IPlayGamesClient playGamesClient = mClient;
				return playGamesClient.GetLastLoadFriendsStatus();
			}
			GooglePlayGames.OurUtils.Logger.e("GetLastLoadFriendsStatus can only be called after authentication.");
			return LoadFriendsStatus.NotAuthorized;
		}

		public void LoadFriends(int pageSize, bool forceReload, Action<LoadFriendsStatus> callback)
		{
			//IL_0043: Expected I4, but got I8
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%1510 Add)");
			if (IsAuthenticated())
			{
				IPlayGamesClient playGamesClient = mClient;
				playGamesClient.LoadFriends(pageSize, forceReload, callback);
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.e("LoadFriends can only be called after authentication.");
				InvokeCallbackOnGameThread(callback, (LoadFriendsStatus)__Rewind.Opaque<long>("__frame()"));
			}
		}

		public void LoadMoreFriends(int pageSize, Action<LoadFriendsStatus> callback)
		{
			//IL_0042: Expected I4, but got I8
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%1484 Add)");
			if (IsAuthenticated())
			{
				IPlayGamesClient playGamesClient = mClient;
				playGamesClient.LoadMoreFriends(pageSize, callback);
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.e("LoadMoreFriends can only be called after authentication.");
				InvokeCallbackOnGameThread(callback, (LoadFriendsStatus)__Rewind.Opaque<long>("__frame()"));
			}
		}

		internal void HandleLoadingScores(PlayGamesLeaderboard board, LeaderboardScoreData scoreData, Action<bool> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%2808 Add)");
			long num = 0L;
			bool flag = board.SetFromData(scoreData);
			if (flag && !board.HasAllScores() && scoreData.NextPageToken != null)
			{
				PlayGamesLeaderboard playGamesLeaderboard = board;
				int count = playGamesLeaderboard.range.count;
				int scoreCount = playGamesLeaderboard.ScoreCount;
				IPlayGamesClient playGamesClient = mClient;
				ScorePageToken nextPageToken = scoreData.NextPageToken;
				Action<LeaderboardScoreData> callback2 = (LeaderboardScoreData nextScoreData) =>
				{
					HandleLoadingScores(board, nextScoreData, callback);
				};
				playGamesClient.LoadMoreScores(nextPageToken, count - scoreCount, callback2);
			}
			else
			{
				Action<bool> action = callback;
				num = (num & -1095216660481L) | (long)(((flag ? 1uL : 0uL) & 0xFFuL) << 32);
				action(__Rewind.Opaque<byte>("__frame()") != 0);
			}
		}

		internal IUserProfile[] GetFriends()
		{
			if (IsAuthenticated())
			{
				IPlayGamesClient playGamesClient = mClient;
				return playGamesClient.GetFriends();
			}
			GooglePlayGames.OurUtils.Logger.d("Cannot get friends when not authenticated!");
			return new IUserProfile[0];
		}

		private string MapId(string id)
		{
			long bits = 0L;
			if (id != null)
			{
				if (mIdMap.ContainsKey(id))
				{
					_ = mIdMap[id];
					GooglePlayGames.OurUtils.Logger.d("Mapping alias " + id + " to ID " + __Rewind.Reference<string>(bits));
					return __Rewind.Reference<string>(bits);
				}
				return id;
			}
			return null;
		}

		private static void InvokeCallbackOnGameThread<T>(Action<T> callback, T data)
		{
			if (callback == null)
			{
				return;
			}
			Action action = () =>
			{
				__Rewind.Note("1 part(s) of this method were not recovered: SharedPassed value used as data (%533 Phi)");
				Action<T> action2 = callback;
				if (!typeof(T).IsValueType)
				{
				}
				action2(__Rewind.Opaque<T>("__sharedpassed()"));
			};
			PlayGamesHelperObject.RunOnGameThread(action);
		}

		private static Action<T> ToOnGameThread<T>(Action<T> toConvert)
		{
			__c__DisplayClass87_0<T> CS_8__locals5 = new __c__DisplayClass87_0<T>();
			CS_8__locals5.toConvert = toConvert;
			if (CS_8__locals5.toConvert != null)
			{
				return (T val) =>
				{
					__c__DisplayClass87_1<T> CS_8__locals7 = (__c__DisplayClass87_1<T>)FormatterServices.GetUninitializedObject(typeof(__c__DisplayClass87_1<T>));
					CS_8__locals7.CS_8__locals1 = CS_8__locals5;
					CS_8__locals7.val = val;
					Action action = () =>
					{
						__Rewind.Note("1 part(s) of this method were not recovered: SharedPassed value used as data (%539 Phi)");
						Action<T> action2 = CS_8__locals7.CS_8__locals1.toConvert;
						if (!typeof(T).IsValueType)
						{
						}
						action2(__Rewind.Opaque<T>("__sharedpassed()"));
					};
					PlayGamesHelperObject.RunOnGameThread(action);
				};
			}
			return delegate
			{
			};
		}
	}
}
