using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi;
using UnityEngine;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames.Android
{
	internal class AndroidJavaConverter
	{
		internal static DateTime ToDateTime(long milliseconds)
		{
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0);
			double value = milliseconds;
			return dateTime.AddMilliseconds(value);
		}

		internal static int ToLeaderboardVariantTimeSpan(LeaderboardTimeSpan span)
		{
			int num = (int)span - 1;
			return ((uint)num >= 3u) ? 2 : num;
		}

		internal static int ToLeaderboardVariantCollection(LeaderboardCollection collection)
		{
			return (collection == LeaderboardCollection.Social) ? 3 : 0;
		}

		internal static int ToPageDirection(ScorePageDirection direction)
		{
			return direction switch
			{
				ScorePageDirection.Forward => 0, 
				ScorePageDirection.Backward => 1, 
				_ => -1, 
			};
		}

		internal static Player ToPlayer(AndroidJavaObject player)
		{
			long bits = 0L;
			if (player != null)
			{
				player.Call<string>("getDisplayName", Array.Empty<object>());
				player.Call<string>("getPlayerId", Array.Empty<object>());
				player.Call<string>("getIconImageUrl", Array.Empty<object>());
				return new Player(__Rewind.Reference<string>(bits), __Rewind.Reference<string>(bits), __Rewind.Reference<string>(bits));
			}
			return null;
		}

		internal static PlayerProfile ToPlayerProfile(AndroidJavaObject player)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on");
			long num = 0L;
			if (player != null)
			{
				player.Call<string>("getDisplayName", Array.Empty<object>());
				player.Call<string>("getPlayerId", Array.Empty<object>());
				player.Call<string>("getIconImageUrl", Array.Empty<object>());
				player.Call<AndroidJavaObject>("getRelationshipInfo", Array.Empty<object>());
				__Rewind.Opaque<AndroidJavaObject>("__receiver(local1)").Call<int>("getFriendStatus", Array.Empty<object>());
				int num2 = (int)num;
				return new PlayerProfile(__Rewind.Reference<string>(num), __Rewind.Reference<string>(num), __Rewind.Reference<string>(num), num2 == 4);
			}
			return null;
		}

		internal static List<string> ToStringList(AndroidJavaObject stringList)
		{
			long num = 0L;
			if (stringList != null)
			{
				stringList.Call<int>("size", Array.Empty<object>());
				int num2 = (int)num;
				List<string> list = new List<string>(num2);
				if (num2 >= 1)
				{
					int num3 = 0;
					while (true)
					{
						object[] array = new object[1];
						int num4 = num3;
						array[0] = num4;
						stringList.Call<string>("get", array);
						list.Add(__Rewind.Reference<string>(num));
						int num5 = num3 + 1;
						if (num2 == num5)
						{
							break;
						}
						num3 = num5;
					}
					return list;
				}
				return list;
			}
			return new List<string>();
		}

		internal static AndroidJavaObject ToJavaStringList(List<string> list)
		{
			long bits = 0L;
			object[] args = Array.Empty<object>();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("java.util.ArrayList", args);
			if (list.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					object[] array = new object[1];
					_ = list[num];
					array[0] = __Rewind.Reference<object>(bits);
					androidJavaObject.Call<bool>("add", array);
					int num2 = num + 1;
					if (num2 >= list.Count)
					{
						break;
					}
					num = num2;
				}
			}
			return androidJavaObject;
		}

		internal static FriendsListVisibilityStatus ToFriendsListVisibilityStatus(int playerListVisibility)
		{
			return ((uint)(playerListVisibility + -1) < 3u) ? ((FriendsListVisibilityStatus)playerListVisibility) : FriendsListVisibilityStatus.Unknown;
		}

		internal static IUserProfile[] playersBufferToArray(AndroidJavaObject playersBuffer)
		{
			//IL_0094: Expected I8, but got Obj
			//IL_004f: Expected I4, but got I8
			long num = 0L;
			playersBuffer.Call<int>("getCount", Array.Empty<object>());
			int num2 = (int)num;
			ulong num3 = (uint)num2;
			IUserProfile[] array = new IUserProfile[num2];
			if (num2 >= 1)
			{
				long num4 = 0L;
				while (true)
				{
					object[] array2 = new object[1];
					int num5 = (int)num4;
					array2[0] = num5;
					playersBuffer.Call<AndroidJavaObject>("get", array2);
					num = 0L;
					long num6 = num;
					Exception ex2;
					try
					{
						array[num4] = ToPlayerProfile(__Rewind.Reference<AndroidJavaObject>(num));
					}
					catch (Exception ex)
					{
						num = 0L;
						ex2 = ex;
						goto IL_009d;
					}
					ex2 = null;
					goto IL_009d;
					IL_009d:
					if (num6 != 0L)
					{
						__Rewind.Reference<IDisposable>(num6).Dispose();
					}
					if (ex2 == null)
					{
						long num7 = num4 + 1L;
						if (num7 == (long)num3)
						{
							break;
						}
						num4 = num7;
						continue;
					}
					throw ex2;
				}
			}
			playersBuffer.Call("release");
			return array;
		}
	}
}
