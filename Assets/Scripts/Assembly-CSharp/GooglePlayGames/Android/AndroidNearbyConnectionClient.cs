using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.Nearby;
using GooglePlayGames.OurUtils;
using UnityEngine;

namespace GooglePlayGames.Android
{
	public class AndroidNearbyConnectionClient : INearbyConnectionClient
	{
		private class AdvertisingConnectionLifecycleCallbackProxy : AndroidJavaProxy
		{
			private Action<AdvertisingResult> mResultCallback;

			private Action<ConnectionRequest> mConnectionRequestCallback;

			private AndroidNearbyConnectionClient mClient;

			private string mLocalEndpointName;

			public AdvertisingConnectionLifecycleCallbackProxy(Action<AdvertisingResult> resultCallback, Action<ConnectionRequest> connectionRequestCallback, AndroidNearbyConnectionClient client)
				: base("com/google/games/bridge/ConnectionLifecycleCallbackProxy$Callback")
			{
				mResultCallback = resultCallback;
				mConnectionRequestCallback = connectionRequestCallback;
				mClient = client;
			}

			public void onConnectionInitiated(string endpointId, AndroidJavaObject connectionInfo)
			{
				ConnectionRequest connectionRequest = default;
				connectionInfo.Call<string>("getEndpointName", Array.Empty<object>());
				mLocalEndpointName = connectionRequest.RemoteEndpoint.EndpointId;
				Action<ConnectionRequest> action = mConnectionRequestCallback;
				string remoteEndpointName = mLocalEndpointName;
				string serviceId = ServiceId;
				byte[] payload = new byte[0];
				connectionRequest = new ConnectionRequest(endpointId, remoteEndpointName, serviceId, payload);
				action(connectionRequest);
			}

			public void onConnectionResult(string endpointId, AndroidJavaObject connectionResolution)
			{
				//IL_00fe: Expected I8, but got I
				__Rewind.Note("3 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on; a reference stored over the fields of a struct; Frame value used as data (%3703 Add)");
				AdvertisingResult advertisingResult = default;
				int num = 0;
				AdvertisingResult obj = default;
				connectionResolution.Call<AndroidJavaObject>("getStatus", Array.Empty<object>());
				ResponseStatus status = advertisingResult.Status;
				long num2 = (uint)status;
				Exception ex2;
				int num3;
				try
				{
					__Rewind.Opaque<AndroidJavaObject>("__receiver(conv.u8(conv.u4(t28)))").Call<int>("getStatusCode", Array.Empty<object>());
				}
				catch (Exception ex)
				{
					ex2 = ex;
					num3 = 0;
					goto IL_0073;
				}
				ex2 = null;
				num3 = num;
				goto IL_0073;
				IL_0073:
				if (num2 != 0L)
				{
					__Rewind.Reference<IDisposable>(num2).Dispose();
				}
				if (ex2 == null)
				{
					Action<AdvertisingResult> action = mResultCallback;
					string localEndpointName = mLocalEndpointName;
					AdvertisingResult advertisingResult2 = new AdvertisingResult(num3 switch
					{
						8001 => ResponseStatus.NotAuthorized, 
						0 => ResponseStatus.Success, 
						_ => ResponseStatus.InternalError, 
					}, localEndpointName != null ? localEndpointName : string.Empty);
					action(advertisingResult2);
					return;
				}
				throw ex2;
			}

			public void onDisconnected(string endpointId)
			{
				mClient.mAdvertisingMessageListener?.OnRemoteEndpointDisconnected(endpointId);
			}
		}

		private class PayloadCallback : AndroidJavaProxy
		{
			private IMessageListener mListener;

			public PayloadCallback(IMessageListener listener)
				: base("com/google/games/bridge/PayloadCallbackProxy$Callback")
			{
				mListener = listener;
			}

			public void onPayloadReceived(string endpointId, AndroidJavaObject payload)
			{
				long num = 0L;
				long bits = 0L;
				payload.Call<int>("getType", Array.Empty<object>());
				if ((int)((ulong)num >> 32) == 1)
				{
					IMessageListener messageListener = mListener;
					payload.Call<byte[]>("asBytes", Array.Empty<object>());
					messageListener.OnMessageReceived(endpointId, __Rewind.Reference<byte[]>(bits), isReliableMessage: true);
				}
			}
		}

		private class DiscoveringConnectionLifecycleCallback : AndroidJavaProxy
		{
			private Action<ConnectionResponse> mResponseCallback;

			private IMessageListener mListener;

			private AndroidJavaObject mClient;

			public DiscoveringConnectionLifecycleCallback(Action<ConnectionResponse> responseCallback, IMessageListener listener, AndroidJavaObject client)
				: base("com/google/games/bridge/ConnectionLifecycleCallbackProxy$Callback")
			{
				mResponseCallback = responseCallback;
				mListener = listener;
				mClient = client;
			}

			public void onConnectionInitiated(string endpointId, AndroidJavaObject connectionInfo)
			{
				long num = 0L;
				object[] array = new object[1];
				IMessageListener listener = mListener;
				PayloadCallback payloadCallback = new PayloadCallback(listener);
				array[0] = payloadCallback;
				AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.google.games.bridge.PayloadCallbackProxy", array);
				AndroidJavaObject androidJavaObject2 = mClient;
				using AndroidJavaObject androidJavaObject3 = androidJavaObject;
				androidJavaObject2.Call<AndroidJavaObject>("acceptConnection", new object[2] { endpointId, androidJavaObject3 });
				if (num != 0L)
				{
					__Rewind.Reference<IDisposable>(num).Dispose();
				}
			}

			public void onConnectionResult(string endpointId, AndroidJavaObject connectionResolution)
			{
				//IL_0113: Expected VT, but got I8
				__Rewind.Note("4 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on; Frame value used as data (%4432 Add); Frame value used as data (%3 Add); Frame value used as data (%5685 Add)");
				ConnectionResponse connectionResponse = default;
				int num = 0;
				connectionResolution.Call<AndroidJavaObject>("getStatus", Array.Empty<object>());
				long localClientId = connectionResponse.LocalClientId;
				long num2 = localClientId;
				Exception ex2;
				int num3;
				try
				{
					__Rewind.Opaque<AndroidJavaObject>("__receiver(t51)").Call<int>("getStatusCode", Array.Empty<object>());
				}
				catch (Exception ex)
				{
					ex2 = ex;
					num3 = 0;
					goto IL_0065;
				}
				ex2 = null;
				num3 = num;
				goto IL_0065;
				IL_0065:
				if (num2 != 0L)
				{
					__Rewind.Reference<IDisposable>(num2).Dispose();
				}
				if (ex2 == null)
				{
					Action<ConnectionResponse> action = mResponseCallback;
					switch (num3)
					{
					case 8002:
						connectionResponse = ConnectionResponse.AlreadyConnected(NearbyClientId, endpointId);
						break;
					case 0:
					{
						byte[] payload = new byte[0];
						connectionResponse = ConnectionResponse.Accepted(NearbyClientId, endpointId, payload);
						break;
					}
					default:
						connectionResponse = ConnectionResponse.Rejected(NearbyClientId, endpointId);
						break;
					}
					action(connectionResponse);
					return;
				}
				throw ex2;
			}

			public void onDisconnected(string endpointId)
			{
				IMessageListener messageListener = mListener;
				messageListener.OnRemoteEndpointDisconnected(endpointId);
			}
		}

		private class EndpointDiscoveryCallback : AndroidJavaProxy
		{
			private IDiscoveryListener mListener;

			public EndpointDiscoveryCallback(IDiscoveryListener listener)
				: base("com/google/games/bridge/EndpointDiscoveryCallbackProxy$Callback")
			{
				mListener = listener;
			}

			public void onEndpointFound(string endpointId, AndroidJavaObject endpointInfo)
			{
				IDiscoveryListener discoveryListener = mListener;
				EndpointDetails discoveredEndpoint = CreateEndPointDetails(endpointId, endpointInfo);
				discoveryListener.OnEndpointFound(discoveredEndpoint);
			}

			public void onEndpointLost(string endpointId)
			{
				IDiscoveryListener discoveryListener = mListener;
				discoveryListener.OnEndpointLost(endpointId);
			}

			private EndpointDetails CreateEndPointDetails(string endpointId, AndroidJavaObject endpointInfo)
			{
				long bits = 0L;
				endpointInfo.Call<string>("getEndpointName", Array.Empty<object>());
				endpointInfo.Call<string>("getServiceId", Array.Empty<object>());
				return new EndpointDetails(endpointId, __Rewind.Reference<string>(bits), __Rewind.Reference<string>(bits));
			}
		}

		private class OnGameThreadMessageListener : IMessageListener
		{
			private readonly IMessageListener mListener;

			public OnGameThreadMessageListener(IMessageListener listener)
			{
				long bits = 0L;
				Misc.CheckNotNull(listener);
				mListener = __Rewind.Reference<IMessageListener>(bits);
			}

			public void OnMessageReceived(string remoteEndpointId, byte[] data, bool isReliableMessage)
			{
				Action action = () =>
				{
					IMessageListener messageListener = mListener;
					messageListener.OnMessageReceived(remoteEndpointId, data, isReliableMessage);
				};
				PlayGamesHelperObject.RunOnGameThread(action);
			}

			public void OnRemoteEndpointDisconnected(string remoteEndpointId)
			{
				Action action = () =>
				{
					IMessageListener messageListener = mListener;
					messageListener.OnRemoteEndpointDisconnected(remoteEndpointId);
				};
				PlayGamesHelperObject.RunOnGameThread(action);
			}
		}

		private class OnGameThreadDiscoveryListener : IDiscoveryListener
		{
			private readonly IDiscoveryListener mListener;

			public OnGameThreadDiscoveryListener(IDiscoveryListener listener)
			{
				mListener = listener;
			}

			public void OnEndpointFound(EndpointDetails discoveredEndpoint)
			{
				Action action = () =>
				{
					IDiscoveryListener discoveryListener = mListener;
					EndpointDetails discoveredEndpoint2 = discoveredEndpoint;
					discoveryListener.OnEndpointFound(discoveredEndpoint2);
				};
				PlayGamesHelperObject.RunOnGameThread(action);
			}

			public void OnEndpointLost(string lostEndpointId)
			{
				Action action = () =>
				{
					IDiscoveryListener discoveryListener = mListener;
					discoveryListener.OnEndpointLost(lostEndpointId);
				};
				PlayGamesHelperObject.RunOnGameThread(action);
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass31_0<T>
		{
			public Action<T> toConvert;

			internal void ToOnGameThread__b__0(T val)
			{
				__c__DisplayClass31_1<T> CS_8__locals3 = (__c__DisplayClass31_1<T>)FormatterServices.GetUninitializedObject(typeof(__c__DisplayClass31_1<T>));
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
		private sealed class __c__DisplayClass31_1<T>
		{
			public T val;

			public __c__DisplayClass31_0<T> CS_8__locals1;

			internal void ToOnGameThread__b__1()
			{
				__Rewind.Note("1 part(s) of this method were not recovered: SharedPassed value used as data (%539 Phi)");
				Action<T> action = CS_8__locals1.toConvert;
				if (!typeof(T).IsValueType)
				{
				}
				action(__Rewind.Opaque<T>("__sharedpassed()"));
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass32_0<T1, T2>
		{
			public Action<T1, T2> toConvert;

			internal void ToOnGameThread__b__0(T1 val1, T2 val2)
			{
				__c__DisplayClass32_1<T1, T2> CS_8__locals4 = (__c__DisplayClass32_1<T1, T2>)FormatterServices.GetUninitializedObject(typeof(__c__DisplayClass32_1<T1, T2>));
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
		private sealed class __c__DisplayClass32_1<T1, T2>
		{
			public T1 val1;

			public T2 val2;

			public __c__DisplayClass32_0<T1, T2> CS_8__locals1;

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

		private AndroidJavaObject mClient;

		private static readonly long NearbyClientId = 0L;

		private static readonly int ApplicationInfoFlags = 128;

		private static readonly string ServiceId = ReadServiceId();

		protected IMessageListener mAdvertisingMessageListener;

		public AndroidNearbyConnectionClient()
		{
			long bits = 0L;
			PlayGamesHelperObject.CreateObject();
			NearbyHelperObject.CreateObject(this);
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.android.gms.nearby.Nearby");
			using (androidJavaClass)
			{
				androidJavaClass.CallStatic<AndroidJavaObject>("getConnectionsClient", new object[1] { AndroidHelperFragment.GetActivity() });
				mClient = __Rewind.Reference<AndroidJavaObject>(bits);
			}
		}

		public int MaxUnreliableMessagePayloadLength()
		{
			return 1168;
		}

		public int MaxReliableMessagePayloadLength()
		{
			return 4096;
		}

		public void SendReliable(List<string> recipientEndpointIds, byte[] payload)
		{
			InternalSend(recipientEndpointIds, payload);
		}

		public void SendUnreliable(List<string> recipientEndpointIds, byte[] payload)
		{
			InternalSend(recipientEndpointIds, payload);
		}

		private void InternalSend(List<string> recipientEndpointIds, byte[] payload)
		{
			Exception ex = null;
			long num = 0L;
			Misc.CheckNotNull(recipientEndpointIds);
			Misc.CheckNotNull(payload);
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.android.gms.nearby.connection.Payload");
			AndroidJavaClass androidJavaClass2 = androidJavaClass;
			Exception ex2 = null;
			try
			{
				androidJavaClass.CallStatic<AndroidJavaObject>("fromBytes", new object[1] { payload });
				AndroidJavaObject androidJavaObject = mClient;
				Exception ex3 = ex;
				ex = null;
				Exception ex5;
				try
				{
					androidJavaObject.Call<AndroidJavaObject>("sendPayload", new object[2]
					{
						AndroidJavaConverter.ToJavaStringList(recipientEndpointIds),
						ex3
					});
					if (num != 0L)
					{
						__Rewind.Reference<IDisposable>(num).Dispose();
					}
				}
				catch (Exception ex4)
				{
					ex = ex4;
					ex5 = ex4;
					goto IL_00bc;
				}
				ex5 = null;
				goto IL_00bc;
				IL_00bc:
				((IDisposable)ex3)?.Dispose();
				if (ex5 != null)
				{
					throw ex5;
				}
			}
			catch (Exception ex6)
			{
				ex2 = ex6;
			}
			((IDisposable)androidJavaClass2)?.Dispose();
			if (ex2 == null)
			{
				return;
			}
			throw ex2;
		}

		public void StartAdvertising(string name, List<string> appIdentifiers, TimeSpan? advertisingDuration, Action<AdvertisingResult> resultCallback, Action<ConnectionRequest> connectionRequestCallback)
		{
			Exception ex = null;
			TimeSpan? advertisingDuration2 = advertisingDuration;
			Misc.CheckNotNull(resultCallback, "resultCallback");
			Misc.CheckNotNull(connectionRequestCallback, "connectionRequestCallback");
			if (advertisingDuration2.HasValue && advertisingDuration2.Value.TotalMilliseconds < 0.0)
			{
				InvalidOperationException ex2 = new InvalidOperationException("advertisingDuration must be positive");
				throw ex2;
			}
			Action<ConnectionRequest> connectionRequestCallback2 = ToOnGameThread(connectionRequestCallback);
			Action<AdvertisingResult> resultCallback2 = ToOnGameThread(resultCallback);
			AdvertisingConnectionLifecycleCallbackProxy advertisingConnectionLifecycleCallbackProxy = new AdvertisingConnectionLifecycleCallbackProxy(resultCallback2, connectionRequestCallback2, this);
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.google.games.bridge.ConnectionLifecycleCallbackProxy", advertisingConnectionLifecycleCallbackProxy);
			AndroidJavaObject androidJavaObject2 = androidJavaObject;
			ex = null;
			try
			{
				AndroidJavaObject androidJavaObject3 = CreateAdvertisingOptions();
				AndroidJavaObject androidJavaObject4 = mClient;
				AndroidJavaObject androidJavaObject5 = androidJavaObject3;
				Exception ex3 = null;
				try
				{
					androidJavaObject4.Call<AndroidJavaObject>("startAdvertising", new object[4] { name, ServiceId, androidJavaObject2, androidJavaObject5 });
					Exception ex4 = null;
					Exception ex5 = ex4;
					Exception ex7;
					try
					{
						Action<AndroidJavaObject> callback = (AndroidJavaObject v) =>
						{
							TimeSpan? span = advertisingDuration2;
							NearbyHelperObject.StartAdvertisingTimer(span);
						};
						AndroidTaskUtils.AddOnSuccessListener((AndroidJavaObject)(object)ex4, callback);
					}
					catch (Exception ex6)
					{
						ex4 = ex6;
						ex7 = ex6;
						goto IL_0149;
					}
					ex7 = null;
					goto IL_0149;
					IL_0149:
					((IDisposable)ex5)?.Dispose();
					if (ex7 != null)
					{
						throw ex7;
					}
				}
				catch (Exception ex8)
				{
					ex3 = ex8;
				}
				((IDisposable)androidJavaObject5)?.Dispose();
				if (ex3 != null)
				{
					throw ex3;
				}
			}
			catch (Exception ex9)
			{
				ex = ex9;
			}
			((IDisposable)androidJavaObject2)?.Dispose();
			if (ex == null)
			{
				return;
			}
			throw ex;
		}

		private AndroidJavaObject CreateAdvertisingOptions()
		{
			__Rewind.Note("2 part(s) of this method were not recovered: Frame value used as data (%3097 Add); load: address without a typed base");
			long num = 0L;
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.android.gms.nearby.connection.Strategy");
			androidJavaClass.GetStatic<AndroidJavaObject>("P2P_CLUSTER");
			Exception ex = null;
			Exception ex2 = ex;
			long bits;
			try
			{
				object[] args = Array.Empty<object>();
				AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.google.android.gms.nearby.connection.AdvertisingOptions$Builder", args);
				AndroidJavaObject androidJavaObject2 = androidJavaObject;
				Exception ex3 = null;
				long num2 = __Rewind.Opaque<long>("__frame()");
				long num4;
				try
				{
					androidJavaObject.Call<AndroidJavaObject>("setStrategy", new object[1] { ex2 });
					Exception ex4 = null;
					Exception ex5 = ex4;
					Exception ex7;
					long num3;
					try
					{
						androidJavaObject2.Call<AndroidJavaObject>("build", Array.Empty<object>());
					}
					catch (Exception ex6)
					{
						ex4 = ex6;
						ex7 = ex6;
						num3 = 0L;
						goto IL_00ba;
					}
					ex7 = null;
					num3 = num;
					goto IL_00ba;
					IL_00ba:
					((IDisposable)ex5)?.Dispose();
					if (ex7 != null)
					{
						throw ex7;
					}
					num4 = num3;
				}
				catch (Exception ex8)
				{
					ex3 = ex8;
					num4 = 0L;
				}
				long num5 = __Rewind.Opaque<long>("__load8(local123)");
				if (num5 != 0L)
				{
					__Rewind.Reference<IDisposable>(num5).Dispose();
				}
				if (ex3 != null)
				{
					throw ex3;
				}
				bits = num4;
			}
			catch (Exception ex9)
			{
				ex = ex9;
				bits = 0L;
			}
			((IDisposable)ex2)?.Dispose();
			if (ex == null)
			{
				return __Rewind.Reference<AndroidJavaObject>(bits);
			}
			throw ex;
		}

		public void StopAdvertising()
		{
			mClient.Call("stopAdvertising");
			mAdvertisingMessageListener = null;
		}

		public void SendConnectionRequest(string name, string remoteEndpointId, byte[] payload, Action<ConnectionResponse> responseCallback, IMessageListener listener)
		{
			long num = 0L;
			Misc.CheckNotNull(listener, "listener");
			OnGameThreadMessageListener listener2 = new OnGameThreadMessageListener(listener);
			AndroidJavaObject client = mClient;
			DiscoveringConnectionLifecycleCallback discoveringConnectionLifecycleCallback = new DiscoveringConnectionLifecycleCallback(responseCallback, listener2, client);
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.google.games.bridge.ConnectionLifecycleCallbackProxy", discoveringConnectionLifecycleCallback);
			AndroidJavaObject androidJavaObject2 = mClient;
			using AndroidJavaObject androidJavaObject3 = androidJavaObject;
			androidJavaObject2.Call<AndroidJavaObject>("requestConnection", new object[3] { name, remoteEndpointId, androidJavaObject3 });
			if (num != 0L)
			{
				__Rewind.Reference<IDisposable>(num).Dispose();
			}
		}

		public void AcceptConnectionRequest(string remoteEndpointId, byte[] payload, IMessageListener listener)
		{
			long num = 0L;
			Misc.CheckNotNull(listener, "listener");
			OnGameThreadMessageListener onGameThreadMessageListener = new OnGameThreadMessageListener(listener);
			mAdvertisingMessageListener = onGameThreadMessageListener;
			object[] array = new object[1];
			PayloadCallback payloadCallback = new PayloadCallback(listener);
			array[0] = payloadCallback;
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.google.games.bridge.PayloadCallbackProxy", array);
			AndroidJavaObject androidJavaObject2 = mClient;
			using AndroidJavaObject androidJavaObject3 = androidJavaObject;
			androidJavaObject2.Call<AndroidJavaObject>("acceptConnection", new object[2] { remoteEndpointId, androidJavaObject3 });
			if (num != 0L)
			{
				__Rewind.Reference<IDisposable>(num).Dispose();
			}
		}

		public void StartDiscovery(string serviceId, TimeSpan? advertisingDuration, IDiscoveryListener listener)
		{
			Exception ex = null;
			TimeSpan? advertisingDuration2 = advertisingDuration;
			Misc.CheckNotNull(serviceId, "serviceId");
			Misc.CheckNotNull(listener, "listener");
			OnGameThreadDiscoveryListener listener2 = new OnGameThreadDiscoveryListener(listener);
			if (advertisingDuration2.HasValue && advertisingDuration2.Value.TotalMilliseconds < 0.0)
			{
				InvalidOperationException ex2 = new InvalidOperationException("advertisingDuration must be positive");
				throw ex2;
			}
			object[] array = new object[1];
			EndpointDiscoveryCallback endpointDiscoveryCallback = new EndpointDiscoveryCallback(listener2);
			array[0] = endpointDiscoveryCallback;
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.google.games.bridge.EndpointDiscoveryCallbackProxy", array);
			AndroidJavaObject androidJavaObject2 = androidJavaObject;
			ex = null;
			try
			{
				AndroidJavaObject androidJavaObject3 = CreateDiscoveryOptions();
				AndroidJavaObject androidJavaObject4 = mClient;
				AndroidJavaObject androidJavaObject5 = androidJavaObject3;
				Exception ex3 = null;
				try
				{
					androidJavaObject4.Call<AndroidJavaObject>("startDiscovery", new object[3] { serviceId, androidJavaObject2, androidJavaObject5 });
					Exception ex4 = null;
					Exception ex5 = ex4;
					Exception ex7;
					try
					{
						Action<AndroidJavaObject> callback = (AndroidJavaObject v) =>
						{
							TimeSpan? span = advertisingDuration2;
							NearbyHelperObject.StartDiscoveryTimer(span);
						};
						AndroidTaskUtils.AddOnSuccessListener((AndroidJavaObject)(object)ex4, callback);
					}
					catch (Exception ex6)
					{
						ex4 = ex6;
						ex7 = ex6;
						goto IL_012d;
					}
					ex7 = null;
					goto IL_012d;
					IL_012d:
					((IDisposable)ex5)?.Dispose();
					if (ex7 != null)
					{
						throw ex7;
					}
				}
				catch (Exception ex8)
				{
					ex3 = ex8;
				}
				((IDisposable)androidJavaObject5)?.Dispose();
				if (ex3 != null)
				{
					throw ex3;
				}
			}
			catch (Exception ex9)
			{
				ex = ex9;
			}
			((IDisposable)androidJavaObject2)?.Dispose();
			if (ex == null)
			{
				return;
			}
			throw ex;
		}

		private AndroidJavaObject CreateDiscoveryOptions()
		{
			__Rewind.Note("2 part(s) of this method were not recovered: Frame value used as data (%3097 Add); load: address without a typed base");
			long num = 0L;
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.android.gms.nearby.connection.Strategy");
			androidJavaClass.GetStatic<AndroidJavaObject>("P2P_CLUSTER");
			Exception ex = null;
			Exception ex2 = ex;
			long bits;
			try
			{
				object[] args = Array.Empty<object>();
				AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.google.android.gms.nearby.connection.DiscoveryOptions$Builder", args);
				AndroidJavaObject androidJavaObject2 = androidJavaObject;
				Exception ex3 = null;
				long num2 = __Rewind.Opaque<long>("__frame()");
				long num4;
				try
				{
					androidJavaObject.Call<AndroidJavaObject>("setStrategy", new object[1] { ex2 });
					Exception ex4 = null;
					Exception ex5 = ex4;
					Exception ex7;
					long num3;
					try
					{
						androidJavaObject2.Call<AndroidJavaObject>("build", Array.Empty<object>());
					}
					catch (Exception ex6)
					{
						ex4 = ex6;
						ex7 = ex6;
						num3 = 0L;
						goto IL_00ba;
					}
					ex7 = null;
					num3 = num;
					goto IL_00ba;
					IL_00ba:
					((IDisposable)ex5)?.Dispose();
					if (ex7 != null)
					{
						throw ex7;
					}
					num4 = num3;
				}
				catch (Exception ex8)
				{
					ex3 = ex8;
					num4 = 0L;
				}
				long num5 = __Rewind.Opaque<long>("__load8(local123)");
				if (num5 != 0L)
				{
					__Rewind.Reference<IDisposable>(num5).Dispose();
				}
				if (ex3 != null)
				{
					throw ex3;
				}
				bits = num4;
			}
			catch (Exception ex9)
			{
				ex = ex9;
				bits = 0L;
			}
			((IDisposable)ex2)?.Dispose();
			if (ex == null)
			{
				return __Rewind.Reference<AndroidJavaObject>(bits);
			}
			throw ex;
		}

		public void StopDiscovery(string serviceId)
		{
			mClient.Call("stopDiscovery");
		}

		public void RejectConnectionRequest(string requestingEndpointId)
		{
			long num = 0L;
			Misc.CheckNotNull(requestingEndpointId, "requestingEndpointId");
			AndroidJavaObject androidJavaObject = mClient;
			androidJavaObject.Call<AndroidJavaObject>("rejectConnection", new object[1] { requestingEndpointId });
			if (num != 0L)
			{
				__Rewind.Reference<IDisposable>(num).Dispose();
			}
		}

		public void DisconnectFromEndpoint(string remoteEndpointId)
		{
			AndroidJavaObject androidJavaObject = mClient;
			androidJavaObject.Call("disconnectFromEndpoint", remoteEndpointId);
		}

		public void StopAllConnections()
		{
			mClient.Call("stopAllEndpoints");
			mAdvertisingMessageListener = null;
		}

		public string GetAppBundleId()
		{
			long num = 0L;
			AndroidJavaObject activity = AndroidHelperFragment.GetActivity();
			long bits;
			using (activity)
			{
				activity.Call<string>("getPackageName", Array.Empty<object>());
				bits = num;
			}
			return __Rewind.Reference<string>(bits);
		}

		public string GetServiceId()
		{
			return ServiceId;
		}

		private static string ReadServiceId()
		{
			__Rewind.Note("3 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on");
			long num = 0L;
			AndroidJavaObject activity = AndroidHelperFragment.GetActivity();
			AndroidJavaObject androidJavaObject = activity;
			Exception ex = null;
			long bits;
			try
			{
				activity.Call<string>("getPackageName", Array.Empty<object>());
				androidJavaObject.Call<AndroidJavaObject>("getPackageManager", Array.Empty<object>());
				Exception ex2 = null;
				Exception ex3 = ex2;
				long num5;
				try
				{
					object[] array = new object[2] { ex2, null };
					int applicationInfoFlags = ApplicationInfoFlags;
					array[1] = applicationInfoFlags;
					__Rewind.Opaque<AndroidJavaObject>("__receiver(local166)").Call<AndroidJavaObject>("getApplicationInfo", array);
					Exception ex4 = null;
					Exception ex5 = ex4;
					long num4;
					try
					{
						__Rewind.Opaque<AndroidJavaObject>("__receiver(local170)").Get<AndroidJavaObject>("metaData");
						applicationInfoFlags = 0;
						Exception ex6 = null;
						long num2 = applicationInfoFlags;
						Exception ex8;
						long num3;
						try
						{
							object[] args = new object[1] { "com.google.android.gms.nearby.connection.SERVICE_ID" };
							__Rewind.Opaque<AndroidJavaObject>("__receiver(local169)").Call<string>("getString", args);
							GooglePlayGames.OurUtils.Logger.d("SystemId from Manifest: " + __Rewind.Reference<string>(num));
						}
						catch (Exception ex7)
						{
							ex6 = ex7;
							ex8 = ex7;
							num3 = 0L;
							goto IL_011a;
						}
						ex8 = null;
						num3 = num;
						goto IL_011a;
						IL_011a:
						if (num2 != 0L)
						{
							__Rewind.Reference<IDisposable>(num2).Dispose();
						}
						if (ex8 != null)
						{
							throw ex8;
						}
						num4 = num3;
					}
					catch (Exception ex9)
					{
						ex4 = ex9;
						num4 = 0L;
					}
					((IDisposable)ex5)?.Dispose();
					if (ex4 != null)
					{
						throw ex4;
					}
					num5 = num4;
				}
				catch (Exception ex10)
				{
					ex2 = ex10;
					num5 = 0L;
				}
				((IDisposable)ex3)?.Dispose();
				if (ex2 != null)
				{
					throw ex2;
				}
				bits = num5;
			}
			catch (Exception ex11)
			{
				ex = ex11;
				bits = 0L;
			}
			((IDisposable)androidJavaObject)?.Dispose();
			if (ex == null)
			{
				return __Rewind.Reference<string>(bits);
			}
			throw ex;
		}

		private static Action<T> ToOnGameThread<T>(Action<T> toConvert)
		{
			__c__DisplayClass31_0<T> CS_8__locals4 = new __c__DisplayClass31_0<T>();
			CS_8__locals4.toConvert = toConvert;
			return (T val) =>
			{
				__c__DisplayClass31_1<T> CS_8__locals6 = (__c__DisplayClass31_1<T>)FormatterServices.GetUninitializedObject(typeof(__c__DisplayClass31_1<T>));
				CS_8__locals6.CS_8__locals1 = CS_8__locals4;
				CS_8__locals6.val = val;
				Action action = () =>
				{
					__Rewind.Note("1 part(s) of this method were not recovered: SharedPassed value used as data (%539 Phi)");
					Action<T> action2 = CS_8__locals6.CS_8__locals1.toConvert;
					if (!typeof(T).IsValueType)
					{
					}
					action2(__Rewind.Opaque<T>("__sharedpassed()"));
				};
				PlayGamesHelperObject.RunOnGameThread(action);
			};
		}

		private static Action<T1, T2> ToOnGameThread<T1, T2>(Action<T1, T2> toConvert)
		{
			__c__DisplayClass32_0<T1, T2> CS_8__locals4 = new __c__DisplayClass32_0<T1, T2>();
			CS_8__locals4.toConvert = toConvert;
			return (T1 val1, T2 val2) =>
			{
				__c__DisplayClass32_1<T1, T2> CS_8__locals7 = (__c__DisplayClass32_1<T1, T2>)FormatterServices.GetUninitializedObject(typeof(__c__DisplayClass32_1<T1, T2>));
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
	}
}
