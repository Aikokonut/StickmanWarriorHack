namespace GooglePlayGames.BasicApi.Video
{
	public class VideoCaptureState
	{
		private bool mIsCapturing;

		private VideoCaptureMode mCaptureMode;

		private VideoQualityLevel mQualityLevel;

		private bool mIsOverlayVisible;

		private bool mIsPaused;

		public bool IsCapturing => mIsCapturing;

		public VideoCaptureMode CaptureMode => mCaptureMode;

		public VideoQualityLevel QualityLevel => mQualityLevel;

		public bool IsOverlayVisible => mIsOverlayVisible;

		public bool IsPaused => mIsPaused;

		internal VideoCaptureState(bool isCapturing, VideoCaptureMode captureMode, VideoQualityLevel qualityLevel, bool isOverlayVisible, bool isPaused)
		{
			mIsCapturing = isCapturing;
			mCaptureMode = captureMode;
			mQualityLevel = qualityLevel;
			mIsOverlayVisible = isOverlayVisible;
			mIsPaused = isPaused;
		}

		public override string ToString()
		{
			object[] array = new object[5];
			bool flag = mIsCapturing;
			array[0] = flag;
			VideoCaptureMode videoCaptureMode = mCaptureMode;
			VideoCaptureMode videoCaptureMode2 = videoCaptureMode;
			array[1] = videoCaptureMode2.ToString();
			VideoQualityLevel videoQualityLevel = mQualityLevel;
			VideoQualityLevel videoQualityLevel2 = videoQualityLevel;
			array[2] = videoQualityLevel2.ToString();
			bool flag2 = mIsOverlayVisible;
			array[3] = flag2;
			bool flag3 = mIsPaused;
			array[4] = flag3;
			return string.Format("[VideoCaptureState: mIsCapturing={0}, mCaptureMode={1}, mQualityLevel={2}, mIsOverlayVisible={3}, mIsPaused={4}]", array);
		}
	}
}
