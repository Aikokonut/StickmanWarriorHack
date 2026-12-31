using System;
using System.Collections.Generic;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.BasicApi.Nearby
{
	public class DummyNearbyConnectionClient : INearbyConnectionClient
	{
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
			Logger.d("SendReliable called from dummy implementation");
		}

		public void SendUnreliable(List<string> recipientEndpointIds, byte[] payload)
		{
			Logger.d("SendUnreliable called from dummy implementation");
		}

		public void StartAdvertising(string name, List<string> appIdentifiers, TimeSpan? advertisingDuration, Action<AdvertisingResult> resultCallback, Action<ConnectionRequest> connectionRequestCallback)
		{
			Logger.d("StartAdvertising called from dummy implementation");
			if (resultCallback != null)
			{
				resultCallback(new AdvertisingResult(ResponseStatus.LicenseCheckFailed, string.Empty));
			}
		}

		public void StopAdvertising()
		{
			Logger.d("StopAvertising in dummy implementation called");
		}

		public void SendConnectionRequest(string name, string remoteEndpointId, byte[] payload, Action<ConnectionResponse> responseCallback, IMessageListener listener)
		{
			Logger.d("SendConnectionRequest called from dummy implementation");
			if (responseCallback != null)
			{
				ConnectionResponse obj = ConnectionResponse.Rejected(0L, string.Empty);
				responseCallback(obj);
			}
		}

		public void AcceptConnectionRequest(string remoteEndpointId, byte[] payload, IMessageListener listener)
		{
			Logger.d("AcceptConnectionRequest in dummy implementation called");
		}

		public void StartDiscovery(string serviceId, TimeSpan? advertisingTimeout, IDiscoveryListener listener)
		{
			Logger.d("StartDiscovery in dummy implementation called");
		}

		public void StopDiscovery(string serviceId)
		{
			Logger.d("StopDiscovery in dummy implementation called");
		}

		public void RejectConnectionRequest(string requestingEndpointId)
		{
			Logger.d("RejectConnectionRequest in dummy implementation called");
		}

		public void DisconnectFromEndpoint(string remoteEndpointId)
		{
			Logger.d("DisconnectFromEndpoint in dummy implementation called");
		}

		public void StopAllConnections()
		{
			Logger.d("StopAllConnections in dummy implementation called");
		}

		public string LocalEndpointId()
		{
			return string.Empty;
		}

		public string LocalDeviceId()
		{
			return "DummyDevice";
		}

		public string GetAppBundleId()
		{
			return "dummy.bundle.id";
		}

		public string GetServiceId()
		{
			return "dummy.service.id";
		}
	}
}
