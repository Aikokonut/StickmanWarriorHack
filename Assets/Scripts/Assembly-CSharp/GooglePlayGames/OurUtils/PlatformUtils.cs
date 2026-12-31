using System;
using UnityEngine;

namespace GooglePlayGames.OurUtils
{
	public static class PlatformUtils
	{
		public static bool Supported
		{
			get
			{
				__Rewind.Note("2 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on");
				long num = 0L;
				AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
				androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
				__Rewind.Opaque<AndroidJavaObject>("__receiver(local2)").Call<AndroidJavaObject>("getPackageManager", Array.Empty<object>());
				try
				{
					object[] args = new object[1] { "com.google.android.play.games" };
					__Rewind.Opaque<AndroidJavaObject>("__receiver(local2)").Call<AndroidJavaObject>("getLaunchIntentForPackage", args);
				}
				catch (Exception)
				{
					return false;
				}
				return num != 0L;
			}
		}
	}
}
