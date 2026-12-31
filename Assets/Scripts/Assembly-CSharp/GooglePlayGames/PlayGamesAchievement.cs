using System;
using GooglePlayGames.BasicApi;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames
{
	internal class PlayGamesAchievement : IAchievement, IAchievementDescription
	{
		private readonly ReportProgress mProgressCallback;

		private string mId = string.Empty;

		private bool mIsIncremental;

		private int mCurrentSteps;

		private int mTotalSteps;

		private double mPercentComplete;

		private bool mCompleted;

		private bool mHidden;

		private DateTime mLastModifiedTime = new DateTime(1970, 1, 1, 0, 0, 0, 0);

		private string mTitle = string.Empty;

		private string mRevealedImageUrl = string.Empty;

		private string mUnlockedImageUrl = string.Empty;

		private UnityWebRequest mImageFetcher;

		private Texture2D mImage;

		private string mDescription = string.Empty;

		private ulong mPoints;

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

		public bool isIncremental => mIsIncremental;

		public int currentSteps => mCurrentSteps;

		public int totalSteps => mTotalSteps;

		public double percentCompleted
		{
			get
			{
				return mPercentComplete;
			}
			set
			{
				mPercentComplete = value;
			}
		}

		public bool completed => mCompleted;

		public bool hidden => mHidden;

		public DateTime lastReportedDate => mLastModifiedTime;

		public string title => mTitle;

		public Texture2D image => LoadImage();

		public string achievedDescription => mDescription;

		public string unachievedDescription => mDescription;

		public int points => (int)mPoints;

		internal PlayGamesAchievement()
			: this(PlayGamesPlatform.Instance.ReportProgress)
		{
		}

		internal PlayGamesAchievement(ReportProgress progressCallback)
		{
			mProgressCallback = progressCallback;
		}

		internal PlayGamesAchievement(Achievement ach)
			: this()
		{
			mId = ach.Id;
			int num = ach.CurrentSteps;
			int num2 = ach.TotalSteps;
			bool flag = (mIsIncremental = ach.IsIncremental);
			mCurrentSteps = num;
			mTotalSteps = num2;
			double num3 = ((!flag) ? (ach.IsUnlocked ? 100.0 : 0.0) : ((num2 < 1) ? 0.0 : ((double)num / (double)num2 * 100.0)));
			bool isUnlocked = ach.IsUnlocked;
			bool isRevealed = ach.IsRevealed;
			mPercentComplete = num3;
			mCompleted = isUnlocked;
			mHidden = !isRevealed;
			mLastModifiedTime = ach.LastModifiedTime;
			mTitle = ach.Name;
			mDescription = ach.Description;
			string revealedImageUrl = ach.RevealedImageUrl;
			mPoints = ach.Points;
			mRevealedImageUrl = revealedImageUrl;
			mUnlockedImageUrl = ach.UnlockedImageUrl;
		}

		public void ReportProgress(Action<bool> callback)
		{
			ReportProgress reportProgress = mProgressCallback;
			double progress = mPercentComplete;
			reportProgress(mId, progress, callback);
		}

		private Texture2D LoadImage()
		{
			if (mHidden)
			{
				return null;
			}
			string text = (mCompleted ? mUnlockedImageUrl : mRevealedImageUrl);
			if (!string.IsNullOrEmpty(text))
			{
				UnityWebRequest unityWebRequest = mImageFetcher;
				if (unityWebRequest == null || unityWebRequest.url != text)
				{
					mImageFetcher = UnityWebRequestTexture.GetTexture(text);
					mImage = null;
				}
				if (!(mImage != null))
				{
					if (!mImageFetcher.isDone)
					{
						return null;
					}
					mImage = DownloadHandlerTexture.GetContent(mImageFetcher);
				}
				return mImage;
			}
			return null;
		}
	}
}
