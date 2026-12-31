namespace GooglePlayGames.BasicApi
{
	public class ScorePageToken
	{
		private string mId;

		private object mInternalObject;

		private LeaderboardCollection mCollection;

		private LeaderboardTimeSpan mTimespan;

		private ScorePageDirection mDirection;

		public LeaderboardCollection Collection => mCollection;

		public LeaderboardTimeSpan TimeSpan => mTimespan;

		public ScorePageDirection Direction => mDirection;

		public string LeaderboardId => mId;

		internal object InternalObject => mInternalObject;

		internal ScorePageToken(object internalObject, string id, LeaderboardCollection collection, LeaderboardTimeSpan timespan, ScorePageDirection direction)
		{
			mInternalObject = internalObject;
			mId = id;
			mCollection = collection;
			mTimespan = timespan;
			mDirection = direction;
		}
	}
}
