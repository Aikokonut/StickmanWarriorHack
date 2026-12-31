using GooglePlayGames.OurUtils;

namespace GooglePlayGames.BasicApi.Nearby
{
	public struct ConnectionRequest
	{
		private readonly EndpointDetails mRemoteEndpoint;

		private readonly byte[] mPayload;

		public EndpointDetails RemoteEndpoint => mRemoteEndpoint;

		public byte[] Payload => mPayload;

		public ConnectionRequest(string remoteEndpointId, string remoteEndpointName, string serviceId, byte[] payload)
		{
			long bits = 0L;
			Logger.d("Constructing ConnectionRequest");
			EndpointDetails endpointDetails = new EndpointDetails(remoteEndpointId, remoteEndpointName, serviceId);
			mRemoteEndpoint = endpointDetails;
			Misc.CheckNotNull(payload);
			mPayload = __Rewind.Reference<byte[]>(bits);
		}
	}
}
