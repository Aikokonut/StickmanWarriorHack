namespace GooglePlayGames
{
	public static class GameInfo
	{
		private const string UnescapedApplicationId = "APP_ID";

		private const string UnescapedIosClientId = "IOS_CLIENTID";

		private const string UnescapedWebClientId = "WEB_CLIENTID";

		private const string UnescapedNearbyServiceId = "NEARBY_SERVICE_ID";

		public const string ApplicationId = "344675549167";

		public const string IosClientId = "__IOS_CLIENTID__";

		public const string WebClientId = "";

		public const string NearbyConnectionServiceId = "";

		public static bool ApplicationIdInitialized()
		{
			byte b = ((!string.IsNullOrEmpty("344675549167") && !"344675549167".Equals(ToEscapedToken("APP_ID"))) ? ((byte)1) : ((byte)0));
			return (byte)(b & 1) != 0;
		}

		public static bool IosClientIdInitialized()
		{
			byte b = ((!string.IsNullOrEmpty("__IOS_CLIENTID__") && !"__IOS_CLIENTID__".Equals(ToEscapedToken("IOS_CLIENTID"))) ? ((byte)1) : ((byte)0));
			return (byte)(b & 1) != 0;
		}

		public static bool WebClientIdInitialized()
		{
			byte b = ((!string.IsNullOrEmpty("") && !"".Equals(ToEscapedToken("WEB_CLIENTID"))) ? ((byte)1) : ((byte)0));
			return (byte)(b & 1) != 0;
		}

		public static bool NearbyConnectionsInitialized()
		{
			byte b = ((!string.IsNullOrEmpty("") && !"".Equals(ToEscapedToken("NEARBY_SERVICE_ID"))) ? ((byte)1) : ((byte)0));
			return (byte)(b & 1) != 0;
		}

		private static string ToEscapedToken(string token)
		{
			return $"__{token}__";
		}
	}
}
