namespace GooglePlayGames.BasicApi
{
	public class PlayerStats
	{
		private static float UNSET_VALUE = -1f;

		private bool mValid;

		private int mNumberOfPurchases;

		private float mAvgSessionLength;

		private int mDaysSinceLastPlayed;

		private int mNumberOfSessions;

		private float mSessPercentile;

		private float mSpendPercentile;

		private float mSpendProbability;

		private float mChurnProbability;

		private float mHighSpenderProbability;

		private float mTotalSpendNext28Days;

		public bool Valid => mValid;

		public int NumberOfPurchases => mNumberOfPurchases;

		public float AvgSessionLength => mAvgSessionLength;

		public int DaysSinceLastPlayed => mDaysSinceLastPlayed;

		public int NumberOfSessions => mNumberOfSessions;

		public float SessPercentile => mSessPercentile;

		public float SpendPercentile => mSpendPercentile;

		public float SpendProbability => mSpendProbability;

		public float ChurnProbability => mChurnProbability;

		public float HighSpenderProbability => mHighSpenderProbability;

		public float TotalSpendNext28Days => mTotalSpendNext28Days;

		public PlayerStats(int numberOfPurchases, float avgSessionLength, int daysSinceLastPlayed, int numberOfSessions, float sessPercentile, float spendPercentile, float spendProbability, float churnProbability, float highSpenderProbability, float totalSpendNext28Days)
		{
			mNumberOfPurchases = numberOfPurchases;
			mValid = true;
			mAvgSessionLength = avgSessionLength;
			mDaysSinceLastPlayed = daysSinceLastPlayed;
			mNumberOfSessions = numberOfSessions;
			mSessPercentile = sessPercentile;
			mSpendPercentile = spendPercentile;
			mSpendProbability = spendProbability;
			mChurnProbability = churnProbability;
			mHighSpenderProbability = highSpenderProbability;
			mTotalSpendNext28Days = totalSpendNext28Days;
		}

		public PlayerStats()
		{
			mValid = false;
		}

		public bool HasNumberOfPurchases()
		{
			return mNumberOfPurchases != (int)UNSET_VALUE;
		}

		public bool HasAvgSessionLength()
		{
			return mAvgSessionLength != UNSET_VALUE;
		}

		public bool HasDaysSinceLastPlayed()
		{
			return mDaysSinceLastPlayed != (int)UNSET_VALUE;
		}

		public bool HasNumberOfSessions()
		{
			return mNumberOfSessions != (int)UNSET_VALUE;
		}

		public bool HasSessPercentile()
		{
			return mSessPercentile != UNSET_VALUE;
		}

		public bool HasSpendPercentile()
		{
			return mSpendPercentile != UNSET_VALUE;
		}

		public bool HasChurnProbability()
		{
			return mChurnProbability != UNSET_VALUE;
		}

		public bool HasHighSpenderProbability()
		{
			return mHighSpenderProbability != UNSET_VALUE;
		}

		public bool HasTotalSpendNext28Days()
		{
			return mTotalSpendNext28Days != UNSET_VALUE;
		}
	}
}
