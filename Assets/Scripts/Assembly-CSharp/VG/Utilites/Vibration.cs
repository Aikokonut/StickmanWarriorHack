using UnityEngine;

namespace VG.Utilites
{
	public static class Vibration
	{
		public static AndroidJavaClass unityPlayer;

		public static AndroidJavaObject currentActivity;

		public static AndroidJavaObject vibrator;

		public static void Vibrate()
		{
			vibrator.Call("vibrate");
		}

		public static void Vibrate(long milliseconds)
		{
			AndroidJavaObject androidJavaObject = vibrator;
			object[] array = new object[1];
			array[0] = milliseconds;
			androidJavaObject.Call("vibrate", array);
		}

		public static void Vibrate(long[] pattern, int repeat)
		{
			AndroidJavaObject androidJavaObject = vibrator;
			object[] array = new object[2] { pattern, null };
			array[1] = repeat;
			androidJavaObject.Call("vibrate", array);
		}

		public static bool HasVibrator()
		{
			return true;
		}

		public static void Cancel()
		{
			vibrator.Call("cancel");
		}

		private static bool isAndroid()
		{
			return true;
		}

		static Vibration()
		{
			long bits = 0L;
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			unityPlayer = androidJavaClass;
			unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
			currentActivity = __Rewind.Reference<AndroidJavaObject>(bits);
			AndroidJavaObject androidJavaObject = currentActivity;
			androidJavaObject.Call<AndroidJavaObject>("getSystemService", new object[1] { "vibrator" });
			vibrator = __Rewind.Reference<AndroidJavaObject>(bits);
		}
	}
}
