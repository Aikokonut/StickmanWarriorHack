namespace GooglePlayGames.BasicApi
{
	public class CommonTypesUtil
	{
		public static bool StatusIsSuccess(ResponseStatus status)
		{
			return (ResponseStatus)0 < status;
		}
	}
}
