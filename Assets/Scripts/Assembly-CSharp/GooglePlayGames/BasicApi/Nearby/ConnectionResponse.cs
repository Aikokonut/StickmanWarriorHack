using GooglePlayGames.OurUtils;

namespace GooglePlayGames.BasicApi.Nearby
{
	public struct ConnectionResponse
	{
		public enum Status
		{
			Accepted,
			Rejected,
			ErrorInternal,
			ErrorNetworkNotConnected,
			ErrorEndpointNotConnected,
			ErrorAlreadyConnected
		}

		private static readonly byte[] EmptyPayload = new byte[0];

		private readonly long mLocalClientId;

		private readonly string mRemoteEndpointId;

		private readonly Status mResponseStatus;

		private readonly byte[] mPayload;

		public long LocalClientId => mLocalClientId;

		public string RemoteEndpointId => mRemoteEndpointId;

		public Status ResponseStatus => mResponseStatus;

		public byte[] Payload => mPayload;

		private ConnectionResponse(long localClientId, string remoteEndpointId, Status code, byte[] payload)
		{
			mLocalClientId = localClientId;
			mRemoteEndpointId = Misc.CheckNotNull(remoteEndpointId);
			mResponseStatus = code;
			mPayload = Misc.CheckNotNull(payload);
		}

		public static ConnectionResponse Rejected(long localClientId, string remoteEndpointId)
		{
			byte[] emptyPayload = EmptyPayload;
			return new ConnectionResponse(localClientId, remoteEndpointId, Status.Rejected, emptyPayload);
		}

		public static ConnectionResponse NetworkNotConnected(long localClientId, string remoteEndpointId)
		{
			byte[] emptyPayload = EmptyPayload;
			return new ConnectionResponse(localClientId, remoteEndpointId, Status.ErrorNetworkNotConnected, emptyPayload);
		}

		public static ConnectionResponse InternalError(long localClientId, string remoteEndpointId)
		{
			byte[] emptyPayload = EmptyPayload;
			return new ConnectionResponse(localClientId, remoteEndpointId, Status.ErrorInternal, emptyPayload);
		}

		public static ConnectionResponse EndpointNotConnected(long localClientId, string remoteEndpointId)
		{
			byte[] emptyPayload = EmptyPayload;
			return new ConnectionResponse(localClientId, remoteEndpointId, Status.ErrorEndpointNotConnected, emptyPayload);
		}

		public static ConnectionResponse Accepted(long localClientId, string remoteEndpointId, byte[] payload)
		{
			return new ConnectionResponse(localClientId, remoteEndpointId, Status.Accepted, payload);
		}

		public static ConnectionResponse AlreadyConnected(long localClientId, string remoteEndpointId)
		{
			byte[] emptyPayload = EmptyPayload;
			return new ConnectionResponse(localClientId, remoteEndpointId, Status.ErrorAlreadyConnected, emptyPayload);
		}
	}
}
