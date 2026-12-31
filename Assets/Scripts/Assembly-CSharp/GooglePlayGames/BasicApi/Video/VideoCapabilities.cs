using System;
using System.Linq;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.BasicApi.Video
{
	public class VideoCapabilities
	{
		private bool mIsCameraSupported;

		private bool mIsMicSupported;

		private bool mIsWriteStorageSupported;

		private bool[] mCaptureModesSupported;

		private bool[] mQualityLevelsSupported;

		public bool IsCameraSupported => mIsCameraSupported;

		public bool IsMicSupported => mIsMicSupported;

		public bool IsWriteStorageSupported => mIsWriteStorageSupported;

		internal VideoCapabilities(bool isCameraSupported, bool isMicSupported, bool isWriteStorageSupported, bool[] captureModesSupported, bool[] qualityLevelsSupported)
		{
			mIsCameraSupported = isCameraSupported;
			mIsMicSupported = isMicSupported;
			mIsWriteStorageSupported = isWriteStorageSupported;
			mCaptureModesSupported = captureModesSupported;
			mQualityLevelsSupported = qualityLevelsSupported;
		}

		public bool SupportsCaptureMode(VideoCaptureMode captureMode)
		{
			if (captureMode != VideoCaptureMode.Unknown)
			{
				return mCaptureModesSupported[(int)captureMode];
			}
			Logger.w("SupportsCaptureMode called with an unknown captureMode.");
			return false;
		}

		public bool SupportsQualityLevel(VideoQualityLevel qualityLevel)
		{
			if (qualityLevel != VideoQualityLevel.Unknown)
			{
				return mQualityLevelsSupported[(int)qualityLevel];
			}
			Logger.w("SupportsCaptureMode called with an unknown qualityLevel.");
			return false;
		}

		public override string ToString()
		{
			object[] array = new object[5];
			bool flag = mIsCameraSupported;
			array[0] = flag;
			bool flag2 = mIsMicSupported;
			array[1] = flag2;
			bool flag3 = mIsWriteStorageSupported;
			array[2] = flag3;
			bool[] source = mCaptureModesSupported;
			Func<bool, string> selector = (bool p) =>
			{
				bool flag4 = p;
				return flag4.ToString();
			};
			array[3] = string.Join(",", source.Select(selector).ToArray());
			bool[] source2 = mQualityLevelsSupported;
			Func<bool, string> selector2 = (bool p) =>
			{
				bool flag4 = p;
				return flag4.ToString();
			};
			array[4] = string.Join(",", source2.Select(selector2).ToArray());
			return string.Format("[VideoCapabilities: mIsCameraSupported={0}, mIsMicSupported={1}, mIsWriteStorageSupported={2}, mCaptureModesSupported={3}, mQualityLevelsSupported={4}]", array);
		}
	}
}
