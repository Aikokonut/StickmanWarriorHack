using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Threading;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.Events;
using GooglePlayGames.BasicApi.SavedGame;
using GooglePlayGames.BasicApi.Video;
using GooglePlayGames.OurUtils;
using UnityEngine;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames.Android
{
	public class AndroidClient : IPlayGamesClient
	{
		private enum AuthState
		{
			Unauthenticated,
			Authenticated
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class __c
		{
			public static readonly __c __9_ef16a332b11a;

			public static Action<Achievement[]> __9__18_2;

			public static Action __9__42_0;

			static __c()
			{
				__c obj = new __c();
				__9_ef16a332b11a = obj;
			}

			internal void Authenticate__b__18_2(Achievement[] ignore)
			{
			}

			internal void SignOut__b__42_0()
			{
				SignInHelper.SetPromptUiSignIn(value: true);
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class __c__19<T>
		{
			public static readonly __c__19<T> __9_ef16a332b11a;

			public static Action<T> __9__19_0;

			static __c__19()
			{
				__c__19<T> obj = (__c__19<T>)FormatterServices.GetUninitializedObject(typeof(__c__19<T>));
				__9_ef16a332b11a = obj;
			}

			internal void AsOnGameThreadCallback__b__19_0(T _p0_)
			{
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass18_0
		{
			public AndroidClient __4__this;

			public Action<SignInStatus> callback;

			internal void Authenticate__b__0(int result)
			{
				//IL_036f: Expected I4, but got I8
				__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%22908 Add)");
				Exception ex = null;
				long num = 0L;
				AndroidClient androidClient = __4__this;
				if (androidClient.mTokenClient == null)
				{
					androidClient.InitializeTokenClient();
				}
				AndroidJavaObject androidJavaObject2;
				Exception ex10;
				Exception ex11;
				int num4;
				if (result == 0)
				{
					object[] args = Array.Empty<object>();
					AndroidJavaObject androidJavaObject = new AndroidJavaObject("java.util.ArrayList", args);
					androidJavaObject2 = androidJavaObject;
					int num2;
					try
					{
						__c__DisplayClass18_1 obj = new __c__DisplayClass18_1();
						obj.CS_8__locals1 = this;
						__4__this.getPlayersClient().Call<AndroidJavaObject>("getCurrentPlayer", Array.Empty<object>());
						obj.taskGetPlayer = (AndroidJavaObject)(object)ex;
						__4__this.getGamesClient().Call<AndroidJavaObject>("getActivationHint", Array.Empty<object>());
						__4__this.getVideosClient().Call<AndroidJavaObject>("isCaptureSupported", Array.Empty<object>());
						obj.taskIsCaptureSupported = (AndroidJavaObject)(object)ex;
						AndroidJavaObject defaultPopupView;
						Exception ex3;
						long bits;
						if (!__4__this.mConfiguration.IsHidingPopups)
						{
							defaultPopupView = AndroidHelperFragment.GetDefaultPopupView();
							AndroidClient androidClient2 = __4__this;
							ex = null;
							try
							{
								AndroidJavaObject gamesClient = androidClient2.getGamesClient();
								gamesClient.Call<AndroidJavaObject>("setViewForPopups", new object[1] { defaultPopupView });
							}
							catch (Exception ex2)
							{
								ex = ex2;
								ex3 = ex2;
								bits = 0L;
								goto IL_0144;
							}
							ex3 = null;
							bits = num;
							goto IL_0144;
						}
						goto IL_0187;
						IL_02a7:
						num2 = 0;
						goto IL_02ab;
						IL_02ab:
						AndroidJavaClass androidJavaClass;
						((IDisposable)androidJavaClass)?.Dispose();
						if (ex != null)
						{
							throw ex;
						}
						goto end_IL_005f;
						IL_0144:
						((IDisposable)defaultPopupView)?.Dispose();
						if (ex3 == null)
						{
							androidJavaObject2.Call<bool>("add", new object[1] { __Rewind.Reference<object>(bits) });
							goto IL_0187;
						}
						throw ex3;
						IL_0187:
						androidJavaObject2.Call<bool>("add", new object[1] { obj.taskGetPlayer });
						androidJavaObject2.Call<bool>("add", new object[1] { ex });
						androidJavaObject2.Call<bool>("add", new object[1] { obj.taskIsCaptureSupported });
						string tasksClassName = TasksClassName;
						AndroidJavaClass androidJavaClass2 = new AndroidJavaClass(tasksClassName);
						androidJavaClass = androidJavaClass2;
						ex = null;
						int num3;
						byte b2;
						try
						{
							androidJavaClass2.CallStatic<AndroidJavaObject>("whenAll", new object[1] { androidJavaObject2 });
							Exception ex4 = null;
							Exception ex5 = ex4;
							Exception ex7;
							byte b;
							try
							{
								Action<AndroidJavaObject> action = obj.Authenticate__b__1;
								AndroidTaskUtils.AddOnCompleteListener((AndroidJavaObject)(object)ex4, action);
							}
							catch (Exception ex6)
							{
								ex4 = ex6;
								ex7 = ex6;
								num3 = 0;
								b = 1;
								goto IL_026a;
							}
							ex7 = null;
							num3 = 5;
							b = 0;
							goto IL_026a;
							IL_026a:
							b2 = b;
							((IDisposable)ex5)?.Dispose();
							if (ex7 != null)
							{
								throw ex7;
							}
						}
						catch (Exception ex8)
						{
							ex = ex8;
							goto IL_02a7;
						}
						if ((b2 & 1) != 0)
						{
							goto IL_02a7;
						}
						num2 = num3;
						goto IL_02ab;
						end_IL_005f:;
					}
					catch (Exception ex9)
					{
						ex10 = ex9;
						goto IL_02f8;
					}
					if (num2 != 0)
					{
						ex11 = null;
						num4 = 0;
						goto IL_0300;
					}
					ex10 = null;
					goto IL_02f8;
				}
				goto IL_0326;
				IL_02f8:
				ex11 = ex10;
				num4 = 1;
				goto IL_0300;
				IL_03a0:
				Exception ex12;
				throw ex12;
				IL_0300:
				((IDisposable)androidJavaObject2)?.Dispose();
				if (ex11 == null)
				{
					if (num4 == 0)
					{
						return;
					}
					goto IL_0326;
				}
				ex12 = ex11;
				goto IL_03a0;
				IL_0326:
				object authStateLock = __4__this.AuthStateLock;
				bool lockTaken = false;
				object obj2 = authStateLock;
				Exception ex14;
				try
				{
					Monitor.Enter(authStateLock, ref lockTaken);
					Debug.Log("Returning an error code.");
					Action<SignInStatus> action2 = callback;
					SignInHelper.ToSignInStatus(result);
					InvokeCallbackOnGameThread(action2, (SignInStatus)__Rewind.Opaque<long>("__frame()"));
				}
				catch (Exception ex13)
				{
					ex14 = ex13;
					goto IL_037e;
				}
				ex14 = null;
				goto IL_037e;
				IL_037e:
				if (lockTaken)
				{
					Monitor.Exit(obj2);
				}
				if (ex14 == null)
				{
					return;
				}
				ex12 = ex14;
				goto IL_03a0;
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass18_1
		{
			public AndroidJavaObject taskGetPlayer;

			public AndroidJavaObject taskIsCaptureSupported;

			public __c__DisplayClass18_0 CS_8__locals1;

			internal void Authenticate__b__1(AndroidJavaObject completeTask)
			{
				//IL_0322: Expected I8, but got Obj
				//IL_00a0: Expected I8, but got Obj
				//IL_038a: Expected I8, but got Obj
				//IL_01d2: Expected I8, but got Obj
				//IL_0134: Expected I4, but got I8
				//IL_01c9: Expected I4, but got I8
				//IL_041e: Expected I4, but got I8
				__Rewind.Note("13 part(s) of this method were not recovered: Frame value used as data (%4709 Add); Frame value used as data (%6487 Add); Frame value used as data (%6502 Add); an instance method called on an object of a type it cannot be called on");
				long num = 0L;
				long num2 = 0L;
				byte b = 0;
				completeTask.Call<bool>("isSuccessful", Array.Empty<object>());
				long num4;
				Exception ex2;
				int num5;
				long num3;
				if ((byte)num != 0)
				{
					taskGetPlayer.Call<AndroidJavaObject>("getResult", Array.Empty<object>());
					__c__DisplayClass18_0 obj = CS_8__locals1;
					num = 0L;
					num3 = __Rewind.Opaque<long>("__frame()");
					num4 = num;
					try
					{
						AndroidClient androidClient = obj.__4__this;
						androidClient.mUser = AndroidJavaConverter.ToPlayer(__Rewind.Reference<AndroidJavaObject>(num));
					}
					catch (Exception ex)
					{
						num = 0L;
						ex2 = ex;
						num5 = 0;
						goto IL_00ad;
					}
					ex2 = null;
					num5 = 3;
					goto IL_00ad;
				}
				CS_8__locals1.__4__this.SignOut(null);
				completeTask.Call<bool>("isCanceled", Array.Empty<object>());
				if ((byte)num != 0)
				{
					Action<SignInStatus> callback = CS_8__locals1.callback;
					num = (num & -4294967296L) | 5L;
					InvokeCallbackOnGameThread(callback, (SignInStatus)__Rewind.Opaque<long>("__frame()"));
					return;
				}
				completeTask.Call<AndroidJavaObject>("getException", Array.Empty<object>());
				num = 0L;
				num3 = __Rewind.Opaque<long>("__frame()");
				Exception ex4;
				long num6;
				try
				{
					__Rewind.Opaque<AndroidJavaObject>("__receiver(local81)").Call<string>("toString", Array.Empty<object>());
					GooglePlayGames.OurUtils.Logger.e("Authentication failed - " + __Rewind.Reference<string>(num2));
					Action<SignInStatus> callback2 = CS_8__locals1.callback;
					num2 = (num2 & -4294967296L) | 4L;
					InvokeCallbackOnGameThread(callback2, (SignInStatus)__Rewind.Opaque<long>("__frame()"));
				}
				catch (Exception ex3)
				{
					num = 0L;
					num6 = num3;
					ex4 = ex3;
					goto IL_01ed;
				}
				num6 = __Rewind.Opaque<long>("__frame()");
				ex4 = null;
				goto IL_01ed;
				IL_0394:
				if (__Rewind.Opaque<byte>("__load1(local83)") != 0)
				{
					Monitor.Exit(__Rewind.Opaque<object>("__load8(local94)"));
				}
				int num7;
				if (num == 0L)
				{
					if (num7 == 5 || num7 == 0)
					{
						CS_8__locals1.__4__this.mAuthState = AuthState.Authenticated;
						Action<SignInStatus> callback3 = CS_8__locals1.callback;
						num &= -4294967296L;
						InvokeCallbackOnGameThread(callback3, (SignInStatus)__Rewind.Opaque<long>("__frame()"));
						GooglePlayGames.OurUtils.Logger.d("Authentication succeeded");
						AndroidClient androidClient2 = CS_8__locals1.__4__this;
						Action<Achievement[]> callback4 = __c.__9__18_2 ?? (__c.__9__18_2 = __c.__9_ef16a332b11a.Authenticate__b__18_2);
						androidClient2.LoadAchievements(callback4);
					}
					return;
				}
				Exception ex5 = __Rewind.Reference<Exception>(num);
				goto IL_0473;
				IL_00ad:
				if (num4 != 0L)
				{
					__Rewind.Reference<IDisposable>(num4).Dispose();
				}
				if (ex2 == null)
				{
					if (num5 != 3 && num5 != 0)
					{
						return;
					}
					object gameServicesLock = CS_8__locals1.__4__this.GameServicesLock;
					AndroidJavaObject account = CS_8__locals1.__4__this.mTokenClient.GetAccount();
					num = 0L;
					num3 = __Rewind.Opaque<long>("__frame()");
					bool lockTaken = false;
					long num8 = __Rewind.Opaque<long>("__frame()");
					try
					{
						Monitor.Enter(gameServicesLock, ref lockTaken);
						AndroidClient androidClient3 = CS_8__locals1.__4__this;
						AndroidSavedGameClient mSavedGameClient = new AndroidSavedGameClient(androidClient3, account);
						androidClient3.mSavedGameClient = mSavedGameClient;
						AndroidClient androidClient4 = CS_8__locals1.__4__this;
						AndroidEventsClient mEventsClient = new AndroidEventsClient(account);
						androidClient4.mEventsClient = mEventsClient;
						taskIsCaptureSupported.Call<AndroidJavaObject>("getResult", Array.Empty<object>());
						num2 = 0L;
						long num9 = num2;
						Exception ex7;
						byte isCaptureSupported;
						try
						{
							__Rewind.Opaque<AndroidJavaObject>("__receiver(local100)").Call<bool>("booleanValue", Array.Empty<object>());
						}
						catch (Exception ex6)
						{
							num2 = 0L;
							ex7 = ex6;
							isCaptureSupported = 0;
							goto IL_0336;
						}
						isCaptureSupported = ((b != 0) ? ((byte)1) : ((byte)0));
						ex7 = null;
						goto IL_0336;
						IL_0336:
						if (num9 != 0L)
						{
							__Rewind.Reference<IDisposable>(num9).Dispose();
						}
						if (ex7 != null)
						{
							throw ex7;
						}
						AndroidClient androidClient5 = CS_8__locals1.__4__this;
						AndroidVideoClient mVideoClient = new AndroidVideoClient(isCaptureSupported != 0, account);
						androidClient5.mVideoClient = mVideoClient;
					}
					catch (Exception ex8)
					{
						num = 0L;
						num7 = 0;
						goto IL_0394;
					}
					num7 = 5;
					goto IL_0394;
				}
				ex5 = ex2;
				goto IL_0473;
				IL_0473:
				throw ex5;
				IL_01ed:
				long num10 = __Rewind.Opaque<long>("__load8(m52)");
				if (num10 != 0L)
				{
					__Rewind.Reference<IDisposable>(num10).Dispose();
				}
				if (ex4 == null)
				{
					return;
				}
				throw ex4;
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass19_0<T>
		{
			public Action<T> callback;

			internal void AsOnGameThreadCallback__b__1(T result)
			{
				InvokeCallbackOnGameThread(callback, result);
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass20_0
		{
			public Action callback;

			internal void InvokeCallbackOnGameThread__b__0()
			{
				Action action = callback;
				action();
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass21_0<T>
		{
			public Action<T> callback;

			public T data;

			internal void InvokeCallbackOnGameThread__b__0()
			{
				__Rewind.Note("1 part(s) of this method were not recovered: SharedPassed value used as data (%533 Phi)");
				Action<T> action = callback;
				if (!typeof(T).IsValueType)
				{
				}
				action(__Rewind.Opaque<T>("__sharedpassed()"));
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass22_0<T1, T2>
		{
			public Action<T1, T2> toInvokeOnGameThread;

			internal void AsOnGameThreadCallback__b__0(T1 result1, T2 result2)
			{
				__c__DisplayClass22_1<T1, T2> obj = (__c__DisplayClass22_1<T1, T2>)FormatterServices.GetUninitializedObject(typeof(__c__DisplayClass22_1<T1, T2>));
				obj.CS_8__locals1 = this;
				obj.result1 = result1;
				obj.result2 = result2;
				if (toInvokeOnGameThread != null)
				{
					Action action = obj.AsOnGameThreadCallback__b__1;
					PlayGamesHelperObject.RunOnGameThread(action);
				}
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass22_1<T1, T2>
		{
			public T1 result1;

			public T2 result2;

			public __c__DisplayClass22_0<T1, T2> CS_8__locals1;

			internal void AsOnGameThreadCallback__b__1()
			{
				__Rewind.Note("2 part(s) of this method were not recovered: SharedPassed value used as data (%866 Phi); SharedPassed value used as data (%871 Phi)");
				Action<T1, T2> action = CS_8__locals1.toInvokeOnGameThread;
				if (!typeof(T1).IsValueType)
				{
				}
				if (!typeof(T2).IsValueType)
				{
				}
				action(__Rewind.Opaque<T1>("__sharedpassed()"), __Rewind.Opaque<T2>("__sharedpassed()"));
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass23_0<T1, T2>
		{
			public Action<T1, T2> callback;

			public T1 t1;

			public T2 t2;

			internal void InvokeCallbackOnGameThread__b__0()
			{
				__Rewind.Note("2 part(s) of this method were not recovered: SharedPassed value used as data (%860 Phi); SharedPassed value used as data (%865 Phi)");
				Action<T1, T2> action = callback;
				if (!typeof(T1).IsValueType)
				{
				}
				if (!typeof(T2).IsValueType)
				{
				}
				action(__Rewind.Opaque<T1>("__sharedpassed()"), __Rewind.Opaque<T2>("__sharedpassed()"));
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass32_0
		{
			public AndroidClient __4__this;

			public Action<bool> callback;

			public int pageSize;

			internal void LoadAllFriends__b__0(LoadFriendsStatus result)
			{
				//IL_008e: Expected I4, but got Obj
				__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%1857 Add)");
				long num = 0L;
				LoadFriendsStatus loadFriendsStatus = LoadFriendsStatus.Unknown;
				AndroidClient androidClient = __4__this;
				androidClient.mLastLoadFriendsStatus = result;
				Action<bool> action;
				Action<bool> action2;
				object obj;
				if (3u > (uint)(result + 5))
				{
					action = callback;
					num &= -256L;
				}
				else
				{
					if (result == LoadFriendsStatus.LoadMore)
					{
						androidClient.LoadAllFriends(pageSize, forceReload: false, loadMore: true, callback);
						return;
					}
					if (result != LoadFriendsStatus.Completed)
					{
						loadFriendsStatus = result;
						GooglePlayGames.OurUtils.Logger.d("There was an error when loading friends." + loadFriendsStatus);
						action2 = callback;
						obj = __Rewind.Opaque<object>("__frame()");
						goto IL_0086;
					}
					action = callback;
					num = (num & -256L) | 1L;
				}
				action2 = action;
				obj = loadFriendsStatus;
				goto IL_0086;
				IL_0086:
				InvokeCallbackOnGameThread(action2, (byte)(int)obj != 0);
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass35_0
		{
			public AndroidClient __4__this;

			public Action<LoadFriendsStatus> callback;

			internal void LoadFriendsPaginated__b__0(AndroidJavaObject annotatedData)
			{
				//IL_00ff: Expected I4, but got I8
				__Rewind.Note("3 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on; Frame value used as data (%4663 Add)");
				long num = 0L;
				annotatedData.Call<AndroidJavaObject>("get", Array.Empty<object>());
				Exception ex = null;
				Exception ex2 = ex;
				Exception ex4;
				try
				{
					__Rewind.Opaque<AndroidJavaObject>("__receiver(local25)").Call<AndroidJavaObject>("getMetadata", Array.Empty<object>());
					int num2;
					if (num != 0L)
					{
						object[] args = new object[1] { "next_page_token" };
						__Rewind.Opaque<AndroidJavaObject>("__receiver(local27)").Call<AndroidJavaObject>("getString", args);
						num2 = ((num == 0L) ? 1 : 0);
					}
					else
					{
						num2 = 1;
					}
					AndroidClient androidClient = __4__this;
					androidClient.mFriends = AndroidJavaConverter.playersBufferToArray((AndroidJavaObject)(object)ex2);
					int num3 = ((num2 != 0) ? 1 : 2);
					__4__this.mLastLoadFriendsStatus = (LoadFriendsStatus)num3;
					Action<LoadFriendsStatus> action = callback;
					num = (num & -4294967296L) | (long)((ulong)(uint)num3 & 0xFFFFFFFFuL);
					InvokeCallbackOnGameThread(action, (LoadFriendsStatus)__Rewind.Opaque<long>("__frame()"));
				}
				catch (Exception ex3)
				{
					ex = ex3;
					ex4 = ex3;
					goto IL_0110;
				}
				ex4 = null;
				goto IL_0110;
				IL_0110:
				((IDisposable)ex2)?.Dispose();
				if (ex4 == null)
				{
					return;
				}
				throw ex4;
			}

			internal void LoadFriendsPaginated__b__1(AndroidJavaObject exception)
			{
				__c__DisplayClass35_1 obj = new __c__DisplayClass35_1();
				obj.CS_8__locals1 = this;
				obj.exception = exception;
				AndroidJavaObject friendsSharingConsentException = obj.exception;
				Action<bool> cb = obj.LoadFriendsPaginated__b__2;
				AndroidHelperFragment.IsResolutionRequired(friendsSharingConsentException, cb);
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass35_1
		{
			public AndroidJavaObject exception;

			public __c__DisplayClass35_0 CS_8__locals1;

			internal void LoadFriendsPaginated__b__2(bool resolutionRequired)
			{
				//IL_015e: Expected I4, but got I8
				__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%4756 Add)");
				long num = 0L;
				__c__DisplayClass35_0 obj = CS_8__locals1;
				Action<LoadFriendsStatus> action;
				int num2;
				Action<LoadFriendsStatus> callback;
				if (resolutionRequired)
				{
					AndroidClient androidClient = obj.__4__this;
					exception.Call<AndroidJavaObject>("getResolution", Array.Empty<object>());
					androidClient.mFriendsResolutionException = __Rewind.Reference<AndroidJavaObject>(num);
					AndroidClient androidClient2 = CS_8__locals1.__4__this;
					androidClient2.mLastLoadFriendsStatus = LoadFriendsStatus.ResolutionRequired;
					androidClient2.mFriends = new IUserProfile[0];
					action = CS_8__locals1.callback;
					num2 = -3;
				}
				else
				{
					obj.__4__this.mFriendsResolutionException = null;
					exception.Call<int>("getStatusCode", Array.Empty<object>());
					int num3 = (int)num;
					__c__DisplayClass35_0 obj2 = CS_8__locals1;
					int num4 = num3;
					if (num3 == 26504)
					{
						obj2.__4__this.mLastLoadFriendsStatus = LoadFriendsStatus.NetworkError;
						callback = obj2.callback;
						num = (num & -4294967296L) | 0xFFFFFFFAL;
						goto IL_014d;
					}
					obj2.__4__this.mLastLoadFriendsStatus = LoadFriendsStatus.InternalError;
					Debug.Log("LoadFriends failed with status code: " + num4);
					action = CS_8__locals1.callback;
					num2 = -4;
				}
				num = (num & -4294967296L) | (long)((ulong)(uint)num2 & 0xFFFFFFFFuL);
				callback = action;
				goto IL_014d;
				IL_014d:
				InvokeCallbackOnGameThread(callback, (LoadFriendsStatus)__Rewind.Opaque<long>("__frame()"));
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass37_0
		{
			public Action<UIStatus> callback;

			public AndroidClient __4__this;

			internal void AskForLoadFriendsResolution__b__0(AndroidJavaObject annotatedData)
			{
				//IL_0022: Expected I4, but got I8
				__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%488 Add)");
				Action<UIStatus> action = callback;
				InvokeCallbackOnGameThread(action, (UIStatus)__Rewind.Opaque<long>("__frame()"));
			}

			internal void AskForLoadFriendsResolution__b__1(AndroidJavaObject exception)
			{
				__c__DisplayClass37_1 obj = new __c__DisplayClass37_1();
				obj.CS_8__locals1 = this;
				obj.exception = exception;
				AndroidJavaObject friendsSharingConsentException = obj.exception;
				Action<bool> cb = obj.AskForLoadFriendsResolution__b__2;
				AndroidHelperFragment.IsResolutionRequired(friendsSharingConsentException, cb);
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass37_1
		{
			public AndroidJavaObject exception;

			public __c__DisplayClass37_0 CS_8__locals1;

			internal void AskForLoadFriendsResolution__b__2(bool resolutionRequired)
			{
				//IL_010c: Expected I4, but got I8
				__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%4539 Add)");
				long num = 0L;
				if (resolutionRequired)
				{
					AndroidClient androidClient = CS_8__locals1.__4__this;
					exception.Call<AndroidJavaObject>("getResolution", Array.Empty<object>());
					androidClient.mFriendsResolutionException = __Rewind.Reference<AndroidJavaObject>(num);
					__c__DisplayClass37_0 obj = CS_8__locals1;
					AndroidJavaObject mFriendsResolutionException = obj.__4__this.mFriendsResolutionException;
					AndroidHelperFragment.AskForLoadFriendsResolution(mFriendsResolutionException, AsOnGameThreadCallback(obj.callback));
					return;
				}
				exception.Call<int>("getStatusCode", Array.Empty<object>());
				int num2 = (int)num;
				int num3 = num2;
				Action<UIStatus> callback;
				int num4;
				if (num2 == 26504)
				{
					callback = CS_8__locals1.callback;
					num4 = -20;
				}
				else
				{
					Debug.Log("LoadFriends failed with status code: " + num3);
					callback = CS_8__locals1.callback;
					num4 = -2;
				}
				num = (num & -4294967296L) | (long)((ulong)(uint)num4 & 0xFFFFFFFFuL);
				InvokeCallbackOnGameThread(callback, (UIStatus)__Rewind.Opaque<long>("__frame()"));
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass39_0
		{
			public Action<FriendsListVisibilityStatus> callback;

			internal void GetFriendsListVisibility__b__0(AndroidJavaObject annotatedData)
			{
				//IL_0091: Expected I4, but got I8
				__Rewind.Note("3 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on; Frame value used as data (%3801 Add)");
				long num = 0L;
				annotatedData.Call<AndroidJavaObject>("get", Array.Empty<object>());
				__Rewind.Opaque<AndroidJavaObject>("__receiver(local0)").Call<AndroidJavaObject>("getCurrentPlayerInfo", Array.Empty<object>());
				__Rewind.Opaque<AndroidJavaObject>("__receiver(local0)").Call<int>("getFriendsListVisibilityStatus", Array.Empty<object>());
				Action<FriendsListVisibilityStatus> action = callback;
				num = (num & -4294967296L) | (long)((ulong)(uint)AndroidJavaConverter.ToFriendsListVisibilityStatus((int)num) & 0xFFFFFFFFuL);
				InvokeCallbackOnGameThread(action, (FriendsListVisibilityStatus)__Rewind.Opaque<long>("__frame()"));
			}

			internal void GetFriendsListVisibility__b__1(AndroidJavaObject exception)
			{
				//IL_0022: Expected I4, but got I8
				__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%488 Add)");
				Action<FriendsListVisibilityStatus> action = callback;
				InvokeCallbackOnGameThread(action, (FriendsListVisibilityStatus)__Rewind.Opaque<long>("__frame()"));
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass47_0
		{
			public Action<CommonStatusCodes, PlayerStats> callback;

			public AndroidClient __4__this;

			internal unsafe void GetPlayerStats__b__0(AndroidJavaObject annotatedData)
			{
				//IL_01e7: Expected I4, but got I8
				__Rewind.Note("11 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on; Frame value used as data (%12063 Add)");
				long num = 0L;
				annotatedData.Call<AndroidJavaObject>("get", Array.Empty<object>());
				Exception ex = null;
				Exception ex2 = ex;
				Exception ex4;
				try
				{
					__Rewind.Opaque<AndroidJavaObject>("__receiver(local31)").Call<int>("getNumberOfPurchases", Array.Empty<object>());
					int numberOfPurchases = (int)((ulong)num >> 32);
					__Rewind.Opaque<AndroidJavaObject>("__receiver(local30)").Call<float>("getAverageSessionLength", Array.Empty<object>());
					int num2 = (int)((ulong)num >> 32);
					__Rewind.Opaque<AndroidJavaObject>("__receiver(local30)").Call<int>("getDaysSinceLastPlayed", Array.Empty<object>());
					int daysSinceLastPlayed = (int)((ulong)num >> 32);
					__Rewind.Opaque<AndroidJavaObject>("__receiver(local30)").Call<int>("getNumberOfSessions", Array.Empty<object>());
					int numberOfSessions = (int)((ulong)num >> 32);
					__Rewind.Opaque<AndroidJavaObject>("__receiver(local30)").Call<float>("getSessionPercentile", Array.Empty<object>());
					int num3 = (int)((ulong)num >> 32);
					__Rewind.Opaque<AndroidJavaObject>("__receiver(local30)").Call<float>("getSpendPercentile", Array.Empty<object>());
					int num4 = (int)((ulong)num >> 32);
					__Rewind.Opaque<AndroidJavaObject>("__receiver(local30)").Call<float>("getSpendProbability", Array.Empty<object>());
					int num5 = (int)((ulong)num >> 32);
					__Rewind.Opaque<AndroidJavaObject>("__receiver(local30)").Call<float>("getChurnProbability", Array.Empty<object>());
					int num6 = (int)((ulong)num >> 32);
					__Rewind.Opaque<AndroidJavaObject>("__receiver(local30)").Call<float>("getHighSpenderProbability", Array.Empty<object>());
					int num7 = (int)((ulong)num >> 32);
					__Rewind.Opaque<AndroidJavaObject>("__receiver(local30)").Call<float>("getTotalSpendNext28Days", Array.Empty<object>());
					int num8 = (int)((ulong)num >> 32);
					PlayerStats t = new PlayerStats(numberOfPurchases, *(float*)(&num2), daysSinceLastPlayed, numberOfSessions, *(float*)(&num3), *(float*)(&num4), *(float*)(&num5), *(float*)(&num6), *(float*)(&num7), *(float*)(&num8));
					Action<CommonStatusCodes, PlayerStats> action = callback;
					num &= 0xFFFFFFFFL;
					InvokeCallbackOnGameThread(action, (CommonStatusCodes)__Rewind.Opaque<long>("__frame()"), t);
				}
				catch (Exception ex3)
				{
					ex = ex3;
					ex4 = ex3;
					goto IL_01f5;
				}
				ex4 = null;
				goto IL_01f5;
				IL_01f5:
				((IDisposable)ex2)?.Dispose();
				if (ex4 == null)
				{
					return;
				}
				throw ex4;
			}

			internal void GetPlayerStats__b__1(AndroidJavaObject e)
			{
				//IL_0065: Expected I4, but got I8
				__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%2974 Add)");
				long bits = 0L;
				e.Call<string>("toString", Array.Empty<object>());
				Debug.Log("GetPlayerStats failed: " + __Rewind.Reference<string>(bits));
				__4__this.IsAuthenticated();
				Action<CommonStatusCodes, PlayerStats> action = callback;
				PlayerStats t = new PlayerStats();
				InvokeCallbackOnGameThread(action, (CommonStatusCodes)__Rewind.Opaque<long>("__frame()"), t);
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass48_0
		{
			public string[] userIds;

			public Action<IUserProfile[]> callback;

			public IUserProfile[] users;

			public int count;

			public object countLock;

			public int resultCount;

			public Action<AndroidJavaObject> __9__0;

			internal void LoadUsers__b__0(AndroidJavaObject annotatedData)
			{
				__Rewind.Note("1 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on");
				Exception ex = null;
				annotatedData.Call<AndroidJavaObject>("get", Array.Empty<object>());
				Exception ex2 = null;
				Exception ex3 = ex;
				try
				{
					__Rewind.Opaque<AndroidJavaObject>("__receiver(local93)").Call<string>("getPlayerId", Array.Empty<object>());
					if (count >= 1)
					{
						long num = 0L;
						while (true)
						{
							if (!((string)(object)ex == userIds[num]))
							{
								long num2 = num + 1L;
								if (num2 >= count)
								{
									break;
								}
								num = num2;
								continue;
							}
							IUserProfile[] array = users;
							array[num] = AndroidJavaConverter.ToPlayer((AndroidJavaObject)(object)ex3);
							break;
						}
					}
					object obj = countLock;
					bool lockTaken = false;
					ex = null;
					object obj2 = obj;
					Exception ex5;
					try
					{
						Monitor.Enter(obj, ref lockTaken);
						int num3 = count;
						if (++resultCount == num3)
						{
							InvokeCallbackOnGameThread(callback, users);
						}
					}
					catch (Exception ex4)
					{
						ex = ex4;
						ex5 = ex4;
						goto IL_010d;
					}
					ex5 = null;
					goto IL_010d;
					IL_010d:
					if (lockTaken)
					{
						Monitor.Exit(obj2);
					}
					if (ex5 != null)
					{
						throw ex5;
					}
				}
				catch (Exception ex6)
				{
					ex2 = ex6;
				}
				((IDisposable)ex3)?.Dispose();
				if (ex2 == null)
				{
					return;
				}
				throw ex2;
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass48_1
		{
			public int i;

			public __c__DisplayClass48_0 CS_8__locals1;

			internal void LoadUsers__b__1(AndroidJavaObject exception)
			{
				Exception ex = null;
				string text = i.ToString();
				exception.Call<string>("toString", Array.Empty<object>());
				Debug.Log("LoadUsers failed for index " + text + " with: " + (string)(object)ex);
				object obj = CS_8__locals1.countLock;
				bool lockTaken = false;
				ex = null;
				object obj2 = obj;
				Exception ex3;
				try
				{
					Monitor.Enter(obj, ref lockTaken);
					__c__DisplayClass48_0 obj3 = CS_8__locals1;
					int num = obj3.count;
					if (++obj3.resultCount == num)
					{
						InvokeCallbackOnGameThread(obj3.callback, obj3.users);
					}
				}
				catch (Exception ex2)
				{
					ex = ex2;
					ex3 = ex2;
					goto IL_00b0;
				}
				ex3 = null;
				goto IL_00b0;
				IL_00b0:
				if (lockTaken)
				{
					Monitor.Exit(obj2);
				}
				if (ex3 == null)
				{
					return;
				}
				throw ex3;
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass49_0
		{
			public Action<Achievement[]> callback;

			internal void LoadAchievements__b__0(AndroidJavaObject annotatedData)
			{
				//IL_02c3: Expected I8, but got Obj
				//IL_00e0: Expected I4, but got I8
				__Rewind.Note("14 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on");
				long num = 0L;
				long bits = 0L;
				long bits2 = 0L;
				long bits3 = 0L;
				long points = 0L;
				long milliseconds = 0L;
				long bits4 = 0L;
				long bits5 = 0L;
				int num2 = 0;
				int currentSteps = 0;
				int totalSteps = 0;
				int num3 = 0;
				annotatedData.Call<AndroidJavaObject>("get", Array.Empty<object>());
				Exception ex = null;
				Exception ex2 = ex;
				try
				{
					__Rewind.Opaque<AndroidJavaObject>("__receiver(local71)").Call<int>("getCount", Array.Empty<object>());
					int num4 = (int)num;
					ulong num5 = (uint)num4;
					Achievement[] array = new Achievement[num4];
					if (num4 < 1)
					{
						goto IL_0346;
					}
					long num6 = 0L;
					while (true)
					{
						Achievement achievement = new Achievement();
						object[] array2 = new object[1];
						int num7 = (int)num6;
						array2[0] = num7;
						__Rewind.Opaque<AndroidJavaObject>("__receiver(local70)").Call<AndroidJavaObject>("get", array2);
						num = 0L;
						long num8 = num;
						Exception ex4;
						int num9;
						try
						{
							__Rewind.Opaque<AndroidJavaObject>("__receiver(local74)").Call<string>("getAchievementId", Array.Empty<object>());
							achievement.Id = __Rewind.Reference<string>(bits);
							__Rewind.Opaque<AndroidJavaObject>("__receiver(local69)").Call<string>("getDescription", Array.Empty<object>());
							achievement.Description = __Rewind.Reference<string>(bits2);
							__Rewind.Opaque<AndroidJavaObject>("__receiver(local69)").Call<string>("getName", Array.Empty<object>());
							achievement.Name = __Rewind.Reference<string>(bits3);
							__Rewind.Opaque<AndroidJavaObject>("__receiver(local69)").Call<ulong>("getXpValue", Array.Empty<object>());
							achievement.Points = (ulong)points;
							__Rewind.Opaque<AndroidJavaObject>("__receiver(local69)").Call<long>("getLastUpdatedTimestamp", Array.Empty<object>());
							achievement.LastModifiedTime = AndroidJavaConverter.ToDateTime(milliseconds);
							__Rewind.Opaque<AndroidJavaObject>("__receiver(local69)").Call<string>("getRevealedImageUrl", Array.Empty<object>());
							achievement.RevealedImageUrl = __Rewind.Reference<string>(bits4);
							__Rewind.Opaque<AndroidJavaObject>("__receiver(local69)").Call<string>("getUnlockedImageUrl", Array.Empty<object>());
							achievement.UnlockedImageUrl = __Rewind.Reference<string>(bits5);
							__Rewind.Opaque<AndroidJavaObject>("__receiver(local69)").Call<int>("getType", Array.Empty<object>());
							achievement.IsIncremental = num2 == 1;
							if (num2 == 1)
							{
								__Rewind.Opaque<AndroidJavaObject>("__receiver(local69)").Call<int>("getCurrentSteps", Array.Empty<object>());
								achievement.CurrentSteps = currentSteps;
								__Rewind.Opaque<AndroidJavaObject>("__receiver(local69)").Call<int>("getTotalSteps", Array.Empty<object>());
								achievement.TotalSteps = totalSteps;
							}
							__Rewind.Opaque<AndroidJavaObject>("__receiver(local69)").Call<int>("getState", Array.Empty<object>());
						}
						catch (Exception ex3)
						{
							num = 0L;
							ex4 = ex3;
							num9 = 0;
							goto IL_02e8;
						}
						achievement.IsUnlocked = num3 == 0;
						achievement.IsRevealed = num3 == 1;
						ex4 = null;
						num9 = 5;
						goto IL_02e8;
						IL_02e8:
						if (num8 != 0L)
						{
							__Rewind.Reference<IDisposable>(num8).Dispose();
						}
						if (ex4 == null)
						{
							if (num9 == 5 || num9 == 0)
							{
								array[num6] = achievement;
								long num10 = num6 + 1L;
								if (num10 != (long)num5)
								{
									num6 = num10;
									continue;
								}
								goto IL_0346;
							}
							break;
						}
						throw ex4;
					}
					goto end_IL_0087;
					IL_0346:
					__Rewind.Opaque<AndroidJavaObject>("__receiver(local70)").Call("release");
					InvokeCallbackOnGameThread(callback, array);
					end_IL_0087:;
				}
				catch (Exception ex5)
				{
					ex = ex5;
				}
				((IDisposable)ex2)?.Dispose();
				if (ex == null)
				{
					return;
				}
				throw ex;
			}

			internal void LoadAchievements__b__1(AndroidJavaObject exception)
			{
				long bits = 0L;
				exception.Call<string>("toString", Array.Empty<object>());
				Debug.Log("LoadAchievements failed: " + __Rewind.Reference<string>(bits));
				Action<Achievement[]> action = callback;
				InvokeCallbackOnGameThread(action, new Achievement[0]);
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass57_0
		{
			public AndroidClient __4__this;

			public Action<AndroidJavaObject> callback;

			internal void AddOnFailureListenerWithSignOut__b__0(AndroidJavaObject exception)
			{
				long num = 0L;
				exception.Call<int>("getStatusCode", Array.Empty<object>());
				int num2 = (int)((ulong)num >> 32);
				if (num2 == 26502 || num2 == 4)
				{
					__4__this.SignOut(null);
				}
				Action<AndroidJavaObject> action = callback;
				action(exception);
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass58_0
		{
			public AndroidClient __4__this;

			public Action<UIStatus> callback;

			internal void GetUiSignOutCallbackOnGameThread__b__0(UIStatus status)
			{
				__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%1581 Add)");
				long num = 0L;
				__c__DisplayClass58_1 obj = new __c__DisplayClass58_1();
				obj.CS_8__locals1 = this;
				obj.status = status;
				if (status == UIStatus.NotAuthorized)
				{
					AndroidClient androidClient = __4__this;
					Action uiCallback = obj.GetUiSignOutCallbackOnGameThread__b__1;
					androidClient.SignOut(uiCallback);
					return;
				}
				Action<UIStatus> action = callback;
				if (action != null)
				{
					num = (num & 0xFFFFFFFFL) | (long)(((ulong)(uint)status & 0xFFFFFFFFuL) << 32);
					action((UIStatus)__Rewind.Opaque<int>("__frame()"));
				}
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass58_1
		{
			public UIStatus status;

			public __c__DisplayClass58_0 CS_8__locals1;

			internal void GetUiSignOutCallbackOnGameThread__b__1()
			{
				__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%367 Add)");
				long num = 0L;
				Action<UIStatus> action = CS_8__locals1.callback;
				if (action != null)
				{
					num = (num & 0xFFFFFFFFL) | (long)(((ulong)(uint)status & 0xFFFFFFFFuL) << 32);
					action((UIStatus)__Rewind.Opaque<int>("__frame()"));
				}
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass59_0
		{
			public Action<LeaderboardScoreData> callback;

			public AndroidClient __4__this;

			public string leaderboardId;

			public LeaderboardCollection collection;

			public LeaderboardTimeSpan timeSpan;

			internal void LoadScores__b__0(AndroidJavaObject annotatedData)
			{
				__Rewind.Note("1 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on");
				Exception ex = null;
				byte b = 0;
				annotatedData.Call<AndroidJavaObject>("get", Array.Empty<object>());
				Action<LeaderboardScoreData> action = callback;
				AndroidClient androidClient = __4__this;
				string text = leaderboardId;
				LeaderboardCollection leaderboardCollection = collection;
				LeaderboardTimeSpan timespan = timeSpan;
				Exception ex2 = ex;
				ex = null;
				Exception ex4;
				try
				{
					annotatedData.Call<bool>("isStale", Array.Empty<object>());
					InvokeCallbackOnGameThread(action, androidClient.CreateLeaderboardScoreData(text, leaderboardCollection, timespan, (b == 0) ? ResponseStatus.Success : ResponseStatus.SuccessWithStale, (AndroidJavaObject)(object)ex2));
					__Rewind.Opaque<AndroidJavaObject>("__receiver(local23)").Call("release");
				}
				catch (Exception ex3)
				{
					ex = ex3;
					ex4 = ex3;
					goto IL_00a9;
				}
				ex4 = null;
				goto IL_00a9;
				IL_00a9:
				((IDisposable)ex2)?.Dispose();
				if (ex4 == null)
				{
					return;
				}
				throw ex4;
			}

			internal void LoadScores__b__1(AndroidJavaObject exception)
			{
				long bits = 0L;
				__c__DisplayClass59_1 obj = new __c__DisplayClass59_1();
				obj.CS_8__locals1 = this;
				obj.exception = exception;
				AndroidJavaObject friendsSharingConsentException = obj.exception;
				Action<bool> cb = obj.LoadScores__b__2;
				AndroidHelperFragment.IsResolutionRequired(friendsSharingConsentException, cb);
				obj.exception.Call<string>("toString", Array.Empty<object>());
				Debug.Log("LoadScores failed: " + __Rewind.Reference<string>(bits));
				Action<LeaderboardScoreData> action = callback;
				string text = leaderboardId;
				LeaderboardScoreData data = new LeaderboardScoreData(text, ResponseStatus.InternalError);
				InvokeCallbackOnGameThread(action, data);
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass59_1
		{
			public AndroidJavaObject exception;

			public __c__DisplayClass59_0 CS_8__locals1;

			internal void LoadScores__b__2(bool resolutionRequired)
			{
				long bits = 0L;
				__c__DisplayClass59_0 obj = CS_8__locals1;
				if (resolutionRequired)
				{
					AndroidClient androidClient = obj.__4__this;
					exception.Call<AndroidJavaObject>("getResolution", Array.Empty<object>());
					androidClient.mFriendsResolutionException = __Rewind.Reference<AndroidJavaObject>(bits);
					__c__DisplayClass59_0 obj2 = CS_8__locals1;
					Action<LeaderboardScoreData> callback = obj2.callback;
					string leaderboardId = obj2.leaderboardId;
					LeaderboardScoreData data = new LeaderboardScoreData(leaderboardId, ResponseStatus.ResolutionRequired);
					InvokeCallbackOnGameThread(callback, data);
				}
				else
				{
					obj.__4__this.mFriendsResolutionException = null;
				}
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass60_0
		{
			public Action<LeaderboardScoreData> callback;

			public AndroidClient __4__this;

			public ScorePageToken token;

			internal void LoadMoreScores__b__0(AndroidJavaObject annotatedData)
			{
				__Rewind.Note("1 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on");
				byte b = 0;
				annotatedData.Call<AndroidJavaObject>("get", Array.Empty<object>());
				ScorePageToken scorePageToken = token;
				Exception ex = null;
				Exception ex2 = ex;
				Exception ex4;
				try
				{
					Action<LeaderboardScoreData> action = callback;
					AndroidClient androidClient = __4__this;
					LeaderboardCollection collection = scorePageToken.Collection;
					LeaderboardTimeSpan timeSpan = scorePageToken.TimeSpan;
					string leaderboardId = scorePageToken.LeaderboardId;
					annotatedData.Call<bool>("isStale", Array.Empty<object>());
					InvokeCallbackOnGameThread(action, androidClient.CreateLeaderboardScoreData(leaderboardId, collection, timeSpan, (b == 0) ? ResponseStatus.Success : ResponseStatus.SuccessWithStale, (AndroidJavaObject)(object)ex2));
					__Rewind.Opaque<AndroidJavaObject>("__receiver(local23)").Call("release");
				}
				catch (Exception ex3)
				{
					ex = ex3;
					ex4 = ex3;
					goto IL_00b0;
				}
				ex4 = null;
				goto IL_00b0;
				IL_00b0:
				((IDisposable)ex2)?.Dispose();
				if (ex4 == null)
				{
					return;
				}
				throw ex4;
			}

			internal void LoadMoreScores__b__1(AndroidJavaObject exception)
			{
				long bits = 0L;
				__c__DisplayClass60_1 obj = new __c__DisplayClass60_1();
				obj.CS_8__locals1 = this;
				obj.exception = exception;
				AndroidJavaObject friendsSharingConsentException = obj.exception;
				Action<bool> cb = obj.LoadMoreScores__b__2;
				AndroidHelperFragment.IsResolutionRequired(friendsSharingConsentException, cb);
				obj.exception.Call<string>("toString", Array.Empty<object>());
				Debug.Log("LoadMoreScores failed: " + __Rewind.Reference<string>(bits));
				Action<LeaderboardScoreData> action = callback;
				string leaderboardId = token.LeaderboardId;
				LeaderboardScoreData data = new LeaderboardScoreData(leaderboardId, ResponseStatus.InternalError);
				InvokeCallbackOnGameThread(action, data);
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass60_1
		{
			public AndroidJavaObject exception;

			public __c__DisplayClass60_0 CS_8__locals1;

			internal void LoadMoreScores__b__2(bool resolutionRequired)
			{
				long bits = 0L;
				__c__DisplayClass60_0 obj = CS_8__locals1;
				if (resolutionRequired)
				{
					AndroidClient androidClient = obj.__4__this;
					exception.Call<AndroidJavaObject>("getResolution", Array.Empty<object>());
					androidClient.mFriendsResolutionException = __Rewind.Reference<AndroidJavaObject>(bits);
					__c__DisplayClass60_0 obj2 = CS_8__locals1;
					Action<LeaderboardScoreData> callback = obj2.callback;
					string leaderboardId = obj2.token.LeaderboardId;
					LeaderboardScoreData data = new LeaderboardScoreData(leaderboardId, ResponseStatus.ResolutionRequired);
					InvokeCallbackOnGameThread(callback, data);
				}
				else
				{
					obj.__4__this.mFriendsResolutionException = null;
				}
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass64_0
		{
			public AndroidClient __4__this;

			public Action<SignInStatus> callback;

			internal void RequestPermissions__b__0(SignInStatus code)
			{
				__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%503 Add)");
				long num = 0L;
				__4__this.UpdateClients();
				Action<SignInStatus> action = callback;
				num = (num & 0xFFFFFFFFL) | (long)(((ulong)(uint)code & 0xFFFFFFFFuL) << 32);
				action((SignInStatus)__Rewind.Opaque<int>("__frame()"));
			}
		}

		private readonly object GameServicesLock = new object();

		private readonly object AuthStateLock = new object();

		private readonly PlayGamesClientConfiguration mConfiguration;

		private ISavedGameClient mSavedGameClient;

		private IEventsClient mEventsClient;

		private IVideoClient mVideoClient;

		private AndroidTokenClient mTokenClient;

		private Player mUser;

		private AuthState mAuthState;

		private IUserProfile[] mFriends = new IUserProfile[0];

		private LoadFriendsStatus mLastLoadFriendsStatus;

		private AndroidJavaClass mGamesClass = new AndroidJavaClass("com.google.android.gms.games.Games");

		private static string TasksClassName = "com.google.android.gms.tasks.Tasks";

		private AndroidJavaObject mFriendsResolutionException;

		private readonly int mLeaderboardMaxResults = 25;

		private readonly int mFriendsMaxResults = 200;

		internal AndroidClient(PlayGamesClientConfiguration configuration)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: return buffer location not recovered");
			PlayGamesClientConfiguration playGamesClientConfiguration = default;
			PlayGamesHelperObject.CreateObject();
			Misc.CheckNotNull(configuration);
			mConfiguration = playGamesClientConfiguration;
		}

		public void Authenticate(bool silent, Action<SignInStatus> callback)
		{
			//IL_0065: Expected I4, but got I8
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%2535 Add)");
			__c__DisplayClass18_0 obj = new __c__DisplayClass18_0();
			obj.__4__this = this;
			obj.callback = callback;
			int num2;
			lock (AuthStateLock)
			{
				int num;
				if (mAuthState == AuthState.Authenticated)
				{
					Debug.Log("Already authenticated.");
					Action<SignInStatus> callback2 = obj.callback;
					InvokeCallbackOnGameThread(callback2, (SignInStatus)__Rewind.Opaque<long>("__frame()"));
					num = 3;
				}
				else
				{
					num = 4;
				}
				num2 = num;
			}
			if ((num2 | 4) == 4)
			{
				InitializeTokenClient();
				Debug.Log("Starting Auth with token client.");
				AndroidTokenClient androidTokenClient = mTokenClient;
				Action<int> callback3 = obj.Authenticate__b__0;
				androidTokenClient.FetchTokens(silent, callback3);
			}
		}

		private static Action<T> AsOnGameThreadCallback<T>(Action<T> callback)
		{
			__c__DisplayClass19_0<T> obj = new __c__DisplayClass19_0<T>();
			obj.callback = callback;
			if (obj.callback != null)
			{
				return obj.AsOnGameThreadCallback__b__1;
			}
			return __c__19<T>.__9__19_0 ?? (__c__19<T>.__9__19_0 = __c__19<T>.__9_ef16a332b11a.AsOnGameThreadCallback__b__19_0);
		}

		private static void InvokeCallbackOnGameThread(Action callback)
		{
			__c__DisplayClass20_0 obj = new __c__DisplayClass20_0();
			obj.callback = callback;
			if (obj.callback != null)
			{
				Action action = obj.InvokeCallbackOnGameThread__b__0;
				PlayGamesHelperObject.RunOnGameThread(action);
			}
		}

		private static void InvokeCallbackOnGameThread<T>(Action<T> callback, T data)
		{
			__c__DisplayClass21_0<T> obj = new __c__DisplayClass21_0<T>();
			obj.callback = callback;
			obj.data = data;
			if (obj.callback != null)
			{
				Action action = obj.InvokeCallbackOnGameThread__b__0;
				PlayGamesHelperObject.RunOnGameThread(action);
			}
		}

		private static Action<T1, T2> AsOnGameThreadCallback<T1, T2>(Action<T1, T2> toInvokeOnGameThread)
		{
			__c__DisplayClass22_0<T1, T2> obj = new __c__DisplayClass22_0<T1, T2>();
			obj.toInvokeOnGameThread = toInvokeOnGameThread;
			return obj.AsOnGameThreadCallback__b__0;
		}

		private static void InvokeCallbackOnGameThread<T1, T2>(Action<T1, T2> callback, T1 t1, T2 t2)
		{
			__c__DisplayClass23_0<T1, T2> obj = new __c__DisplayClass23_0<T1, T2>();
			obj.callback = callback;
			obj.t1 = t1;
			obj.t2 = t2;
			if (obj.callback != null)
			{
				Action action = obj.InvokeCallbackOnGameThread__b__0;
				PlayGamesHelperObject.RunOnGameThread(action);
			}
		}

		private void InitializeGameServices()
		{
			if (mTokenClient == null)
			{
				InitializeTokenClient();
			}
		}

		private void InitializeTokenClient()
		{
			if (mTokenClient == null)
			{
				AndroidTokenClient androidTokenClient = new AndroidTokenClient();
				mTokenClient = androidTokenClient;
				if (!GameInfo.WebClientIdInitialized() && (mConfiguration.IsRequestingIdToken || mConfiguration.IsRequestingAuthCode))
				{
					GooglePlayGames.OurUtils.Logger.e("Server Auth Code and ID Token require web clientId to configured.");
				}
				string[] scopes = mConfiguration.Scopes;
				mTokenClient.SetWebClientId("");
				mTokenClient.SetRequestAuthCode(mConfiguration.IsRequestingAuthCode, mConfiguration.IsForcingRefresh);
				AndroidTokenClient androidTokenClient2 = mTokenClient;
				mTokenClient.SetRequestEmail(mConfiguration.IsRequestingEmail);
				AndroidTokenClient androidTokenClient3 = mTokenClient;
				androidTokenClient2.SetRequestIdToken(mConfiguration.IsRequestingIdToken);
				AndroidTokenClient androidTokenClient4 = mTokenClient;
				androidTokenClient3.SetHidePopups(mConfiguration.IsHidingPopups);
				androidTokenClient4.AddOauthScopes("https://www.googleapis.com/auth/games_lite");
				if (mConfiguration.EnableSavedGames)
				{
					AndroidTokenClient androidTokenClient5 = mTokenClient;
					androidTokenClient5.AddOauthScopes("https://www.googleapis.com/auth/drive.appdata");
				}
				mTokenClient.AddOauthScopes(scopes);
				mTokenClient.SetAccountName(mConfiguration.AccountName);
			}
		}

		public string GetUserEmail()
		{
			if (IsAuthenticated())
			{
				return mTokenClient.GetEmail();
			}
			Debug.Log("Cannot get API client - not authenticated");
			return null;
		}

		public string GetIdToken()
		{
			if (IsAuthenticated())
			{
				return mTokenClient.GetIdToken();
			}
			Debug.Log("Cannot get API client - not authenticated");
			return null;
		}

		public string GetServerAuthCode()
		{
			if (IsAuthenticated())
			{
				return mTokenClient.GetAuthCode();
			}
			Debug.Log("Cannot get API client - not authenticated");
			return null;
		}

		public void GetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback)
		{
			AndroidTokenClient androidTokenClient = mTokenClient;
			androidTokenClient.GetAnotherServerAuthCode(reAuthenticateIfNeeded, AsOnGameThreadCallback(callback));
		}

		public bool IsAuthenticated()
		{
			lock (AuthStateLock)
			{
				AuthState authState = mAuthState;
				return authState == AuthState.Authenticated;
			}
		}

		public void LoadFriends(Action<bool> callback)
		{
			LoadAllFriends(mFriendsMaxResults, forceReload: false, loadMore: false, callback);
		}

		private void LoadAllFriends(int pageSize, bool forceReload, bool loadMore, Action<bool> callback)
		{
			__c__DisplayClass32_0 obj = new __c__DisplayClass32_0();
			obj.__4__this = this;
			obj.callback = callback;
			obj.pageSize = pageSize;
			Action<LoadFriendsStatus> callback2 = obj.LoadAllFriends__b__0;
			LoadFriendsPaginated(pageSize, loadMore, forceReload, callback2);
		}

		public void LoadFriends(int pageSize, bool forceReload, Action<LoadFriendsStatus> callback)
		{
			LoadFriendsPaginated(pageSize, isLoadMore: false, forceReload, callback);
		}

		public void LoadMoreFriends(int pageSize, Action<LoadFriendsStatus> callback)
		{
			LoadFriendsPaginated(pageSize, isLoadMore: true, forceReload: false, callback);
		}

		private void LoadFriendsPaginated(int pageSize, bool isLoadMore, bool forceReload, Action<LoadFriendsStatus> callback)
		{
			__c__DisplayClass35_0 obj = new __c__DisplayClass35_0();
			obj.__4__this = this;
			obj.callback = callback;
			mFriendsResolutionException = null;
			AndroidJavaObject playersClient = getPlayersClient();
			AndroidJavaObject androidJavaObject = playersClient;
			Exception ex = null;
			try
			{
				if (isLoadMore)
				{
					object[] array = new object[1];
					int num = pageSize;
					array[0] = num;
					playersClient.Call<AndroidJavaObject>("loadMoreFriends", array);
				}
				else
				{
					object[] array2 = new object[2];
					int num = pageSize;
					array2[0] = num;
					bool flag = forceReload;
					array2[1] = flag;
					playersClient.Call<AndroidJavaObject>("loadFriends", array2);
				}
				Exception ex2 = null;
				Exception ex3 = ex2;
				Exception ex5;
				try
				{
					Action<AndroidJavaObject> callback2 = obj.LoadFriendsPaginated__b__0;
					AndroidTaskUtils.AddOnSuccessListener((AndroidJavaObject)(object)ex2, callback2);
					Action<AndroidJavaObject> callback3 = obj.LoadFriendsPaginated__b__1;
					AndroidTaskUtils.AddOnFailureListener((AndroidJavaObject)(object)ex3, callback3);
				}
				catch (Exception ex4)
				{
					ex2 = ex4;
					ex5 = ex4;
					goto IL_00e1;
				}
				ex5 = null;
				goto IL_00e1;
				IL_00e1:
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
			((IDisposable)androidJavaObject)?.Dispose();
			if (ex == null)
			{
				return;
			}
			throw ex;
		}

		public LoadFriendsStatus GetLastLoadFriendsStatus()
		{
			return mLastLoadFriendsStatus;
		}

		public void AskForLoadFriendsResolution(Action<UIStatus> callback)
		{
			__c__DisplayClass37_0 obj = new __c__DisplayClass37_0();
			obj.callback = callback;
			obj.__4__this = this;
			AndroidJavaObject androidJavaObject = mFriendsResolutionException;
			AndroidJavaObject androidJavaObject2;
			Exception ex;
			int num2;
			if (androidJavaObject == null)
			{
				GooglePlayGames.OurUtils.Logger.d("The developer asked for access to the friends list but there is no intent to trigger the UI. This may be because the user has granted access already or the game has not called loadFriends() before.");
				AndroidJavaObject playersClient = getPlayersClient();
				androidJavaObject2 = playersClient;
				ex = null;
				int num;
				byte b2;
				try
				{
					playersClient.Call<AndroidJavaObject>("loadFriends", new object[2] { 1, false });
					Exception ex2 = null;
					Exception ex3 = ex2;
					Exception ex5;
					byte b;
					try
					{
						Action<AndroidJavaObject> callback2 = obj.AskForLoadFriendsResolution__b__0;
						AndroidTaskUtils.AddOnSuccessListener((AndroidJavaObject)(object)ex2, callback2);
						Action<AndroidJavaObject> callback3 = obj.AskForLoadFriendsResolution__b__1;
						AndroidTaskUtils.AddOnFailureListener((AndroidJavaObject)(object)ex3, callback3);
					}
					catch (Exception ex4)
					{
						ex2 = ex4;
						ex5 = ex4;
						num = 0;
						b = 1;
						goto IL_00e5;
					}
					ex5 = null;
					num = 3;
					b = 0;
					goto IL_00e5;
					IL_00e5:
					b2 = b;
					((IDisposable)ex3)?.Dispose();
					if (ex5 != null)
					{
						throw ex5;
					}
				}
				catch (Exception ex6)
				{
					ex = ex6;
					goto IL_0121;
				}
				if ((b2 & 1) != 0)
				{
					goto IL_0121;
				}
				num2 = num;
				goto IL_0124;
			}
			AndroidJavaObject friendsSharingConsentException = androidJavaObject;
			goto IL_002c;
			IL_0124:
			((IDisposable)androidJavaObject2)?.Dispose();
			if (ex == null)
			{
				if (num2 != 0)
				{
					return;
				}
				friendsSharingConsentException = mFriendsResolutionException;
				goto IL_002c;
			}
			throw ex;
			IL_002c:
			AndroidHelperFragment.AskForLoadFriendsResolution(friendsSharingConsentException, AsOnGameThreadCallback(obj.callback));
			return;
			IL_0121:
			num2 = 0;
			goto IL_0124;
		}

		public void ShowCompareProfileWithAlternativeNameHintsUI(string playerId, string otherPlayerInGameName, string currentPlayerInGameName, Action<UIStatus> callback)
		{
			AndroidHelperFragment.ShowCompareProfileWithAlternativeNameHintsUI(playerId, otherPlayerInGameName, currentPlayerInGameName, GetUiSignOutCallbackOnGameThread(callback));
		}

		public void GetFriendsListVisibility(bool forceReload, Action<FriendsListVisibilityStatus> callback)
		{
			__c__DisplayClass39_0 obj = new __c__DisplayClass39_0();
			obj.callback = callback;
			AndroidJavaObject playersClient = getPlayersClient();
			AndroidJavaObject androidJavaObject = playersClient;
			Exception ex = null;
			try
			{
				object[] array = new object[1];
				bool flag = forceReload;
				array[0] = flag;
				playersClient.Call<AndroidJavaObject>("getCurrentPlayer", array);
				Exception ex2 = null;
				Exception ex3 = ex2;
				Exception ex5;
				try
				{
					Action<AndroidJavaObject> callback2 = obj.GetFriendsListVisibility__b__0;
					AndroidTaskUtils.AddOnSuccessListener((AndroidJavaObject)(object)ex2, callback2);
					Action<AndroidJavaObject> callback3 = obj.GetFriendsListVisibility__b__1;
					AndroidTaskUtils.AddOnFailureListener((AndroidJavaObject)(object)ex3, callback3);
				}
				catch (Exception ex4)
				{
					ex2 = ex4;
					ex5 = ex4;
					goto IL_008c;
				}
				ex5 = null;
				goto IL_008c;
				IL_008c:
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
			((IDisposable)androidJavaObject)?.Dispose();
			if (ex == null)
			{
				return;
			}
			throw ex;
		}

		public IUserProfile[] GetFriends()
		{
			return mFriends;
		}

		public void SignOut()
		{
			SignOut(null);
		}

		public void SignOut(Action uiCallback)
		{
			if (mTokenClient != null)
			{
				mTokenClient.Signout();
				mAuthState = AuthState.Unauthenticated;
				if (uiCallback != null)
				{
					InvokeCallbackOnGameThread(uiCallback);
				}
				Action action = __c.__9__42_0 ?? (__c.__9__42_0 = __c.__9_ef16a332b11a.SignOut__b__42_0);
				PlayGamesHelperObject.RunOnGameThread(action);
			}
			else
			{
				InvokeCallbackOnGameThread(uiCallback);
			}
		}

		public string GetUserId()
		{
			if (mUser != null)
			{
				return mUser.id;
			}
			return null;
		}

		public string GetUserDisplayName()
		{
			if (mUser != null)
			{
				return mUser.userName;
			}
			return null;
		}

		public string GetUserImageUrl()
		{
			if (mUser != null)
			{
				return mUser.AvatarURL;
			}
			return null;
		}

		public void SetGravityForPopups(Gravity gravity)
		{
			long num = 0L;
			if (!IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.d("Cannot call SetGravityForPopups when not authenticated");
			}
			AndroidJavaObject gamesClient = getGamesClient();
			using (gamesClient)
			{
				object[] array = new object[1];
				int num2 = (int)(gravity | Gravity.CENTER_HORIZONTAL);
				array[0] = num2;
				gamesClient.Call<AndroidJavaObject>("setGravityForPopups", array);
				if (num != 0L)
				{
					__Rewind.Reference<IDisposable>(num).Dispose();
				}
			}
		}

		public void GetPlayerStats(Action<CommonStatusCodes, PlayerStats> callback)
		{
			__c__DisplayClass47_0 obj = new __c__DisplayClass47_0();
			obj.callback = callback;
			obj.__4__this = this;
			AndroidJavaObject playerStatsClient = getPlayerStatsClient();
			AndroidJavaObject androidJavaObject = playerStatsClient;
			Exception ex = null;
			try
			{
				playerStatsClient.Call<AndroidJavaObject>("loadPlayerStats", new object[1] { false });
				Exception ex2 = null;
				Exception ex3 = ex2;
				Exception ex5;
				try
				{
					Action<AndroidJavaObject> callback2 = obj.GetPlayerStats__b__0;
					AndroidTaskUtils.AddOnSuccessListener((AndroidJavaObject)(object)ex2, callback2);
					Action<AndroidJavaObject> callback3 = obj.GetPlayerStats__b__1;
					AddOnFailureListenerWithSignOut((AndroidJavaObject)(object)ex3, callback3);
				}
				catch (Exception ex4)
				{
					ex2 = ex4;
					ex5 = ex4;
					goto IL_0090;
				}
				ex5 = null;
				goto IL_0090;
				IL_0090:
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
			((IDisposable)androidJavaObject)?.Dispose();
			if (ex == null)
			{
				return;
			}
			throw ex;
		}

		public void LoadUsers(string[] userIds, Action<IUserProfile[]> callback)
		{
			__c__DisplayClass48_0 obj = new __c__DisplayClass48_0();
			obj.userIds = userIds;
			obj.callback = callback;
			if (IsAuthenticated())
			{
				using (AndroidJavaObject androidJavaObject = getPlayersClient())
				{
					object countLock = new object();
					obj.countLock = countLock;
					int num = obj.userIds.Length;
					obj.resultCount = 0;
					obj.count = num;
					obj.users = new IUserProfile[num];
					__c__DisplayClass48_1 obj2 = new __c__DisplayClass48_1();
					obj2.CS_8__locals1 = obj;
					__c__DisplayClass48_0 obj3 = obj2.CS_8__locals1;
					obj2.i = 0;
					int num2 = 0;
					while (obj3.count > num2)
					{
						androidJavaObject.Call<AndroidJavaObject>("loadPlayer", new object[1] { obj2.CS_8__locals1.userIds[obj2.i] });
						__c__DisplayClass48_0 obj4 = obj2.CS_8__locals1;
						Exception ex = null;
						Exception ex2 = ex;
						Exception ex4;
						int num3;
						try
						{
							Action<AndroidJavaObject> action = obj4.__9__0;
							Action<AndroidJavaObject> callback2 = ((action != null) ? action : (obj4.__9__0 = obj4.LoadUsers__b__0));
							AndroidTaskUtils.AddOnSuccessListener((AndroidJavaObject)(object)ex, callback2);
							Action<AndroidJavaObject> callback3 = obj2.LoadUsers__b__1;
							AddOnFailureListenerWithSignOut((AndroidJavaObject)(object)ex2, callback3);
						}
						catch (Exception ex3)
						{
							ex = ex3;
							ex4 = ex3;
							num3 = 0;
							goto IL_0156;
						}
						ex4 = null;
						num3 = 6;
						goto IL_0156;
						IL_0156:
						((IDisposable)ex2)?.Dispose();
						if (ex4 != null)
						{
							throw ex4;
						}
						if (num3 != 6 && num3 != 0)
						{
							break;
						}
						obj3 = obj2.CS_8__locals1;
						num2 = ++obj2.i;
					}
					return;
				}
			}
			Action<IUserProfile[]> callback4 = obj.callback;
			InvokeCallbackOnGameThread(callback4, new IUserProfile[0]);
		}

		public void LoadAchievements(Action<Achievement[]> callback)
		{
			__c__DisplayClass49_0 obj = new __c__DisplayClass49_0();
			obj.callback = callback;
			AndroidJavaObject achievementsClient = getAchievementsClient();
			AndroidJavaObject androidJavaObject = achievementsClient;
			Exception ex = null;
			try
			{
				achievementsClient.Call<AndroidJavaObject>("load", new object[1] { false });
				Exception ex2 = null;
				Exception ex3 = ex2;
				Exception ex5;
				try
				{
					Action<AndroidJavaObject> callback2 = obj.LoadAchievements__b__0;
					AndroidTaskUtils.AddOnSuccessListener((AndroidJavaObject)(object)ex2, callback2);
					Action<AndroidJavaObject> callback3 = obj.LoadAchievements__b__1;
					AddOnFailureListenerWithSignOut((AndroidJavaObject)(object)ex3, callback3);
				}
				catch (Exception ex4)
				{
					ex2 = ex4;
					ex5 = ex4;
					goto IL_0089;
				}
				ex5 = null;
				goto IL_0089;
				IL_0089:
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
			((IDisposable)androidJavaObject)?.Dispose();
			if (ex == null)
			{
				return;
			}
			throw ex;
		}

		public void UnlockAchievement(string achId, Action<bool> callback)
		{
			//IL_006b: Expected I8, but got Obj
			//IL_00a1: Expected I4, but got I8
			//IL_0063: Expected I4, but got I8
			__Rewind.Note("2 part(s) of this method were not recovered: Frame value used as data (%2082 Add); Frame value used as data (%3650 Add)");
			long num = 0L;
			AndroidJavaObject androidJavaObject;
			Exception ex2;
			if (IsAuthenticated())
			{
				AndroidJavaObject achievementsClient = getAchievementsClient();
				androidJavaObject = achievementsClient;
				num = 0L;
				try
				{
					achievementsClient.Call("unlock", achId);
					InvokeCallbackOnGameThread(callback, (byte)__Rewind.Opaque<long>("__frame()") != 0);
				}
				catch (Exception ex)
				{
					num = 0L;
					ex2 = ex;
					goto IL_0074;
				}
				ex2 = null;
				goto IL_0074;
			}
			num &= -256L;
			InvokeCallbackOnGameThread(callback, (byte)__Rewind.Opaque<long>("__frame()") != 0);
			return;
			IL_0074:
			((IDisposable)androidJavaObject)?.Dispose();
			if (ex2 == null)
			{
				return;
			}
			throw ex2;
		}

		public void RevealAchievement(string achId, Action<bool> callback)
		{
			//IL_006b: Expected I8, but got Obj
			//IL_00a1: Expected I4, but got I8
			//IL_0063: Expected I4, but got I8
			__Rewind.Note("2 part(s) of this method were not recovered: Frame value used as data (%2082 Add); Frame value used as data (%3650 Add)");
			long num = 0L;
			AndroidJavaObject androidJavaObject;
			Exception ex2;
			if (IsAuthenticated())
			{
				AndroidJavaObject achievementsClient = getAchievementsClient();
				androidJavaObject = achievementsClient;
				num = 0L;
				try
				{
					achievementsClient.Call("reveal", achId);
					InvokeCallbackOnGameThread(callback, (byte)__Rewind.Opaque<long>("__frame()") != 0);
				}
				catch (Exception ex)
				{
					num = 0L;
					ex2 = ex;
					goto IL_0074;
				}
				ex2 = null;
				goto IL_0074;
			}
			num &= -256L;
			InvokeCallbackOnGameThread(callback, (byte)__Rewind.Opaque<long>("__frame()") != 0);
			return;
			IL_0074:
			((IDisposable)androidJavaObject)?.Dispose();
			if (ex2 == null)
			{
				return;
			}
			throw ex2;
		}

		public void IncrementAchievement(string achId, int steps, Action<bool> callback)
		{
			//IL_0080: Expected I8, but got Obj
			//IL_00b6: Expected I4, but got I8
			//IL_0078: Expected I4, but got I8
			__Rewind.Note("2 part(s) of this method were not recovered: Frame value used as data (%2831 Add); Frame value used as data (%4669 Add)");
			long num = 0L;
			AndroidJavaObject androidJavaObject;
			Exception ex2;
			if (IsAuthenticated())
			{
				AndroidJavaObject achievementsClient = getAchievementsClient();
				androidJavaObject = achievementsClient;
				num = 0L;
				try
				{
					object[] array = new object[2] { achId, null };
					array[1] = steps;
					achievementsClient.Call("increment", array);
					InvokeCallbackOnGameThread(callback, (byte)__Rewind.Opaque<long>("__frame()") != 0);
				}
				catch (Exception ex)
				{
					num = 0L;
					ex2 = ex;
					goto IL_0089;
				}
				ex2 = null;
				goto IL_0089;
			}
			num &= -256L;
			InvokeCallbackOnGameThread(callback, (byte)__Rewind.Opaque<long>("__frame()") != 0);
			return;
			IL_0089:
			((IDisposable)androidJavaObject)?.Dispose();
			if (ex2 == null)
			{
				return;
			}
			throw ex2;
		}

		public void SetStepsAtLeast(string achId, int steps, Action<bool> callback)
		{
			//IL_0080: Expected I8, but got Obj
			//IL_00b6: Expected I4, but got I8
			//IL_0078: Expected I4, but got I8
			__Rewind.Note("2 part(s) of this method were not recovered: Frame value used as data (%2831 Add); Frame value used as data (%4669 Add)");
			long num = 0L;
			AndroidJavaObject androidJavaObject;
			Exception ex2;
			if (IsAuthenticated())
			{
				AndroidJavaObject achievementsClient = getAchievementsClient();
				androidJavaObject = achievementsClient;
				num = 0L;
				try
				{
					object[] array = new object[2] { achId, null };
					array[1] = steps;
					achievementsClient.Call("setSteps", array);
					InvokeCallbackOnGameThread(callback, (byte)__Rewind.Opaque<long>("__frame()") != 0);
				}
				catch (Exception ex)
				{
					num = 0L;
					ex2 = ex;
					goto IL_0089;
				}
				ex2 = null;
				goto IL_0089;
			}
			num &= -256L;
			InvokeCallbackOnGameThread(callback, (byte)__Rewind.Opaque<long>("__frame()") != 0);
			return;
			IL_0089:
			((IDisposable)androidJavaObject)?.Dispose();
			if (ex2 == null)
			{
				return;
			}
			throw ex2;
		}

		public void ShowAchievementsUI(Action<UIStatus> callback)
		{
			//IL_0035: Expected I4, but got I8
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%784 Add)");
			if (IsAuthenticated())
			{
				AndroidHelperFragment.ShowAchievementsUI(GetUiSignOutCallbackOnGameThread(callback));
			}
			else
			{
				InvokeCallbackOnGameThread(callback, (UIStatus)__Rewind.Opaque<long>("__frame()"));
			}
		}

		public int LeaderboardMaxResults()
		{
			return mLeaderboardMaxResults;
		}

		public void ShowLeaderboardUI(string leaderboardId, LeaderboardTimeSpan span, Action<UIStatus> callback)
		{
			//IL_0040: Expected I4, but got I8
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%847 Add)");
			if (IsAuthenticated())
			{
				Action<UIStatus> uiSignOutCallbackOnGameThread = GetUiSignOutCallbackOnGameThread(callback);
				if (leaderboardId != null)
				{
					AndroidHelperFragment.ShowLeaderboardUI(leaderboardId, span, uiSignOutCallbackOnGameThread);
				}
				else
				{
					AndroidHelperFragment.ShowAllLeaderboardsUI(uiSignOutCallbackOnGameThread);
				}
			}
			else
			{
				InvokeCallbackOnGameThread(callback, (UIStatus)__Rewind.Opaque<long>("__frame()"));
			}
		}

		private void AddOnFailureListenerWithSignOut(AndroidJavaObject task, Action<AndroidJavaObject> callback)
		{
			__c__DisplayClass57_0 obj = new __c__DisplayClass57_0();
			obj.__4__this = this;
			obj.callback = callback;
			Action<AndroidJavaObject> callback2 = obj.AddOnFailureListenerWithSignOut__b__0;
			AndroidTaskUtils.AddOnFailureListener(task, callback2);
		}

		private Action<UIStatus> GetUiSignOutCallbackOnGameThread(Action<UIStatus> callback)
		{
			__c__DisplayClass58_0 obj = new __c__DisplayClass58_0();
			obj.__4__this = this;
			obj.callback = callback;
			Action<UIStatus> callback2 = obj.GetUiSignOutCallbackOnGameThread__b__0;
			return AsOnGameThreadCallback(callback2);
		}

		public void LoadScores(string leaderboardId, LeaderboardStart start, int rowCount, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan, Action<LeaderboardScoreData> callback)
		{
			__c__DisplayClass59_0 obj = new __c__DisplayClass59_0();
			obj.callback = callback;
			obj.__4__this = this;
			obj.leaderboardId = leaderboardId;
			obj.collection = collection;
			obj.timeSpan = timeSpan;
			AndroidJavaObject leaderboardsClient = getLeaderboardsClient();
			AndroidJavaObject androidJavaObject = leaderboardsClient;
			Exception ex = null;
			string methodName = ((start != LeaderboardStart.TopScores) ? "loadPlayerCenteredScores" : "loadTopScores");
			try
			{
				object[] array = new object[4] { obj.leaderboardId, null, null, null };
				int num = AndroidJavaConverter.ToLeaderboardVariantTimeSpan(obj.timeSpan);
				array[1] = num;
				int num2 = AndroidJavaConverter.ToLeaderboardVariantCollection(obj.collection);
				array[2] = num2;
				array[3] = rowCount;
				leaderboardsClient.Call<AndroidJavaObject>(methodName, array);
				Exception ex2 = null;
				Exception ex3 = ex2;
				Exception ex5;
				try
				{
					Action<AndroidJavaObject> callback2 = obj.LoadScores__b__0;
					AndroidTaskUtils.AddOnSuccessListener((AndroidJavaObject)(object)ex2, callback2);
					Action<AndroidJavaObject> callback3 = obj.LoadScores__b__1;
					AddOnFailureListenerWithSignOut((AndroidJavaObject)(object)ex3, callback3);
				}
				catch (Exception ex4)
				{
					ex2 = ex4;
					ex5 = ex4;
					goto IL_0105;
				}
				ex5 = null;
				goto IL_0105;
				IL_0105:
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
			((IDisposable)androidJavaObject)?.Dispose();
			if (ex == null)
			{
				return;
			}
			throw ex;
		}

		public void LoadMoreScores(ScorePageToken token, int rowCount, Action<LeaderboardScoreData> callback)
		{
			__c__DisplayClass60_0 obj = new __c__DisplayClass60_0();
			obj.callback = callback;
			obj.__4__this = this;
			obj.token = token;
			AndroidJavaObject leaderboardsClient = getLeaderboardsClient();
			AndroidJavaObject androidJavaObject = leaderboardsClient;
			Exception ex = null;
			try
			{
				object[] array = new object[3]
				{
					obj.token.InternalObject,
					null,
					null
				};
				array[1] = rowCount;
				int num = AndroidJavaConverter.ToPageDirection(obj.token.Direction);
				array[2] = num;
				leaderboardsClient.Call<AndroidJavaObject>("loadMoreScores", array);
				Exception ex2 = null;
				Exception ex3 = ex2;
				Exception ex5;
				try
				{
					Action<AndroidJavaObject> callback2 = obj.LoadMoreScores__b__0;
					AndroidTaskUtils.AddOnSuccessListener((AndroidJavaObject)(object)ex2, callback2);
					Action<AndroidJavaObject> callback3 = obj.LoadMoreScores__b__1;
					AddOnFailureListenerWithSignOut((AndroidJavaObject)(object)ex3, callback3);
				}
				catch (Exception ex4)
				{
					ex2 = ex4;
					ex5 = ex4;
					goto IL_00cf;
				}
				ex5 = null;
				goto IL_00cf;
				IL_00cf:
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
			((IDisposable)androidJavaObject)?.Dispose();
			if (ex == null)
			{
				return;
			}
			throw ex;
		}

		private LeaderboardScoreData CreateLeaderboardScoreData(string leaderboardId, LeaderboardCollection collection, LeaderboardTimeSpan timespan, ResponseStatus status, AndroidJavaObject leaderboardScoresJava)
		{
			//IL_0209: Expected I8, but got Obj
			//IL_0491: Expected I8, but got Obj
			__Rewind.Note("16 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on");
			long num = 0L;
			int num2 = 0;
			long milliseconds = 0L;
			long rank = 0L;
			long num3 = 0L;
			long bits = 0L;
			long value = 0L;
			long bits2 = 0L;
			LeaderboardScoreData leaderboardScoreData = new LeaderboardScoreData(leaderboardId, status);
			leaderboardScoresJava.Call<AndroidJavaObject>("getScores", Array.Empty<object>());
			__Rewind.Opaque<AndroidJavaObject>("__receiver(local166)").Call<int>("getCount", Array.Empty<object>());
			int num4 = (int)num;
			if (num4 < 1)
			{
				goto IL_026d;
			}
			int num5 = 0;
			while (true)
			{
				object[] array = new object[1];
				num2 = num5;
				array[0] = num2;
				__Rewind.Opaque<AndroidJavaObject>("__receiver(local166)").Call<AndroidJavaObject>("get", array);
				num = 0L;
				long num6 = num;
				int num8;
				try
				{
					__Rewind.Opaque<AndroidJavaObject>("__receiver(local166)").Call<long>("getTimestampMillis", Array.Empty<object>());
					DateTime date = AndroidJavaConverter.ToDateTime(milliseconds);
					__Rewind.Opaque<AndroidJavaObject>("__receiver(local161)").Call<long>("getRank", Array.Empty<object>());
					__Rewind.Opaque<AndroidJavaObject>("__receiver(local161)").Call<AndroidJavaObject>("getScoreHolder", Array.Empty<object>());
					num2 = 0;
					Exception ex = null;
					long num7 = num3;
					Exception ex3;
					string playerId;
					try
					{
						__Rewind.Opaque<AndroidJavaObject>("__receiver(local174)").Call<string>("getPlayerId", Array.Empty<object>());
					}
					catch (Exception ex2)
					{
						ex = ex2;
						ex3 = ex2;
						playerId = "";
						goto IL_0181;
					}
					ex3 = null;
					playerId = __Rewind.Reference<string>(bits);
					goto IL_0181;
					IL_0181:
					if (num7 != 0L)
					{
						__Rewind.Reference<IDisposable>(num7).Dispose();
					}
					if (ex3 != null)
					{
						throw ex3;
					}
					__Rewind.Opaque<AndroidJavaObject>("__receiver(local161)").Call<long>("getRawScore", Array.Empty<object>());
					__Rewind.Opaque<AndroidJavaObject>("__receiver(local161)").Call<string>("getScoreTag", Array.Empty<object>());
					PlayGamesScore score = new PlayGamesScore(date, null, (ulong)rank, playerId, (ulong)value, __Rewind.Reference<string>(bits2));
					leaderboardScoreData.AddScore(score);
				}
				catch (Exception ex4)
				{
					num = 0L;
					num8 = 0;
					goto IL_0211;
				}
				num8 = 5;
				goto IL_0211;
				IL_0211:
				if (num6 != 0L)
				{
					__Rewind.Reference<IDisposable>(num6).Dispose();
				}
				if (num != 0L)
				{
					break;
				}
				if (num8 == 5 || num8 == 0)
				{
					int num9 = num5 + 1;
					if (num9 != num4)
					{
						num5 = num9;
						continue;
					}
					goto IL_026d;
				}
				goto IL_04c4;
			}
			goto IL_04c8;
			IL_04c8:
			long bits3 = num;
			throw __Rewind.Reference<Exception>(bits3);
			IL_026d:
			ScorePageToken nextPageToken = new ScorePageToken(__Rewind.Reference<object>(num), leaderboardId, collection, timespan, ScorePageDirection.Forward);
			leaderboardScoreData.NextPageToken = nextPageToken;
			ScorePageToken prevPageToken = new ScorePageToken(__Rewind.Reference<object>(num), leaderboardId, collection, timespan, ScorePageDirection.Backward);
			leaderboardScoreData.PrevPageToken = prevPageToken;
			leaderboardScoresJava.Call<AndroidJavaObject>("getLeaderboard", Array.Empty<object>());
			num = 0L;
			long num10 = num;
			try
			{
				__Rewind.Opaque<AndroidJavaObject>("__receiver(local166)").Call<AndroidJavaObject>("getVariants", Array.Empty<object>());
				long num11 = num2;
				num2 = 0;
				Exception ex = null;
				try
				{
					object[] args = new object[1] { 0 };
					__Rewind.Opaque<AndroidJavaObject>("__receiver(local169)").Call<AndroidJavaObject>("get", args);
					Exception ex5 = null;
					Exception ex6 = ex5;
					Exception ex8;
					try
					{
						__Rewind.Opaque<AndroidJavaObject>("__receiver(local163)").Call<string>("getDisplayName", Array.Empty<object>());
						leaderboardScoreData.Title = null;
						__Rewind.Opaque<AndroidJavaObject>("__receiver(local164)").Call<bool>("hasPlayerInfo", Array.Empty<object>());
						if (0 != 0)
						{
							DateTime date2 = AndroidJavaConverter.ToDateTime(0L);
							__Rewind.Opaque<AndroidJavaObject>("__receiver(local164)").Call<long>("getPlayerRank", Array.Empty<object>());
							__Rewind.Opaque<AndroidJavaObject>("__receiver(local164)").Call<long>("getRawPlayerScore", Array.Empty<object>());
							__Rewind.Opaque<AndroidJavaObject>("__receiver(local164)").Call<string>("getPlayerScoreTag", Array.Empty<object>());
							string id = mUser.id;
							PlayGamesScore playerScore = new PlayGamesScore(date2, null, 0uL, id, 0uL, null);
							leaderboardScoreData.PlayerScore = playerScore;
						}
						__Rewind.Opaque<AndroidJavaObject>("__receiver(local164)").Call<long>("getNumScores", Array.Empty<object>());
					}
					catch (Exception ex7)
					{
						ex5 = ex7;
						ex8 = ex7;
						goto IL_0425;
					}
					leaderboardScoreData.ApproximateCount = 0uL;
					ex8 = null;
					goto IL_0425;
					IL_0425:
					((IDisposable)ex6)?.Dispose();
					if (ex8 != null)
					{
						throw ex8;
					}
				}
				catch (Exception ex9)
				{
					ex = ex9;
				}
				if (num11 != 0L)
				{
					__Rewind.Reference<IDisposable>(num11).Dispose();
				}
				if (num2 != 0)
				{
					throw ex;
				}
			}
			catch (Exception ex10)
			{
				num = 0L;
			}
			if (num10 != 0L)
			{
				__Rewind.Reference<IDisposable>(num10).Dispose();
			}
			if (num == 0L)
			{
				goto IL_04c4;
			}
			goto IL_04c8;
			IL_04c4:
			return leaderboardScoreData;
		}

		public void SubmitScore(string leaderboardId, long score, Action<bool> callback)
		{
			//IL_0097: Expected I8, but got Obj
			//IL_003a: Expected I4, but got I8
			//IL_008f: Expected I4, but got I8
			__Rewind.Note("2 part(s) of this method were not recovered: Frame value used as data (%1074 Add); Frame value used as data (%3138 Add)");
			long num = 0L;
			if (!IsAuthenticated())
			{
				num &= -256L;
				InvokeCallbackOnGameThread(callback, (byte)__Rewind.Opaque<long>("__frame()") != 0);
			}
			AndroidJavaObject leaderboardsClient = getLeaderboardsClient();
			AndroidJavaObject androidJavaObject = leaderboardsClient;
			num = 0L;
			Exception ex2;
			try
			{
				object[] array = new object[2] { leaderboardId, null };
				array[1] = score;
				leaderboardsClient.Call("submitScore", array);
				InvokeCallbackOnGameThread(callback, (byte)__Rewind.Opaque<long>("__frame()") != 0);
			}
			catch (Exception ex)
			{
				num = 0L;
				ex2 = ex;
				goto IL_00a0;
			}
			ex2 = null;
			goto IL_00a0;
			IL_00a0:
			((IDisposable)androidJavaObject)?.Dispose();
			if (ex2 == null)
			{
				return;
			}
			throw ex2;
		}

		public void SubmitScore(string leaderboardId, long score, string metadata, Action<bool> callback)
		{
			//IL_00a2: Expected I8, but got Obj
			//IL_003b: Expected I4, but got I8
			//IL_009a: Expected I4, but got I8
			__Rewind.Note("2 part(s) of this method were not recovered: Frame value used as data (%1081 Add); Frame value used as data (%3721 Add)");
			long num = 0L;
			if (!IsAuthenticated())
			{
				num &= -256L;
				InvokeCallbackOnGameThread(callback, (byte)__Rewind.Opaque<long>("__frame()") != 0);
			}
			AndroidJavaObject leaderboardsClient = getLeaderboardsClient();
			AndroidJavaObject androidJavaObject = leaderboardsClient;
			num = 0L;
			Exception ex2;
			try
			{
				object[] array = new object[3] { leaderboardId, null, null };
				array[1] = score;
				array[2] = metadata;
				leaderboardsClient.Call("submitScore", array);
				InvokeCallbackOnGameThread(callback, (byte)__Rewind.Opaque<long>("__frame()") != 0);
			}
			catch (Exception ex)
			{
				num = 0L;
				ex2 = ex;
				goto IL_00ab;
			}
			ex2 = null;
			goto IL_00ab;
			IL_00ab:
			((IDisposable)androidJavaObject)?.Dispose();
			if (ex2 == null)
			{
				return;
			}
			throw ex2;
		}

		public void RequestPermissions(string[] scopes, Action<SignInStatus> callback)
		{
			__c__DisplayClass64_0 obj = new __c__DisplayClass64_0();
			obj.__4__this = this;
			obj.callback = callback;
			obj.callback = AsOnGameThreadCallback(obj.callback);
			AndroidTokenClient androidTokenClient = mTokenClient;
			Action<SignInStatus> callback2 = obj.RequestPermissions__b__0;
			androidTokenClient.RequestPermissions(scopes, callback2);
		}

		private void UpdateClients()
		{
			object gameServicesLock = GameServicesLock;
			bool lockTaken = false;
			object obj = gameServicesLock;
			try
			{
				Monitor.Enter(gameServicesLock, ref lockTaken);
				AndroidJavaObject account = mTokenClient.GetAccount();
				AndroidSavedGameClient androidSavedGameClient = new AndroidSavedGameClient(this, account);
				mSavedGameClient = androidSavedGameClient;
				AndroidEventsClient androidEventsClient = new AndroidEventsClient(account);
				mEventsClient = androidEventsClient;
				IVideoClient videoClient = mVideoClient;
				bool isCaptureSupported = videoClient.IsCaptureSupported();
				AndroidVideoClient androidVideoClient = new AndroidVideoClient(isCaptureSupported, account);
				mVideoClient = androidVideoClient;
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(obj);
				}
			}
		}

		public bool HasPermissions(string[] scopes)
		{
			return mTokenClient.HasPermissions(scopes);
		}

		public ISavedGameClient GetSavedGameClient()
		{
			lock (GameServicesLock)
			{
				return mSavedGameClient;
			}
		}

		public IEventsClient GetEventsClient()
		{
			lock (GameServicesLock)
			{
				return mEventsClient;
			}
		}

		public IVideoClient GetVideoClient()
		{
			lock (GameServicesLock)
			{
				return mVideoClient;
			}
		}

		private AndroidJavaObject getAchievementsClient()
		{
			long bits = 0L;
			AndroidJavaClass androidJavaClass = mGamesClass;
			androidJavaClass.CallStatic<AndroidJavaObject>("getAchievementsClient", new object[2]
			{
				AndroidHelperFragment.GetActivity(),
				mTokenClient.GetAccount()
			});
			return __Rewind.Reference<AndroidJavaObject>(bits);
		}

		private AndroidJavaObject getGamesClient()
		{
			long bits = 0L;
			AndroidJavaClass androidJavaClass = mGamesClass;
			androidJavaClass.CallStatic<AndroidJavaObject>("getGamesClient", new object[2]
			{
				AndroidHelperFragment.GetActivity(),
				mTokenClient.GetAccount()
			});
			return __Rewind.Reference<AndroidJavaObject>(bits);
		}

		private AndroidJavaObject getPlayersClient()
		{
			long bits = 0L;
			AndroidJavaClass androidJavaClass = mGamesClass;
			androidJavaClass.CallStatic<AndroidJavaObject>("getPlayersClient", new object[2]
			{
				AndroidHelperFragment.GetActivity(),
				mTokenClient.GetAccount()
			});
			return __Rewind.Reference<AndroidJavaObject>(bits);
		}

		private AndroidJavaObject getLeaderboardsClient()
		{
			long bits = 0L;
			AndroidJavaClass androidJavaClass = mGamesClass;
			androidJavaClass.CallStatic<AndroidJavaObject>("getLeaderboardsClient", new object[2]
			{
				AndroidHelperFragment.GetActivity(),
				mTokenClient.GetAccount()
			});
			return __Rewind.Reference<AndroidJavaObject>(bits);
		}

		private AndroidJavaObject getPlayerStatsClient()
		{
			long bits = 0L;
			AndroidJavaClass androidJavaClass = mGamesClass;
			androidJavaClass.CallStatic<AndroidJavaObject>("getPlayerStatsClient", new object[2]
			{
				AndroidHelperFragment.GetActivity(),
				mTokenClient.GetAccount()
			});
			return __Rewind.Reference<AndroidJavaObject>(bits);
		}

		private AndroidJavaObject getVideosClient()
		{
			long bits = 0L;
			AndroidJavaClass androidJavaClass = mGamesClass;
			androidJavaClass.CallStatic<AndroidJavaObject>("getVideosClient", new object[2]
			{
				AndroidHelperFragment.GetActivity(),
				mTokenClient.GetAccount()
			});
			return __Rewind.Reference<AndroidJavaObject>(bits);
		}
	}
}
