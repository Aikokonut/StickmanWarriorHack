using System;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.BasicApi.Nearby
{
	public struct NearbyConnectionConfiguration
	{
		public const int MaxUnreliableMessagePayloadLength = 1168;

		public const int MaxReliableMessagePayloadLength = 4096;

		private readonly Action<InitializationStatus> mInitializationCallback;

		private readonly long mLocalClientId;

		public long LocalClientId => mLocalClientId;

		public Action<InitializationStatus> InitializationCallback => mInitializationCallback;

		public NearbyConnectionConfiguration(Action<InitializationStatus> callback, long localClientId)
		{
			long bits = 0L;
			Misc.CheckNotNull(callback);
			mInitializationCallback = __Rewind.Reference<Action<InitializationStatus>>(bits);
			mLocalClientId = localClientId;
		}
	}
}
