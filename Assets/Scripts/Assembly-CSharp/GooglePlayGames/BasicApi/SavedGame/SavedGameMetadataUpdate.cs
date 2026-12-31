using System;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.BasicApi.SavedGame
{
	public struct SavedGameMetadataUpdate
	{
		public struct Builder
		{
			internal bool mDescriptionUpdated;

			internal string mNewDescription;

			internal bool mCoverImageUpdated;

			internal byte[] mNewPngCoverImage;

			internal TimeSpan? mNewPlayedTime;

			public Builder WithUpdatedDescription(string description)
			{
				Misc.CheckNotNull(description);
				mDescriptionUpdated = true;
				mNewDescription = description;
				return this;
			}

			public Builder WithUpdatedPngCoverImage(byte[] newPngCoverImage)
			{
				mCoverImageUpdated = true;
				mNewPngCoverImage = newPngCoverImage;
				return this;
			}

			public Builder WithUpdatedPlayedTime(TimeSpan newPlayedTime)
			{
				if (newPlayedTime.TotalMilliseconds >= 1.8446744073709552E+19)
				{
					throw new InvalidOperationException("Timespans longer than ulong.MaxValue milliseconds are not allowed");
				}
				mNewPlayedTime = newPlayedTime;
				return this;
			}

			public SavedGameMetadataUpdate Build()
			{
				Builder builder = this;
				return new SavedGameMetadataUpdate(builder);
			}
		}

		public bool mDescriptionUpdated;

		public string mNewDescription;

		public bool mCoverImageUpdated;

		public byte[] mNewPngCoverImage;

		public TimeSpan? mNewPlayedTime;

		public bool IsDescriptionUpdated => mDescriptionUpdated;

		public string UpdatedDescription => mNewDescription;

		public bool IsCoverImageUpdated => mCoverImageUpdated;

		public byte[] UpdatedPngCoverImage => mNewPngCoverImage;

		public bool IsPlayedTimeUpdated => mNewPlayedTime.HasValue;

		public TimeSpan? UpdatedPlayedTime => mNewPlayedTime;

		private SavedGameMetadataUpdate(Builder builder)
		{
			mDescriptionUpdated = builder.mDescriptionUpdated;
			mNewDescription = builder.mNewDescription;
			mCoverImageUpdated = builder.mCoverImageUpdated;
			mNewPngCoverImage = builder.mNewPngCoverImage;
			mNewPlayedTime = builder.mNewPlayedTime;
		}
	}
}
