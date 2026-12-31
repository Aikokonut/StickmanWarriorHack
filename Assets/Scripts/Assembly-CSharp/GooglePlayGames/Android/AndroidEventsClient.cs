using Event = GooglePlayGames.BasicApi.Events.Event;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.Events;
using GooglePlayGames.OurUtils;
using UnityEngine;

namespace GooglePlayGames.Android
{
	internal class AndroidEventsClient : IEventsClient
	{
		[CompilerGenerated]
		private sealed class __c__DisplayClass5_0<T1, T2>
		{
			public Action<T1, T2> toConvert;

			internal void ToOnGameThread__b__0(T1 val1, T2 val2)
			{
				__c__DisplayClass5_1<T1, T2> CS_8__locals4 = (__c__DisplayClass5_1<T1, T2>)FormatterServices.GetUninitializedObject(typeof(__c__DisplayClass5_1<T1, T2>));
				CS_8__locals4.CS_8__locals1 = this;
				CS_8__locals4.val1 = val1;
				CS_8__locals4.val2 = val2;
				Action action = () =>
				{
					__Rewind.Note("2 part(s) of this method were not recovered: SharedPassed value used as data (%866 Phi); SharedPassed value used as data (%871 Phi)");
					Action<T1, T2> action2 = CS_8__locals4.CS_8__locals1.toConvert;
					if (!typeof(T1).IsValueType)
					{
					}
					if (!typeof(T2).IsValueType)
					{
					}
					action2(__Rewind.Opaque<T1>("__sharedpassed()"), __Rewind.Opaque<T2>("__sharedpassed()"));
				};
				PlayGamesHelperObject.RunOnGameThread(action);
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass5_1<T1, T2>
		{
			public T1 val1;

			public T2 val2;

			public __c__DisplayClass5_0<T1, T2> CS_8__locals1;

			internal void ToOnGameThread__b__1()
			{
				__Rewind.Note("2 part(s) of this method were not recovered: SharedPassed value used as data (%866 Phi); SharedPassed value used as data (%871 Phi)");
				Action<T1, T2> action = CS_8__locals1.toConvert;
				if (!typeof(T1).IsValueType)
				{
				}
				if (!typeof(T2).IsValueType)
				{
				}
				action(__Rewind.Opaque<T1>("__sharedpassed()"), __Rewind.Opaque<T2>("__sharedpassed()"));
			}
		}

		private AndroidJavaObject mEventsClient;

		public AndroidEventsClient(AndroidJavaObject account)
		{
			long bits = 0L;
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.android.gms.games.Games");
			using (androidJavaClass)
			{
				androidJavaClass.CallStatic<AndroidJavaObject>("getEventsClient", new object[2]
				{
					AndroidHelperFragment.GetActivity(),
					account
				});
				mEventsClient = __Rewind.Reference<AndroidJavaObject>(bits);
			}
		}

		public void FetchAllEvents(DataSource source, Action<ResponseStatus, List<IEvent>> callback)
		{
			callback = ToOnGameThread(callback);
			AndroidJavaObject androidJavaObject = mEventsClient;
			object[] array = new object[1];
			bool flag = source == DataSource.ReadNetworkOnly;
			array[0] = flag;
			androidJavaObject.Call<AndroidJavaObject>("load", array);
			Exception ex = null;
			Exception ex2 = ex;
			Exception ex4;
			try
			{
				Action<AndroidJavaObject> callback2 = (AndroidJavaObject annotatedData) =>
				{
					//IL_00c4: Expected I8, but got Obj
					__Rewind.Note("4 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on; Frame value used as data (%10052 Add)");
					long num = 0L;
					annotatedData.Call<AndroidJavaObject>("get", Array.Empty<object>());
					Exception ex5 = null;
					Exception ex6 = ex5;
					try
					{
						__Rewind.Opaque<AndroidJavaObject>("__receiver(local48)").Call<int>("getCount", Array.Empty<object>());
						int num2 = (int)num;
						List<IEvent> list = new List<IEvent>();
						if (num2 >= 1)
						{
							int num3 = 0;
							while (true)
							{
								object[] array2 = new object[1];
								int num4 = num3;
								array2[0] = num4;
								__Rewind.Opaque<AndroidJavaObject>("__receiver(local47)").Call<AndroidJavaObject>("get", array2);
								num = 0L;
								long num5 = num;
								Exception ex8;
								try
								{
									list.Add(CreateEvent(__Rewind.Reference<AndroidJavaObject>(num)));
								}
								catch (Exception ex7)
								{
									num = 0L;
									ex8 = ex7;
									goto IL_00cd;
								}
								ex8 = null;
								goto IL_00cd;
								IL_00cd:
								if (num5 != 0L)
								{
									__Rewind.Reference<IDisposable>(num5).Dispose();
								}
								if (ex8 != null)
								{
									throw ex8;
								}
								int num6 = num3 + 1;
								if (num6 == num2)
								{
									break;
								}
								num3 = num6;
							}
						}
						__Rewind.Opaque<AndroidJavaObject>("__receiver(local47)").Call("release");
						Action<ResponseStatus, List<IEvent>> action = callback;
						annotatedData.Call<bool>("isStale", Array.Empty<object>());
						int num7 = (((byte)num == 0) ? 1 : 2);
						num = (num & -4294967296L) | (long)((ulong)(uint)num7 & 0xFFFFFFFFuL);
						action((ResponseStatus)__Rewind.Opaque<int>("__frame()"), list);
					}
					catch (Exception ex9)
					{
						ex5 = ex9;
					}
					((IDisposable)ex6)?.Dispose();
					if (ex5 == null)
					{
						return;
					}
					throw ex5;
				};
				AndroidTaskUtils.AddOnSuccessListener((AndroidJavaObject)(object)ex, callback2);
				Action<AndroidJavaObject> callback3 = (AndroidJavaObject exception) =>
				{
					__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%976 Add)");
					long num = 0L;
					Debug.Log("FetchAllEvents failed");
					Action<ResponseStatus, List<IEvent>> action = callback;
					num = (num & 0xFFFFFFFFL) | -8589934592L;
					action((ResponseStatus)__Rewind.Opaque<int>("__frame()"), null);
				};
				AndroidTaskUtils.AddOnFailureListener((AndroidJavaObject)(object)ex2, callback3);
			}
			catch (Exception ex3)
			{
				ex = ex3;
				ex4 = ex3;
				goto IL_0097;
			}
			ex4 = null;
			goto IL_0097;
			IL_0097:
			((IDisposable)ex2)?.Dispose();
			if (ex4 == null)
			{
				return;
			}
			throw ex4;
		}

		public void FetchEvent(DataSource source, string eventId, Action<ResponseStatus, IEvent> callback)
		{
			callback = ToOnGameThread(callback);
			string[] array = new string[1] { eventId };
			AndroidJavaObject androidJavaObject = mEventsClient;
			object[] array2 = new object[2];
			bool flag = source == DataSource.ReadNetworkOnly;
			array2[0] = flag;
			array2[1] = array;
			androidJavaObject.Call<AndroidJavaObject>("loadByIds", array2);
			Exception ex = null;
			Exception ex2 = ex;
			Exception ex4;
			try
			{
				Action<AndroidJavaObject> callback2 = (AndroidJavaObject annotatedData) =>
				{
					//IL_00f2: Expected I8, but got Obj
					__Rewind.Note("7 part(s) of this method were not recovered: Frame value used as data (%2266 Add); an instance method called on an object of a type it cannot be called on; Frame value used as data (%10242 Add); Frame value used as data (%10245 Add)");
					long num = 0L;
					annotatedData.Call<AndroidJavaObject>("get", Array.Empty<object>());
					Exception ex5 = null;
					long num2 = __Rewind.Opaque<long>("__frame()");
					Exception ex6 = ex5;
					try
					{
						__Rewind.Opaque<AndroidJavaObject>("__receiver(local70)").Call<int>("getCount", Array.Empty<object>());
						long num4;
						Exception ex8;
						int num5;
						if ((int)num >= 1)
						{
							object[] array3 = new object[1];
							int num3 = 0;
							array3[0] = num3;
							__Rewind.Opaque<AndroidJavaObject>("__receiver(local69)").Call<AndroidJavaObject>("get", array3);
							Action<ResponseStatus, IEvent> action = callback;
							num = 0L;
							num4 = num;
							try
							{
								annotatedData.Call<bool>("isStale", Array.Empty<object>());
								Event arg = CreateEvent(__Rewind.Reference<AndroidJavaObject>(num4));
								num3 = (((byte)num3 == 0) ? 1 : 2);
								action((ResponseStatus)__Rewind.Opaque<int>("__frame()"), arg);
							}
							catch (Exception ex7)
							{
								num = 0L;
								ex8 = ex7;
								num5 = 0;
								goto IL_00ff;
							}
							ex8 = null;
							num5 = 5;
							goto IL_00ff;
						}
						goto IL_013e;
						IL_0197:
						__Rewind.Opaque<AndroidJavaObject>("__receiver(local69)").Call("release");
						goto end_IL_0039;
						IL_013e:
						Action<ResponseStatus, IEvent> action2 = callback;
						annotatedData.Call<bool>("isStale", Array.Empty<object>());
						int num6 = (((byte)num == 0) ? 1 : 2);
						num = (num & -4294967296L) | (long)((ulong)(uint)num6 & 0xFFFFFFFFuL);
						action2((ResponseStatus)__Rewind.Opaque<int>("__frame()"), null);
						goto IL_0197;
						IL_00ff:
						if (num4 != 0L)
						{
							__Rewind.Reference<IDisposable>(num4).Dispose();
						}
						if (ex8 != null)
						{
							throw ex8;
						}
						if (num5 == 5)
						{
							goto IL_0197;
						}
						if (num5 == 0)
						{
							goto IL_013e;
						}
						end_IL_0039:;
					}
					catch (Exception ex9)
					{
						ex5 = ex9;
					}
					long num7 = __Rewind.Opaque<long>("__load8(local71)");
					if (num7 != 0L)
					{
						__Rewind.Reference<IDisposable>(num7).Dispose();
					}
					if (ex5 == null)
					{
						return;
					}
					throw ex5;
				};
				AndroidTaskUtils.AddOnSuccessListener((AndroidJavaObject)(object)ex, callback2);
				Action<AndroidJavaObject> callback3 = (AndroidJavaObject exception) =>
				{
					__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%976 Add)");
					long num = 0L;
					Debug.Log("FetchEvent failed");
					Action<ResponseStatus, IEvent> action = callback;
					num = (num & 0xFFFFFFFFL) | -8589934592L;
					action((ResponseStatus)__Rewind.Opaque<int>("__frame()"), null);
				};
				AndroidTaskUtils.AddOnFailureListener((AndroidJavaObject)(object)ex2, callback3);
			}
			catch (Exception ex3)
			{
				ex = ex3;
				ex4 = ex3;
				goto IL_00b1;
			}
			ex4 = null;
			goto IL_00b1;
			IL_00b1:
			((IDisposable)ex2)?.Dispose();
			if (ex4 == null)
			{
				return;
			}
			throw ex4;
		}

		public void IncrementEvent(string eventId, uint stepsToIncrement)
		{
			AndroidJavaObject androidJavaObject = mEventsClient;
			object[] array = new object[2] { eventId, null };
			array[1] = (int)stepsToIncrement;
			androidJavaObject.Call("increment", array);
		}

		private static Action<T1, T2> ToOnGameThread<T1, T2>(Action<T1, T2> toConvert)
		{
			__c__DisplayClass5_0<T1, T2> CS_8__locals4 = new __c__DisplayClass5_0<T1, T2>();
			CS_8__locals4.toConvert = toConvert;
			return (T1 val1, T2 val2) =>
			{
				__c__DisplayClass5_1<T1, T2> CS_8__locals7 = (__c__DisplayClass5_1<T1, T2>)FormatterServices.GetUninitializedObject(typeof(__c__DisplayClass5_1<T1, T2>));
				CS_8__locals7.CS_8__locals1 = CS_8__locals4;
				CS_8__locals7.val1 = val1;
				CS_8__locals7.val2 = val2;
				Action action = () =>
				{
					__Rewind.Note("2 part(s) of this method were not recovered: SharedPassed value used as data (%866 Phi); SharedPassed value used as data (%871 Phi)");
					Action<T1, T2> action2 = CS_8__locals7.CS_8__locals1.toConvert;
					if (!typeof(T1).IsValueType)
					{
					}
					if (!typeof(T2).IsValueType)
					{
					}
					action2(__Rewind.Opaque<T1>("__sharedpassed()"), __Rewind.Opaque<T2>("__sharedpassed()"));
				};
				PlayGamesHelperObject.RunOnGameThread(action);
			};
		}

		private static Event CreateEvent(AndroidJavaObject eventJava)
		{
			long num = 0L;
			eventJava.Call<string>("getEventId", Array.Empty<object>());
			eventJava.Call<string>("getName", Array.Empty<object>());
			eventJava.Call<string>("getDescription", Array.Empty<object>());
			eventJava.Call<string>("getIconImageUrl", Array.Empty<object>());
			eventJava.Call<long>("getValue", Array.Empty<object>());
			eventJava.Call<bool>("isVisible", Array.Empty<object>());
			byte b = (byte)num;
			return new Event(__Rewind.Reference<string>(num), __Rewind.Reference<string>(num), __Rewind.Reference<string>(num), __Rewind.Reference<string>(num), (ulong)num, (b == 0) ? EventVisibility.Hidden : EventVisibility.Revealed);
		}
	}
}
