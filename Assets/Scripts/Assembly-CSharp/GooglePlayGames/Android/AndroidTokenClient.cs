using System;
using System.Collections.Generic;
using System.Linq;
using GooglePlayGames.BasicApi;
using GooglePlayGames.OurUtils;
using UnityEngine;

namespace GooglePlayGames.Android
{
	internal class AndroidTokenClient : TokenClient
	{
		private class ResultCallbackProxy : AndroidJavaProxy
		{
			private Action<AndroidJavaObject> mCallback;

			public ResultCallbackProxy(Action<AndroidJavaObject> callback)
				: base("com/google/android/gms/common/api/ResultCallback")
			{
				mCallback = callback;
			}

			public void onResult(AndroidJavaObject tokenResult)
			{
				Action<AndroidJavaObject> action = mCallback;
				action(tokenResult);
			}
		}

		private const string HelperFragmentClass = "com.google.games.bridge.HelperFragment";

		private bool requestEmail;

		private bool requestAuthCode;

		private bool requestIdToken;

		private List<string> oauthScopes;

		private string webClientId;

		private bool forceRefresh;

		private bool hidePopups;

		private string accountName;

		private AndroidJavaObject account;

		private string email;

		private string authCode;

		private string idToken;

		public void SetRequestAuthCode(bool flag, bool forceRefresh)
		{
			requestAuthCode = flag;
			this.forceRefresh = forceRefresh;
		}

		public void SetRequestEmail(bool flag)
		{
			requestEmail = flag;
		}

		public void SetRequestIdToken(bool flag)
		{
			requestIdToken = flag;
		}

		public void SetWebClientId(string webClientId)
		{
			this.webClientId = webClientId;
		}

		public void SetHidePopups(bool flag)
		{
			hidePopups = flag;
		}

		public void SetAccountName(string accountName)
		{
			this.accountName = accountName;
		}

		public void AddOauthScopes(params string[] scopes)
		{
			if (scopes != null)
			{
				List<string> list = oauthScopes;
				List<string> list3;
				if (list == null)
				{
					List<string> list2 = new List<string>();
					oauthScopes = list2;
					list3 = oauthScopes;
				}
				else
				{
					list3 = list;
				}
				list3.AddRange(scopes);
			}
		}

		public void Signout()
		{
			account = null;
			authCode = null;
			email = null;
			idToken = null;
			Action action = () =>
			{
				Debug.Log("Calling Signout in token client");
				AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.games.bridge.HelperFragment");
				androidJavaClass.CallStatic("signOut", AndroidHelperFragment.GetActivity());
			};
			PlayGamesHelperObject.RunOnGameThread(action);
		}

		public string GetEmail()
		{
			return email;
		}

		public string GetAuthCode()
		{
			return authCode;
		}

		public string GetIdToken()
		{
			return idToken;
		}

		public void FetchTokens(bool silent, Action<int> callback)
		{
			Action action = () =>
			{
				DoFetchToken(silent, callback);
			};
			PlayGamesHelperObject.RunOnGameThread(action);
		}

		public void RequestPermissions(string[] scopes, Action<SignInStatus> callback)
		{
			__Rewind.Note("2 part(s) of this method were not recovered: Frame value used as data (%3038 Add); load: address without a typed base");
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.games.bridge.HelperFragment");
			AndroidJavaClass androidJavaClass2 = androidJavaClass;
			Exception ex = null;
			try
			{
				AndroidJavaObject activity = AndroidHelperFragment.GetActivity();
				Exception ex2 = null;
				long num = __Rewind.Opaque<long>("__frame()");
				try
				{
					androidJavaClass2.CallStatic<AndroidJavaObject>("showRequestPermissionsUi", new object[2]
					{
						activity,
						oauthScopes.Union(scopes).ToArray()
					});
					Exception ex3 = null;
					Exception ex4 = ex3;
					Exception ex6;
					try
					{
						Action<AndroidJavaObject> callback2 = (AndroidJavaObject accountWithNewScopes) =>
						{
							__Rewind.Note("2 part(s) of this method were not recovered: Frame value used as data (%4988 Add); Frame value used as data (%4991 Add)");
							long num3 = 0L;
							if (accountWithNewScopes != null)
							{
								account = accountWithNewScopes;
								AndroidTokenClient androidTokenClient = this;
								androidTokenClient.account.Call<string>("getEmail", Array.Empty<object>());
								androidTokenClient.email = __Rewind.Reference<string>(num3);
								AndroidTokenClient androidTokenClient2 = this;
								androidTokenClient2.account.Call<string>("getIdToken", Array.Empty<object>());
								androidTokenClient2.idToken = __Rewind.Reference<string>(num3);
								AndroidTokenClient androidTokenClient3 = this;
								androidTokenClient3.account.Call<string>("getServerAuthCode", Array.Empty<object>());
								androidTokenClient3.authCode = __Rewind.Reference<string>(num3);
								oauthScopes = oauthScopes.Union(scopes).ToList();
								Action<SignInStatus> action = callback;
								num3 &= -4294967296L;
								action((SignInStatus)__Rewind.Opaque<int>("__frame()"));
							}
							else
							{
								Action<SignInStatus> action2 = callback;
								num3 = (num3 & -4294967296L) | 4L;
								action2((SignInStatus)__Rewind.Opaque<int>("__frame()"));
							}
						};
						AndroidTaskUtils.AddOnSuccessListener((AndroidJavaObject)(object)ex3, disposeResult: false, callback2);
						Action<AndroidJavaObject> callback3 = (AndroidJavaObject e) =>
						{
							__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%3078 Add)");
							long num3 = 0L;
							e.Call<int>("getStatusCode", Array.Empty<object>());
							SignInStatus signInStatus = SignInHelper.ToSignInStatus((int)num3);
							SignInStatus signInStatus2 = signInStatus;
							GooglePlayGames.OurUtils.Logger.e("Exception requesting new permissions: " + signInStatus2);
							Action<SignInStatus> action = callback;
							action((SignInStatus)__Rewind.Opaque<int>("__frame()"));
						};
						AndroidTaskUtils.AddOnFailureListener((AndroidJavaObject)(object)ex4, callback3);
					}
					catch (Exception ex5)
					{
						ex3 = ex5;
						ex6 = ex5;
						goto IL_00da;
					}
					ex6 = null;
					goto IL_00da;
					IL_00da:
					((IDisposable)ex4)?.Dispose();
					if (ex6 != null)
					{
						throw ex6;
					}
				}
				catch (Exception ex7)
				{
					ex2 = ex7;
				}
				long num2 = __Rewind.Opaque<long>("__load8(local119)");
				if (num2 != 0L)
				{
					__Rewind.Reference<IDisposable>(num2).Dispose();
				}
				if (ex2 != null)
				{
					throw ex2;
				}
			}
			catch (Exception ex8)
			{
				ex = ex8;
			}
			((IDisposable)androidJavaClass2)?.Dispose();
			if (ex == null)
			{
				return;
			}
			throw ex;
		}

		public bool HasPermissions(string[] scopes)
		{
			byte b = 0;
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.games.bridge.HelperFragment");
			using AndroidJavaClass androidJavaClass2 = androidJavaClass;
			using AndroidJavaObject androidJavaObject = AndroidHelperFragment.GetActivity();
			androidJavaClass2.CallStatic<bool>("hasPermissions", new object[2] { androidJavaObject, scopes });
			return b != 0;
		}

		private void DoFetchToken(bool silent, Action<int> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on");
			try
			{
				AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.games.bridge.HelperFragment");
				AndroidJavaClass androidJavaClass2 = androidJavaClass;
				Exception ex = null;
				try
				{
					AndroidJavaObject activity = AndroidHelperFragment.GetActivity();
					Exception ex2 = null;
					try
					{
						object[] array = new object[10] { activity, null, null, null, null, null, null, null, null, null };
						bool flag = silent;
						array[1] = flag;
						bool flag2 = requestAuthCode;
						array[2] = flag2;
						bool flag3 = requestEmail;
						array[3] = flag3;
						bool flag4 = requestIdToken;
						array[4] = flag4;
						array[5] = webClientId;
						bool flag5 = forceRefresh;
						array[6] = flag5;
						array[7] = oauthScopes.ToArray();
						bool flag6 = hidePopups;
						array[8] = flag6;
						array[9] = accountName;
						androidJavaClass2.CallStatic<AndroidJavaObject>("fetchToken", array);
						Exception ex3 = null;
						Exception ex4 = ex3;
						Exception ex6;
						try
						{
							object[] array2 = new object[1];
							Action<AndroidJavaObject> callback2 = (AndroidJavaObject tokenResult) =>
							{
								__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%6142 Add)");
								long num = 0L;
								AndroidTokenClient androidTokenClient = this;
								tokenResult.Call<AndroidJavaObject>("getAccount", Array.Empty<object>());
								androidTokenClient.account = __Rewind.Reference<AndroidJavaObject>(num);
								AndroidTokenClient androidTokenClient2 = this;
								tokenResult.Call<string>("getAuthCode", Array.Empty<object>());
								androidTokenClient2.authCode = __Rewind.Reference<string>(num);
								AndroidTokenClient androidTokenClient3 = this;
								tokenResult.Call<string>("getEmail", Array.Empty<object>());
								androidTokenClient3.email = __Rewind.Reference<string>(num);
								AndroidTokenClient androidTokenClient4 = this;
								tokenResult.Call<string>("getIdToken", Array.Empty<object>());
								androidTokenClient4.idToken = __Rewind.Reference<string>(num);
								Action<int> action = callback;
								tokenResult.Call<int>("getStatusCode", Array.Empty<object>());
								int num2 = (int)num;
								num = (num & -4294967296L) | (long)((ulong)(uint)num2 & 0xFFFFFFFFuL);
								action(__Rewind.Opaque<int>("__frame()"));
							};
							ResultCallbackProxy resultCallbackProxy = new ResultCallbackProxy(callback2);
							array2[0] = resultCallbackProxy;
							__Rewind.Opaque<AndroidJavaObject>("__receiver(local128)").Call("setResultCallback", array2);
						}
						catch (Exception ex5)
						{
							ex3 = ex5;
							ex6 = ex5;
							goto IL_016e;
						}
						ex6 = null;
						goto IL_016e;
						IL_016e:
						((IDisposable)ex4)?.Dispose();
						if (ex6 != null)
						{
							throw ex6;
						}
					}
					catch (Exception ex7)
					{
						ex2 = ex7;
					}
					((IDisposable)activity)?.Dispose();
					if (ex2 != null)
					{
						throw ex2;
					}
				}
				catch (Exception ex8)
				{
					ex = ex8;
				}
				((IDisposable)androidJavaClass2)?.Dispose();
				if (ex == null)
				{
					return;
				}
				throw ex;
			}
			catch (Exception ex9)
			{
				GooglePlayGames.OurUtils.Logger.e("Exception launching token request: " + ex9.Message);
				GooglePlayGames.OurUtils.Logger.e(ex9.ToString());
			}
		}

		public AndroidJavaObject GetAccount()
		{
			return account;
		}

		public void GetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback)
		{
			Action action = () =>
			{
				DoGetAnotherServerAuthCode(reAuthenticateIfNeeded, callback);
			};
			PlayGamesHelperObject.RunOnGameThread(action);
		}

		private void DoGetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on");
			try
			{
				AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.games.bridge.HelperFragment");
				AndroidJavaClass androidJavaClass2 = androidJavaClass;
				Exception ex = null;
				try
				{
					AndroidJavaObject activity = AndroidHelperFragment.GetActivity();
					Exception ex2 = null;
					try
					{
						object[] array = new object[10] { activity, null, null, null, null, null, null, null, null, null };
						bool flag = reAuthenticateIfNeeded;
						array[1] = flag;
						array[2] = true;
						array[3] = false;
						array[4] = false;
						array[5] = webClientId;
						array[6] = false;
						array[7] = oauthScopes.ToArray();
						array[8] = true;
						array[9] = "";
						androidJavaClass2.CallStatic<AndroidJavaObject>("fetchToken", array);
						Exception ex3 = null;
						Exception ex4 = ex3;
						Exception ex6;
						try
						{
							object[] array2 = new object[1];
							Action<AndroidJavaObject> callback2 = (AndroidJavaObject tokenResult) =>
							{
								long bits = 0L;
								Action<string> action = callback;
								tokenResult.Call<string>("getAuthCode", Array.Empty<object>());
								action(__Rewind.Reference<string>(bits));
							};
							ResultCallbackProxy resultCallbackProxy = new ResultCallbackProxy(callback2);
							array2[0] = resultCallbackProxy;
							__Rewind.Opaque<AndroidJavaObject>("__receiver(local128)").Call("setResultCallback", array2);
						}
						catch (Exception ex5)
						{
							ex3 = ex5;
							ex6 = ex5;
							goto IL_0138;
						}
						ex6 = null;
						goto IL_0138;
						IL_0138:
						((IDisposable)ex4)?.Dispose();
						if (ex6 != null)
						{
							throw ex6;
						}
					}
					catch (Exception ex7)
					{
						ex2 = ex7;
					}
					((IDisposable)activity)?.Dispose();
					if (ex2 != null)
					{
						throw ex2;
					}
				}
				catch (Exception ex8)
				{
					ex = ex8;
				}
				((IDisposable)androidJavaClass2)?.Dispose();
				if (ex == null)
				{
					return;
				}
				throw ex;
			}
			catch (Exception ex9)
			{
				GooglePlayGames.OurUtils.Logger.e("Exception launching token request: " + ex9.Message);
				GooglePlayGames.OurUtils.Logger.e(ex9.ToString());
			}
		}
	}
}
