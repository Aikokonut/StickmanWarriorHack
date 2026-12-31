using System.Collections.Generic;
using UnityEngine;

namespace GooglePlayGames.BasicApi
{
	public class SignInHelper
	{
		private static int True = 0;

		private static int False = 1;

		private const string PromptSignInKey = "prompt_sign_in";

		public static SignInStatus ToSignInStatus(int code)
		{
			__Rewind.Note("24 part(s) of this method were not recovered: Frame value used as data (%1060 Add); Frame value used as data (%1063 Add); Frame value used as data (%1217 Add); Frame value used as data (%1220 Add)");
			long num = 0L;
			Dictionary<int, SignInStatus> dictionary = new Dictionary<int, SignInStatus>();
			num = (num & -4294967296L) | 6L;
			num = (num & 0xFFFFFFFFL) | -51539607552L;
			dictionary.Add((int)__Rewind.Opaque<long>("__frame()"), (SignInStatus)__Rewind.Opaque<long>("__frame()"));
			num = 0L;
			dictionary.Add((int)__Rewind.Opaque<long>("__frame()"), (SignInStatus)__Rewind.Opaque<long>("__frame()"));
			num = (num & -4294967296L) | 1L;
			num = (num & 0xFFFFFFFFL) | 0x400000000L;
			dictionary.Add((int)__Rewind.Opaque<long>("__frame()"), (SignInStatus)__Rewind.Opaque<long>("__frame()"));
			num = (num & -4294967296L) | 3L;
			num = (num & 0xFFFFFFFFL) | 0x700000000L;
			dictionary.Add((int)__Rewind.Opaque<long>("__frame()"), (SignInStatus)__Rewind.Opaque<long>("__frame()"));
			num = (num & -4294967296L) | 4L;
			num = (num & 0xFFFFFFFFL) | 0x800000000L;
			dictionary.Add((int)__Rewind.Opaque<long>("__frame()"), (SignInStatus)__Rewind.Opaque<long>("__frame()"));
			num = (num & -4294967296L) | 2L;
			num = (num & 0xFFFFFFFFL) | 0xA00000000L;
			dictionary.Add((int)__Rewind.Opaque<long>("__frame()"), (SignInStatus)__Rewind.Opaque<long>("__frame()"));
			num = (num & -4294967296L) | 5L;
			num = (num & 0xFFFFFFFFL) | 0x1000000000L;
			dictionary.Add((int)__Rewind.Opaque<long>("__frame()"), (SignInStatus)__Rewind.Opaque<long>("__frame()"));
			num = (num & -4294967296L) | 7L;
			num = (num & 0xFFFFFFFFL) | 0x1100000000L;
			dictionary.Add((int)__Rewind.Opaque<long>("__frame()"), (SignInStatus)__Rewind.Opaque<long>("__frame()"));
			num = (num & -4294967296L) | 7L;
			num = (num & 0xFFFFFFFFL) | 0x30D400000000L;
			dictionary.Add((int)__Rewind.Opaque<long>("__frame()"), (SignInStatus)__Rewind.Opaque<long>("__frame()"));
			num = (num & -4294967296L) | 5L;
			num = (num & 0xFFFFFFFFL) | 0x30D500000000L;
			dictionary.Add((int)__Rewind.Opaque<long>("__frame()"), (SignInStatus)__Rewind.Opaque<long>("__frame()"));
			num = (num & -4294967296L) | 6L;
			num = (num & 0xFFFFFFFFL) | 0x30D600000000L;
			dictionary.Add((int)__Rewind.Opaque<long>("__frame()"), (SignInStatus)__Rewind.Opaque<long>("__frame()"));
			num = (num & 0xFFFFFFFFL) | (long)(((ulong)(uint)code & 0xFFFFFFFFuL) << 32);
			if (dictionary.ContainsKey((int)__Rewind.Opaque<long>("__frame()")))
			{
				num = (num & 0xFFFFFFFFL) | (long)(((ulong)(uint)code & 0xFFFFFFFFuL) << 32);
				_ = dictionary[(int)__Rewind.Opaque<long>("__frame()")];
				return (SignInStatus)num;
			}
			return SignInStatus.Failed;
		}

		public static void SetPromptUiSignIn(bool value)
		{
			int value2 = ((!value) ? False : True);
			PlayerPrefs.SetInt("prompt_sign_in", value2);
		}

		public static bool ShouldPromptUiSignIn()
		{
			return PlayerPrefs.GetInt("prompt_sign_in", True) != False;
		}
	}
}
