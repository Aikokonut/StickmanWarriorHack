using GooglePlayGames.OurUtils;

namespace GooglePlayGames.BasicApi.Nearby
{
	public struct EndpointDetails
	{
		private readonly string mEndpointId;

		private readonly string mName;

		private readonly string mServiceId;

		public string EndpointId => mEndpointId;

		public string Name => mName;

		public string ServiceId => mServiceId;

		public EndpointDetails(string endpointId, string name, string serviceId)
		{
			long bits = 0L;
			Misc.CheckNotNull(endpointId);
			mEndpointId = __Rewind.Reference<string>(bits);
			Misc.CheckNotNull(name);
			mName = __Rewind.Reference<string>(bits);
			Misc.CheckNotNull(serviceId);
			mServiceId = __Rewind.Reference<string>(bits);
		}
	}
}
