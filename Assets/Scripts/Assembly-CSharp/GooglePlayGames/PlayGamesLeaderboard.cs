using Range = UnityEngine.SocialPlatforms.Range;
using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi;
using GooglePlayGames.OurUtils;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames
{
	public class PlayGamesLeaderboard : ILeaderboard
	{
		private string mId;

		private UserScope mUserScope;

		private Range mRange;

		private TimeScope mTimeScope;

		private string[] mFilteredUserIds;

		private bool mLoading;

		private IScore mLocalUserScore;

		private uint mMaxRange;

		private List<PlayGamesScore> mScoreList = new List<PlayGamesScore>();

		private string mTitle;

		public bool loading
		{
			get
			{
				return mLoading;
			}
			internal set
			{
				mLoading = value;
			}
		}

		public string id
		{
			get
			{
				return mId;
			}
			set
			{
				mId = value;
			}
		}

		public UserScope userScope
		{
			get
			{
				return mUserScope;
			}
			set
			{
				mUserScope = value;
			}
		}

		public Range range
		{
			get
			{
				return mRange;
			}
			set
			{
				mRange = value;
			}
		}

		public TimeScope timeScope
		{
			get
			{
				return mTimeScope;
			}
			set
			{
				mTimeScope = value;
			}
		}

		public IScore localUserScore => mLocalUserScore;

		public uint maxRange => mMaxRange;

		public IScore[] scores
		{
			get
			{
				PlayGamesScore[] array = new PlayGamesScore[mScoreList.Count];
				mScoreList.CopyTo(array);
				return array;
			}
		}

		public string title => mTitle;

		public int ScoreCount => mScoreList.Count;

		public PlayGamesLeaderboard(string id)
		{
			mId = id;
		}

		public void SetUserFilter(string[] userIDs)
		{
			mFilteredUserIds = userIDs;
		}

		public void LoadScores(Action<bool> callback)
		{
			PlayGamesPlatform.Instance.LoadScores(this, callback);
		}

		internal bool SetFromData(LeaderboardScoreData data)
		{
			if (data.Valid)
			{
				Logger.d("Setting leaderboard from: " + data.ToString());
				ulong approximateCount = data.ApproximateCount;
				mTitle = data.Title;
				mMaxRange = (uint)approximateCount;
				mLocalUserScore = data.PlayerScore;
				IScore[] array = data.Scores;
				if (array.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						AddScore((PlayGamesScore)array[num]);
						long num2 = num + 1L;
						if (num2 >= array.Length)
						{
							break;
						}
						num = num2;
					}
				}
				byte b = ((data.Scores.Length == 0 || HasAllScores()) ? ((byte)1) : ((byte)0));
				mLoading = (byte)(b & 1) != 0;
			}
			return data.Valid;
		}

		internal void SetMaxRange(ulong val)
		{
			mMaxRange = (uint)val;
		}

		internal void SetTitle(string value)
		{
			mTitle = value;
		}

		internal void SetLocalUserScore(PlayGamesScore score)
		{
			mLocalUserScore = score;
		}

		internal int AddScore(PlayGamesScore score)
		{
			string[] array = mFilteredUserIds;
			if (array != null)
			{
				int num = array.Length;
				if (num != 0 && num >= 1)
				{
					long num2 = 0L;
					while (!array[num2].Equals(score.userID))
					{
						long num3 = num2 + 1L;
						if (num2 + 1 < array.Length)
						{
							num2 = num3;
							continue;
						}
						goto IL_0058;
					}
					goto IL_0065;
				}
			}
			goto IL_0058;
			IL_0065:
			return mScoreList.Count;
			IL_0058:
			mScoreList.Add(score);
			goto IL_0065;
		}

		internal bool HasAllScores()
		{
			int count = mScoreList.Count;
			long num = count;
			if (mRange.count > count)
			{
				return mMaxRange <= num;
			}
			return true;
		}
	}
}
