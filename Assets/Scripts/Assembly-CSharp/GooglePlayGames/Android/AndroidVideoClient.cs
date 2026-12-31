using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.Video;
using GooglePlayGames.OurUtils;
using UnityEngine;

namespace GooglePlayGames.Android
{
	internal class AndroidVideoClient : IVideoClient
	{
		private class OnCaptureOverlayStateListenerProxy : AndroidJavaProxy
		{
			private CaptureOverlayStateListener mListener;

			public OnCaptureOverlayStateListenerProxy(CaptureOverlayStateListener listener)
				: base("com/google/android/gms/games/VideosClient$OnCaptureOverlayStateListener")
			{
				mListener = listener;
			}

			public void onCaptureOverlayStateChanged(int overlayState)
			{
				Action action = () =>
				{
					CaptureOverlayStateListener captureOverlayStateListener = mListener;
					int num = overlayState;
					int num2 = num + -1;
					captureOverlayStateListener.OnCaptureOverlayStateChanged(((uint)num2 >= 4u) ? VideoCaptureOverlayState.Unknown : ((VideoCaptureOverlayState)num));
				};
				PlayGamesHelperObject.RunOnGameThread(action);
			}

			private static VideoCaptureOverlayState FromVideoCaptureOverlayState(int overlayState)
			{
				return ((uint)(overlayState + -1) >= 4u) ? VideoCaptureOverlayState.Unknown : ((VideoCaptureOverlayState)overlayState);
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass12_0<T1, T2>
		{
			public Action<T1, T2> toConvert;

			internal void ToOnGameThread__b__0(T1 val1, T2 val2)
			{
				__c__DisplayClass12_1<T1, T2> CS_8__locals4 = (__c__DisplayClass12_1<T1, T2>)FormatterServices.GetUninitializedObject(typeof(__c__DisplayClass12_1<T1, T2>));
				CS_8__locals4.CS_8__locals1 = this;
				CS_8__locals4.val1 = val1;
				CS_8__locals4.val2 = val2;
				Action action = () =>
				{
					__Rewind.Note("2 part(s) of this method were not recovered: SharedPassed value used as data (%866 Phi); SharedPassed value used as data (%871 Phi)");
					Action<T1, T2> action2 = CS_8__locals4.CS_8__locals1.toConvert;
					if (!typeof(T1).IsValueType)
					{
					}
					if (!typeof(T2).IsValueType)
					{
					}
					action2(__Rewind.Opaque<T1>("__sharedpassed()"), __Rewind.Opaque<T2>("__sharedpassed()"));
				};
				PlayGamesHelperObject.RunOnGameThread(action);
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass12_1<T1, T2>
		{
			public T1 val1;

			public T2 val2;

			public __c__DisplayClass12_0<T1, T2> CS_8__locals1;

			internal void ToOnGameThread__b__1()
			{
				__Rewind.Note("2 part(s) of this method were not recovered: SharedPassed value used as data (%866 Phi); SharedPassed value used as data (%871 Phi)");
				Action<T1, T2> action = CS_8__locals1.toConvert;
				if (!typeof(T1).IsValueType)
				{
				}
				if (!typeof(T2).IsValueType)
				{
				}
				action(__Rewind.Opaque<T1>("__sharedpassed()"), __Rewind.Opaque<T2>("__sharedpassed()"));
			}
		}

		private AndroidJavaObject mVideosClient;

		private bool mIsCaptureSupported;

		private OnCaptureOverlayStateListenerProxy mOnCaptureOverlayStateListenerProxy;

		public AndroidVideoClient(bool isCaptureSupported, AndroidJavaObject account)
		{
			long bits = 0L;
			mIsCaptureSupported = isCaptureSupported;
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.android.gms.games.Games");
			using (androidJavaClass)
			{
				androidJavaClass.CallStatic<AndroidJavaObject>("getVideosClient", new object[2]
				{
					AndroidHelperFragment.GetActivity(),
					account
				});
				mVideosClient = __Rewind.Reference<AndroidJavaObject>(bits);
			}
		}

		public void GetCaptureCapabilities(Action<ResponseStatus, VideoCapabilities> callback)
		{
			callback = ToOnGameThread(callback);
			mVideosClient.Call<AndroidJavaObject>("getCaptureCapabilities", Array.Empty<object>());
			Exception ex = null;
			Exception ex2 = ex;
			Exception ex4;
			try
			{
				Action<AndroidJavaObject> callback2 = (AndroidJavaObject videoCapabilities) =>
				{
					__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%493 Add)");
					long num = 0L;
					Action<ResponseStatus, VideoCapabilities> action = callback;
					VideoCapabilities arg = CreateVideoCapabilities(videoCapabilities);
					num = (num & 0xFFFFFFFFL) | 0x100000000L;
					action((ResponseStatus)__Rewind.Opaque<int>("__frame()"), arg);
				};
				AndroidTaskUtils.AddOnSuccessListener((AndroidJavaObject)(object)ex, callback2);
				Action<AndroidJavaObject> callback3 = (AndroidJavaObject exception) =>
				{
					__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%348 Add)");
					long num = 0L;
					Action<ResponseStatus, VideoCapabilities> action = callback;
					num = (num & 0xFFFFFFFFL) | -8589934592L;
					action((ResponseStatus)__Rewind.Opaque<int>("__frame()"), null);
				};
				AndroidTaskUtils.AddOnFailureListener((AndroidJavaObject)(object)ex2, callback3);
			}
			catch (Exception ex3)
			{
				ex = ex3;
				ex4 = ex3;
				goto IL_0077;
			}
			ex4 = null;
			goto IL_0077;
			IL_0077:
			((IDisposable)ex2)?.Dispose();
			if (ex4 == null)
			{
				return;
			}
			throw ex4;
		}

		public void ShowCaptureOverlay()
		{
			AndroidHelperFragment.ShowCaptureOverlayUI();
		}

		public void GetCaptureState(Action<ResponseStatus, VideoCaptureState> callback)
		{
			callback = ToOnGameThread(callback);
			mVideosClient.Call<AndroidJavaObject>("getCaptureState", Array.Empty<object>());
			Exception ex = null;
			Exception ex2 = ex;
			Exception ex4;
			try
			{
				Action<AndroidJavaObject> callback2 = (AndroidJavaObject captureState) =>
				{
					__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%493 Add)");
					long num = 0L;
					Action<ResponseStatus, VideoCaptureState> action = callback;
					VideoCaptureState arg = CreateVideoCaptureState(captureState);
					num = (num & 0xFFFFFFFFL) | 0x100000000L;
					action((ResponseStatus)__Rewind.Opaque<int>("__frame()"), arg);
				};
				AndroidTaskUtils.AddOnSuccessListener((AndroidJavaObject)(object)ex, callback2);
				Action<AndroidJavaObject> callback3 = (AndroidJavaObject exception) =>
				{
					__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%348 Add)");
					long num = 0L;
					Action<ResponseStatus, VideoCaptureState> action = callback;
					num = (num & 0xFFFFFFFFL) | -8589934592L;
					action((ResponseStatus)__Rewind.Opaque<int>("__frame()"), null);
				};
				AndroidTaskUtils.AddOnFailureListener((AndroidJavaObject)(object)ex2, callback3);
			}
			catch (Exception ex3)
			{
				ex = ex3;
				ex4 = ex3;
				goto IL_0077;
			}
			ex4 = null;
			goto IL_0077;
			IL_0077:
			((IDisposable)ex2)?.Dispose();
			if (ex4 == null)
			{
				return;
			}
			throw ex4;
		}

		public void IsCaptureAvailable(VideoCaptureMode captureMode, Action<ResponseStatus, bool> callback)
		{
			callback = ToOnGameThread(callback);
			AndroidJavaObject androidJavaObject = mVideosClient;
			androidJavaObject.Call<AndroidJavaObject>("isCaptureAvailable", new object[1] { captureMode switch
			{
				VideoCaptureMode.File => 0, 
				VideoCaptureMode.Stream => (int)captureMode, 
				_ => -1, 
			} });
			Exception ex = null;
			Exception ex2 = ex;
			Exception ex4;
			try
			{
				Action<bool> callback2 = (bool isCaptureAvailable) =>
				{
					__Rewind.Note("2 part(s) of this method were not recovered: Frame value used as data (%360 Add); Frame value used as data (%363 Add)");
					long num = 0L;
					Action<ResponseStatus, bool> action = callback;
					num = (num & 0xFFFFFFFFL) | 0x100000000L;
					num = (num & -256L) | (long)((isCaptureAvailable ? 1uL : 0uL) & 0xFFuL);
					action((ResponseStatus)__Rewind.Opaque<int>("__frame()"), __Rewind.Opaque<byte>("__frame()") != 0);
				};
				AndroidTaskUtils.AddOnSuccessListener((AndroidJavaObject)(object)ex, callback2);
				Action<AndroidJavaObject> callback3 = (AndroidJavaObject exception) =>
				{
					__Rewind.Note("2 part(s) of this method were not recovered: Frame value used as data (%354 Add); Frame value used as data (%357 Add)");
					long num = 0L;
					Action<ResponseStatus, bool> action = callback;
					num = (num & 0xFFFFFFFFL) | -8589934592L;
					num &= -256L;
					action((ResponseStatus)__Rewind.Opaque<int>("__frame()"), __Rewind.Opaque<byte>("__frame()") != 0);
				};
				AndroidTaskUtils.AddOnFailureListener((AndroidJavaObject)(object)ex2, callback3);
			}
			catch (Exception ex3)
			{
				ex = ex3;
				ex4 = ex3;
				goto IL_00aa;
			}
			ex4 = null;
			goto IL_00aa;
			IL_00aa:
			((IDisposable)ex2)?.Dispose();
			if (ex4 == null)
			{
				return;
			}
			throw ex4;
		}

		public bool IsCaptureSupported()
		{
			return mIsCaptureSupported;
		}

		public void RegisterCaptureOverlayStateChangedListener(CaptureOverlayStateListener listener)
		{
			long num = 0L;
			if (mOnCaptureOverlayStateListenerProxy != null)
			{
				UnregisterCaptureOverlayStateChangedListener();
			}
			OnCaptureOverlayStateListenerProxy onCaptureOverlayStateListenerProxy = new OnCaptureOverlayStateListenerProxy(listener);
			mOnCaptureOverlayStateListenerProxy = onCaptureOverlayStateListenerProxy;
			AndroidJavaObject androidJavaObject = mVideosClient;
			androidJavaObject.Call<AndroidJavaObject>("registerOnCaptureOverlayStateChangedListener", new object[1] { mOnCaptureOverlayStateListenerProxy });
			if (num != 0L)
			{
				__Rewind.Reference<IDisposable>(num).Dispose();
			}
		}

		public void UnregisterCaptureOverlayStateChangedListener()
		{
			long num = 0L;
			if (mOnCaptureOverlayStateListenerProxy != null)
			{
				AndroidJavaObject androidJavaObject = mVideosClient;
				androidJavaObject.Call<AndroidJavaObject>("unregisterOnCaptureOverlayStateChangedListener", new object[1] { mOnCaptureOverlayStateListenerProxy });
				if (num != 0L)
				{
					__Rewind.Reference<IDisposable>(num).Dispose();
				}
				mOnCaptureOverlayStateListenerProxy = null;
			}
		}

		private static Action<T1, T2> ToOnGameThread<T1, T2>(Action<T1, T2> toConvert)
		{
			__c__DisplayClass12_0<T1, T2> CS_8__locals4 = new __c__DisplayClass12_0<T1, T2>();
			CS_8__locals4.toConvert = toConvert;
			return (T1 val1, T2 val2) =>
			{
				__c__DisplayClass12_1<T1, T2> CS_8__locals7 = (__c__DisplayClass12_1<T1, T2>)FormatterServices.GetUninitializedObject(typeof(__c__DisplayClass12_1<T1, T2>));
				CS_8__locals7.CS_8__locals1 = CS_8__locals4;
				CS_8__locals7.val1 = val1;
				CS_8__locals7.val2 = val2;
				Action action = () =>
				{
					__Rewind.Note("2 part(s) of this method were not recovered: SharedPassed value used as data (%866 Phi); SharedPassed value used as data (%871 Phi)");
					Action<T1, T2> action2 = CS_8__locals7.CS_8__locals1.toConvert;
					if (!typeof(T1).IsValueType)
					{
					}
					if (!typeof(T2).IsValueType)
					{
					}
					action2(__Rewind.Opaque<T1>("__sharedpassed()"), __Rewind.Opaque<T2>("__sharedpassed()"));
				};
				PlayGamesHelperObject.RunOnGameThread(action);
			};
		}

		private static VideoQualityLevel FromVideoQualityLevel(int captureQualityJava)
		{
			return ((uint)captureQualityJava >= 4u) ? VideoQualityLevel.Unknown : ((VideoQualityLevel)captureQualityJava);
		}

		private static VideoCaptureMode FromVideoCaptureMode(int captureMode)
		{
			return captureMode switch
			{
				0 => VideoCaptureMode.File, 
				1 => (VideoCaptureMode)captureMode, 
				_ => VideoCaptureMode.Unknown, 
			};
		}

		private static int ToVideoCaptureMode(VideoCaptureMode captureMode)
		{
			return captureMode switch
			{
				VideoCaptureMode.File => 0, 
				VideoCaptureMode.Stream => (int)captureMode, 
				_ => -1, 
			};
		}

		private static VideoCaptureState CreateVideoCaptureState(AndroidJavaObject videoCaptureState)
		{
			byte isCapturing = 0;
			int num = 0;
			int num2 = 0;
			byte isOverlayVisible = 0;
			byte isPaused = 0;
			videoCaptureState.Call<bool>("isCapturing", Array.Empty<object>());
			videoCaptureState.Call<int>("getCaptureMode", Array.Empty<object>());
			videoCaptureState.Call<int>("getCaptureQuality", Array.Empty<object>());
			videoCaptureState.Call<bool>("isOverlayVisible", Array.Empty<object>());
			videoCaptureState.Call<bool>("isPaused", Array.Empty<object>());
			return new VideoCaptureState(isCapturing != 0, num switch
			{
				0 => VideoCaptureMode.File, 
				1 => (VideoCaptureMode)num, 
				_ => VideoCaptureMode.Unknown, 
			}, ((uint)num2 >= 4u) ? VideoQualityLevel.Unknown : ((VideoQualityLevel)num2), isOverlayVisible != 0, isPaused != 0);
		}

		private static VideoCapabilities CreateVideoCapabilities(AndroidJavaObject videoCapabilities)
		{
			long num = 0L;
			videoCapabilities.Call<bool>("isCameraSupported", Array.Empty<object>());
			byte b = (byte)num;
			videoCapabilities.Call<bool>("isMicSupported", Array.Empty<object>());
			byte b2 = (byte)num;
			videoCapabilities.Call<bool>("isWriteStorageSupported", Array.Empty<object>());
			byte b3 = (byte)num;
			videoCapabilities.Call<bool[]>("getSupportedCaptureModes", Array.Empty<object>());
			videoCapabilities.Call<bool[]>("getSupportedQualityLevels", Array.Empty<object>());
			return new VideoCapabilities(b != 0, b2 != 0, b3 != 0, __Rewind.Reference<bool[]>(num), __Rewind.Reference<bool[]>(num));
		}
	}
}
