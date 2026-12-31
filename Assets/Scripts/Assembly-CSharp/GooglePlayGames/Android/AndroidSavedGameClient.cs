using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.SavedGame;
using GooglePlayGames.OurUtils;
using UnityEngine;

namespace GooglePlayGames.Android
{
	internal class AndroidSavedGameClient : ISavedGameClient
	{
		private class AndroidConflictResolver : IConflictResolver
		{
			private readonly AndroidJavaObject mSnapshotsClient;

			private readonly AndroidJavaObject mConflict;

			private readonly AndroidSnapshotMetadata mOriginal;

			private readonly AndroidSnapshotMetadata mUnmerged;

			private readonly Action<SavedGameRequestStatus, ISavedGameMetadata> mCompleteCallback;

			private readonly Action mRetryFileOpen;

			private readonly AndroidSavedGameClient mAndroidSavedGameClient;

			internal AndroidConflictResolver(AndroidSavedGameClient androidSavedGameClient, AndroidJavaObject snapshotClient, AndroidJavaObject conflict, AndroidSnapshotMetadata original, AndroidSnapshotMetadata unmerged, Action<SavedGameRequestStatus, ISavedGameMetadata> completeCallback, Action retryOpen)
			{
				long bits = 0L;
				mAndroidSavedGameClient = androidSavedGameClient;
				Misc.CheckNotNull(snapshotClient);
				mSnapshotsClient = __Rewind.Reference<AndroidJavaObject>(bits);
				Misc.CheckNotNull(conflict);
				mConflict = __Rewind.Reference<AndroidJavaObject>(bits);
				Misc.CheckNotNull(original);
				mOriginal = __Rewind.Reference<AndroidSnapshotMetadata>(bits);
				Misc.CheckNotNull(unmerged);
				mUnmerged = __Rewind.Reference<AndroidSnapshotMetadata>(bits);
				Misc.CheckNotNull(completeCallback);
				mCompleteCallback = __Rewind.Reference<Action<SavedGameRequestStatus, ISavedGameMetadata>>(bits);
				Misc.CheckNotNull(retryOpen);
				mRetryFileOpen = __Rewind.Reference<Action>(bits);
			}

			public void ResolveConflict(ISavedGameMetadata chosenMetadata, SavedGameMetadataUpdate metadataUpdate, byte[] updatedData)
			{
				__Rewind.Note("4 part(s) of this method were not recovered: Frame value used as data (%16336 Add); an instance method called on an object of a type it cannot be called on; Frame value used as data (%16339 Add); a reference stored over the fields of a struct");
				SavedGameMetadataUpdate savedGameMetadataUpdate = default;
				Exception ex = null;
				AndroidSnapshotMetadata androidSnapshotMetadata = ((chosenMetadata != null && chosenMetadata is AndroidSnapshotMetadata) ? (chosenMetadata as AndroidSnapshotMetadata) : null);
				if (androidSnapshotMetadata != mOriginal && androidSnapshotMetadata != mUnmerged)
				{
					GooglePlayGames.OurUtils.Logger.e("Caller attempted to choose a version of the metadata that was not part of the conflict");
					Action<SavedGameRequestStatus, ISavedGameMetadata> action = mCompleteCallback;
					action((SavedGameRequestStatus)__Rewind.Opaque<int>("__frame()"), null);
					return;
				}
				mConflict.Call<AndroidJavaObject>("getResolutionSnapshotContents", Array.Empty<object>());
				bool isDescriptionUpdated = savedGameMetadataUpdate.IsDescriptionUpdated;
				Exception ex2 = null;
				long num = (isDescriptionUpdated ? 1L : 0L);
				try
				{
					object[] args = new object[1] { updatedData };
					__Rewind.Opaque<AndroidJavaObject>("__receiver(conv.u8(conv.u1(t122)))").Call<bool>("writeBytes", args);
					if (!savedGameMetadataUpdate.IsDescriptionUpdated)
					{
						GooglePlayGames.OurUtils.Logger.e("Can't update snapshot contents during conflict resolution.");
						Action<SavedGameRequestStatus, ISavedGameMetadata> action2 = mCompleteCallback;
						action2((SavedGameRequestStatus)__Rewind.Opaque<int>("__frame()"), null);
					}
					savedGameMetadataUpdate = metadataUpdate;
					SavedGameMetadataUpdate update = savedGameMetadataUpdate;
					AndroidJavaObject androidJavaObject = AsMetadataChange(update);
					AndroidJavaObject androidJavaObject2 = mSnapshotsClient;
					savedGameMetadataUpdate.mDescriptionUpdated = false;
					try
					{
						object[] array = new object[4];
						mConflict.Call<string>("getConflictId", Array.Empty<object>());
						array[0] = ex;
						androidSnapshotMetadata.JavaMetadata.Call<string>("getSnapshotId", Array.Empty<object>());
						array[1] = ex;
						array[2] = androidJavaObject;
						array[3] = __Rewind.Reference<object>(num);
						androidJavaObject2.Call<AndroidJavaObject>("resolveConflict", array);
						ex = null;
						Exception ex3 = ex;
						Exception ex5;
						try
						{
							Action<AndroidJavaObject> callback = (AndroidJavaObject dataOrConflict) =>
							{
								Action action3 = mRetryFileOpen;
								action3();
							};
							AndroidTaskUtils.AddOnSuccessListener((AndroidJavaObject)(object)ex, callback);
							AndroidSavedGameClient androidSavedGameClient = mAndroidSavedGameClient;
							Action<AndroidJavaObject> callback2 = (AndroidJavaObject exception) =>
							{
								__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%2617 Add)");
								long bits = 0L;
								long num2 = 0L;
								exception.Call<string>("toString", Array.Empty<object>());
								GooglePlayGames.OurUtils.Logger.d("ResolveConflict failed: " + __Rewind.Reference<string>(bits));
								bool flag = mAndroidSavedGameClient.mAndroidClient.IsAuthenticated();
								Action<SavedGameRequestStatus, ISavedGameMetadata> action3 = mCompleteCallback;
								num2 = (num2 & 0xFFFFFFFFL) | (long)(((ulong)(uint)(flag ? (-2) : (-3)) & 0xFFFFFFFFuL) << 32);
								action3((SavedGameRequestStatus)__Rewind.Opaque<int>("__frame()"), null);
							};
							androidSavedGameClient.AddOnFailureListenerWithSignOut((AndroidJavaObject)(object)ex3, callback2);
						}
						catch (Exception ex4)
						{
							ex = ex4;
							ex5 = ex4;
							goto IL_01de;
						}
						ex5 = null;
						goto IL_01de;
						IL_01de:
						((IDisposable)ex3)?.Dispose();
						if (ex5 != null)
						{
							throw ex5;
						}
					}
					catch (Exception ex6)
					{
						savedGameMetadataUpdate.mDescriptionUpdated = false;
					}
					((IDisposable)androidJavaObject)?.Dispose();
					bool isDescriptionUpdated2 = savedGameMetadataUpdate.IsDescriptionUpdated;
					if ((isDescriptionUpdated2 ? 1L : 0L) != 0L)
					{
						throw __Rewind.Reference<Exception>(isDescriptionUpdated2 ? 1L : 0L);
					}
				}
				catch (Exception ex7)
				{
					ex2 = ex7;
				}
				if (num != 0L)
				{
					__Rewind.Reference<IDisposable>(num).Dispose();
				}
				if (ex2 == null)
				{
					return;
				}
				throw ex2;
			}

			public void ChooseMetadata(ISavedGameMetadata chosenMetadata)
			{
				//IL_013d: Expected I8, but got Obj
				__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%3 Add)");
				long num = 0L;
				AndroidSnapshotMetadata androidSnapshotMetadata = ((chosenMetadata != null && chosenMetadata is AndroidSnapshotMetadata) ? (chosenMetadata as AndroidSnapshotMetadata) : null);
				if (androidSnapshotMetadata != mOriginal && androidSnapshotMetadata != mUnmerged)
				{
					GooglePlayGames.OurUtils.Logger.e("Caller attempted to choose a version of the metadata that was not part of the conflict");
					Action<SavedGameRequestStatus, ISavedGameMetadata> action = mCompleteCallback;
					num = (num & -4294967296L) | 0xFFFFFFFCL;
					action((SavedGameRequestStatus)__Rewind.Opaque<long>("__frame()"), null);
					return;
				}
				AndroidJavaObject androidJavaObject = mSnapshotsClient;
				object[] array = new object[2];
				mConflict.Call<string>("getConflictId", Array.Empty<object>());
				array[0] = __Rewind.Reference<object>(num);
				array[1] = androidSnapshotMetadata.JavaSnapshot;
				androidJavaObject.Call<AndroidJavaObject>("resolveConflict", array);
				num = 0L;
				long num2 = num;
				Exception ex2;
				try
				{
					Action<AndroidJavaObject> callback = (AndroidJavaObject dataOrConflict) =>
					{
						Action action2 = mRetryFileOpen;
						action2();
					};
					AndroidTaskUtils.AddOnSuccessListener(__Rewind.Reference<AndroidJavaObject>(num), callback);
					AndroidSavedGameClient androidSavedGameClient = mAndroidSavedGameClient;
					Action<AndroidJavaObject> callback2 = (AndroidJavaObject exception) =>
					{
						__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%2617 Add)");
						long bits = 0L;
						long num3 = 0L;
						exception.Call<string>("toString", Array.Empty<object>());
						GooglePlayGames.OurUtils.Logger.d("ChooseMetadata failed: " + __Rewind.Reference<string>(bits));
						bool flag = mAndroidSavedGameClient.mAndroidClient.IsAuthenticated();
						Action<SavedGameRequestStatus, ISavedGameMetadata> action2 = mCompleteCallback;
						num3 = (num3 & 0xFFFFFFFFL) | (long)(((ulong)(uint)(flag ? (-2) : (-3)) & 0xFFFFFFFFuL) << 32);
						action2((SavedGameRequestStatus)__Rewind.Opaque<int>("__frame()"), null);
					};
					androidSavedGameClient.AddOnFailureListenerWithSignOut(__Rewind.Reference<AndroidJavaObject>(num2), callback2);
				}
				catch (Exception ex)
				{
					num = 0L;
					ex2 = ex;
					goto IL_0146;
				}
				ex2 = null;
				goto IL_0146;
				IL_0146:
				if (num2 != 0L)
				{
					__Rewind.Reference<IDisposable>(num2).Dispose();
				}
				if (ex2 == null)
				{
					return;
				}
				throw ex2;
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass17_0<T1, T2>
		{
			public Action<T1, T2> toConvert;

			internal void ToOnGameThread__b__0(T1 val1, T2 val2)
			{
				__c__DisplayClass17_1<T1, T2> CS_8__locals4 = (__c__DisplayClass17_1<T1, T2>)FormatterServices.GetUninitializedObject(typeof(__c__DisplayClass17_1<T1, T2>));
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
		private sealed class __c__DisplayClass17_1<T1, T2>
		{
			public T1 val1;

			public T2 val2;

			public __c__DisplayClass17_0<T1, T2> CS_8__locals1;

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

		private static readonly Regex ValidFilenameRegex;

		private AndroidJavaObject mSnapshotsClient;

		private AndroidClient mAndroidClient;

		public AndroidSavedGameClient(AndroidClient androidClient, AndroidJavaObject account)
		{
			long bits = 0L;
			mAndroidClient = androidClient;
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.android.gms.games.Games");
			using (androidJavaClass)
			{
				androidJavaClass.CallStatic<AndroidJavaObject>("getSnapshotsClient", new object[2]
				{
					AndroidHelperFragment.GetActivity(),
					account
				});
				mSnapshotsClient = __Rewind.Reference<AndroidJavaObject>(bits);
			}
		}

		public void OpenWithAutomaticConflictResolution(string filename, DataSource source, ConflictResolutionStrategy resolutionStrategy, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%4234 Add)");
			long num = 0L;
			Misc.CheckNotNull(filename);
			Misc.CheckNotNull(completedCallback);
			completedCallback = ToOnGameThread(completedCallback);
			ConflictCallback conflictCallback = (IConflictResolver resolver, ISavedGameMetadata original, byte[] originalData, ISavedGameMetadata unmerged, byte[] unmergedData) =>
			{
				__Rewind.Note("16 part(s) of this method were not recovered: load: address with several index terms; Klass value used as data (%3764 SlotValue); Frame value used as data (%3914 Add); InterfaceEntry value used as data (%3791 Idiom)");
				long num2 = 0L;
				long num3 = 0L;
				long num4 = 0L;
				long num5 = 0L;
				long num6 = 0L;
				long num7 = 0L;
				long num8 = 0L;
				ConflictResolutionStrategy conflictResolutionStrategy = resolutionStrategy;
				if (conflictResolutionStrategy != ConflictResolutionStrategy.UseLongestPlaytime)
				{
					if (conflictResolutionStrategy == ConflictResolutionStrategy.UseUnmerged)
					{
						if (__Rewind.Opaque<long>("__undefined()") == 0L)
						{
							goto IL_033b;
						}
						long num9 = __Rewind.Opaque<long>("__undefined()") + 8L;
						int num10 = 0;
						while (true)
						{
							ulong num11 = (ulong)(num9 + (long)(uint)num10 * 16L);
							if (__Rewind.Opaque<long>("__load8((t132 + -8L))") == __Rewind.Opaque<long>("__klass()"))
							{
								break;
							}
							long num12 = num3 + -1L;
							int num13 = num10 + 1;
							if (num3 != 1L)
							{
								num3 = num12;
								num10 = num13;
								continue;
							}
							goto IL_033b;
						}
						goto IL_034b;
					}
					if (conflictResolutionStrategy != ConflictResolutionStrategy.UseOriginal)
					{
						ConflictResolutionStrategy conflictResolutionStrategy2 = conflictResolutionStrategy;
						GooglePlayGames.OurUtils.Logger.e("Unhandled strategy " + conflictResolutionStrategy2);
						Action<SavedGameRequestStatus, ISavedGameMetadata> action2 = completedCallback;
						num8 = (num8 & 0xFFFFFFFFL) | -8589934592L;
						action2((SavedGameRequestStatus)__Rewind.Opaque<int>("__frame()"), null);
						return;
					}
					if (__Rewind.Opaque<long>("__undefined()") == 0L)
					{
						goto IL_029e;
					}
					long num14 = __Rewind.Opaque<long>("__undefined()") + 8L;
					int num15 = 0;
					while (true)
					{
						ulong num16 = (ulong)(num14 + (long)(uint)num15 * 16L);
						if (__Rewind.Opaque<long>("__load8((t122 + -8L))") == __Rewind.Opaque<long>("__klass()"))
						{
							break;
						}
						long num17 = num2 + -1L;
						int num18 = num15 + 1;
						if (num2 != 1L)
						{
							num2 = num17;
							num15 = num18;
							continue;
						}
						goto IL_029e;
					}
				}
				else
				{
					TimeSpan totalTimePlayed = original.TotalTimePlayed;
					if (!(totalTimePlayed >= unmerged.TotalTimePlayed))
					{
						if (__Rewind.Opaque<long>("__undefined()") == 0L)
						{
							goto IL_033b;
						}
						long num19 = __Rewind.Opaque<long>("__undefined()") + 8L;
						int num20 = 0;
						while (true)
						{
							ulong num21 = (ulong)(num19 + (long)(uint)num20 * 16L);
							if (__Rewind.Opaque<long>("__load8((t143 + -8L))") == __Rewind.Opaque<long>("__klass()"))
							{
								break;
							}
							long num22 = num6 + -1L;
							int num23 = num20 + 1;
							if (num6 != 1L)
							{
								num6 = num22;
								num20 = num23;
								continue;
							}
							goto IL_033b;
						}
						goto IL_034b;
					}
					if (__Rewind.Opaque<long>("__undefined()") == 0L)
					{
						goto IL_029e;
					}
					long num24 = __Rewind.Opaque<long>("__undefined()") + 8L;
					int num25 = 0;
					while (true)
					{
						ulong num26 = (ulong)(num24 + (long)(uint)num25 * 16L);
						if (__Rewind.Opaque<long>("__load8((t137 + -8L))") == __Rewind.Opaque<long>("__klass()"))
						{
							break;
						}
						long num27 = num4 + -1L;
						int num28 = num25 + 1;
						if (num4 != 1L)
						{
							num4 = num27;
							num25 = num28;
							continue;
						}
						goto IL_029e;
					}
				}
				goto IL_036b;
				IL_036b:
				long num29 = __Rewind.Opaque<long>("__load8(m28)");
				long num30 = __Rewind.Opaque<long>("__load8((m28 + 8L))");
				ISavedGameMetadata savedGameMetadata = original;
				goto IL_0387;
				IL_034b:
				num29 = __Rewind.Opaque<long>("__load8(m74)");
				num30 = __Rewind.Opaque<long>("__load8((m74 + 8L))");
				savedGameMetadata = unmerged;
				goto IL_0387;
				IL_033b:
				num7 = __Rewind.Opaque<long>("__interfaceentry()");
				goto IL_034b;
				IL_029e:
				num5 = __Rewind.Opaque<long>("__interfaceentry()");
				goto IL_036b;
				IL_0387:
				__Rewind.Effect("__call_indirect(m96, resolver, m97, m98, m96)");
			};
			ConflictCallback conflictCallback2 = ToOnGameThread(conflictCallback);
			if (IsValidFilename(filename))
			{
				InternalOpen(filename, source, resolutionStrategy, prefetchDataOnConflict: false, conflictCallback2, completedCallback);
				return;
			}
			GooglePlayGames.OurUtils.Logger.e("Received invalid filename: " + filename);
			Action<SavedGameRequestStatus, ISavedGameMetadata> action = completedCallback;
			num = (num & -4294967296L) | 0xFFFFFFFCL;
			action((SavedGameRequestStatus)__Rewind.Opaque<int>("__frame()"), null);
		}

		public void OpenWithManualConflictResolution(string filename, DataSource source, bool prefetchDataOnConflict, ConflictCallback conflictCallback, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%3084 Add)");
			long num = 0L;
			Misc.CheckNotNull(filename);
			Misc.CheckNotNull(conflictCallback);
			Misc.CheckNotNull(completedCallback);
			ConflictCallback conflictCallback2 = ToOnGameThread(conflictCallback);
			Action<SavedGameRequestStatus, ISavedGameMetadata> action = ToOnGameThread(completedCallback);
			if (IsValidFilename(filename))
			{
				InternalOpen(filename, source, ConflictResolutionStrategy.UseManual, prefetchDataOnConflict, conflictCallback2, action);
				return;
			}
			GooglePlayGames.OurUtils.Logger.e("Received invalid filename: " + filename);
			num = (num & -4294967296L) | 0xFFFFFFFCL;
			action((SavedGameRequestStatus)__Rewind.Opaque<int>("__frame()"), null);
		}

		private void InternalOpen(string filename, DataSource source, ConflictResolutionStrategy resolutionStrategy, bool prefetchDataOnConflict, ConflictCallback conflictCallback, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback)
		{
			ConflictResolutionStrategy conflictResolutionStrategy = resolutionStrategy;
			int num = ((4u < (uint)conflictResolutionStrategy) ? 3 : (conflictResolutionStrategy switch
			{
				ConflictResolutionStrategy.UseLongestPlaytime => 1, 
				ConflictResolutionStrategy.UseManual => -1, 
				ConflictResolutionStrategy.UseLastKnownGood => 2, 
				_ => 3, 
			}));
			AndroidJavaObject androidJavaObject = mSnapshotsClient;
			object[] array = new object[3] { filename, true, null };
			int num2 = num;
			array[2] = num2;
			androidJavaObject.Call<AndroidJavaObject>("open", array);
			Exception ex = null;
			Exception ex2 = ex;
			Exception ex4;
			try
			{
				Action<SavedGameRequestStatus, ISavedGameMetadata> action2 = default;
				Action<AndroidJavaObject> callback = (AndroidJavaObject dataOrConflict) =>
				{
					//IL_01d2: Expected I8, but got Obj
					__Rewind.Note("4 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on; Frame value used as data (%12224 Add)");
					long num3 = 0L;
					long num4 = 0L;
					dataOrConflict.Call<bool>("isConflict", Array.Empty<object>());
					if ((byte)num3 != 0)
					{
						dataOrConflict.Call<AndroidJavaObject>("getConflict", Array.Empty<object>());
						__Rewind.Opaque<AndroidJavaObject>("__receiver(local25)").Call<AndroidJavaObject>("getSnapshot", Array.Empty<object>());
						AndroidSnapshotMetadata androidSnapshotMetadata = new AndroidSnapshotMetadata(__Rewind.Reference<AndroidJavaObject>(num3));
						__Rewind.Opaque<AndroidJavaObject>("__receiver(local25)").Call<AndroidJavaObject>("getConflictingSnapshot", Array.Empty<object>());
						AndroidSnapshotMetadata androidSnapshotMetadata2 = new AndroidSnapshotMetadata(__Rewind.Reference<AndroidJavaObject>(num3));
						AndroidSavedGameClient androidSavedGameClient = this;
						AndroidJavaObject snapshotClient = androidSavedGameClient.mSnapshotsClient;
						Action retryOpen = () =>
						{
							InternalOpen(filename, source, resolutionStrategy, prefetchDataOnConflict, conflictCallback, completedCallback);
						};
						Action<SavedGameRequestStatus, ISavedGameMetadata> completeCallback = completedCallback;
						AndroidConflictResolver resolver = new AndroidConflictResolver(androidSavedGameClient, snapshotClient, __Rewind.Reference<AndroidJavaObject>(num3), androidSnapshotMetadata, androidSnapshotMetadata2, completeCallback, retryOpen);
						androidSnapshotMetadata.JavaContents.Call<byte[]>("readFully", Array.Empty<object>());
						androidSnapshotMetadata2.JavaContents.Call<byte[]>("readFully", Array.Empty<object>());
						ConflictCallback conflictCallback2 = conflictCallback;
						conflictCallback2(resolver, androidSnapshotMetadata, __Rewind.Reference<byte[]>(num3), androidSnapshotMetadata2, __Rewind.Reference<byte[]>(num3));
						return;
					}
					dataOrConflict.Call<AndroidJavaObject>("getData", Array.Empty<object>());
					num3 = 0L;
					long num5 = num3;
					Exception ex6;
					try
					{
						__Rewind.Opaque<AndroidJavaObject>("__receiver(local25)").Call<AndroidJavaObject>("freeze", Array.Empty<object>());
						action2 = completedCallback;
						AndroidSnapshotMetadata arg = new AndroidSnapshotMetadata(__Rewind.Reference<AndroidJavaObject>(num4));
						num4 = (num4 & -4294967296L) | 1L;
						action2((SavedGameRequestStatus)__Rewind.Opaque<int>("__frame()"), arg);
					}
					catch (Exception ex5)
					{
						num3 = 0L;
						ex6 = ex5;
						goto IL_01db;
					}
					ex6 = null;
					goto IL_01db;
					IL_01db:
					if (num5 != 0L)
					{
						__Rewind.Reference<IDisposable>(num5).Dispose();
					}
					if (ex6 == null)
					{
						return;
					}
					throw ex6;
				};
				AndroidTaskUtils.AddOnSuccessListener((AndroidJavaObject)(object)ex, callback);
				Action<AndroidJavaObject> callback2 = (AndroidJavaObject exception) =>
				{
					__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%2617 Add)");
					long bits = 0L;
					long num3 = 0L;
					exception.Call<string>("toString", Array.Empty<object>());
					GooglePlayGames.OurUtils.Logger.d("InternalOpen has failed: " + __Rewind.Reference<string>(bits));
					bool flag = mAndroidClient.IsAuthenticated();
					Action<SavedGameRequestStatus, ISavedGameMetadata> action3 = completedCallback;
					num3 = (num3 & 0xFFFFFFFFL) | (long)(((ulong)(uint)(flag ? (-2) : (-3)) & 0xFFFFFFFFuL) << 32);
					action3((SavedGameRequestStatus)__Rewind.Opaque<int>("__frame()"), null);
				};
				AddOnFailureListenerWithSignOut((AndroidJavaObject)(object)ex2, callback2);
			}
			catch (Exception ex3)
			{
				ex = ex3;
				ex4 = ex3;
				goto IL_010b;
			}
			ex4 = null;
			goto IL_010b;
			IL_010b:
			((IDisposable)ex2)?.Dispose();
			if (ex4 == null)
			{
				return;
			}
			throw ex4;
		}

		public void ReadBinaryData(ISavedGameMetadata metadata, Action<SavedGameRequestStatus, byte[]> completedCallback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%4076 Add)");
			long num = 0L;
			Misc.CheckNotNull(metadata);
			Misc.CheckNotNull(completedCallback);
			Action<SavedGameRequestStatus, byte[]> action = ToOnGameThread(completedCallback);
			string msg;
			long bits;
			if (metadata == null || !(metadata is AndroidSnapshotMetadata) || !(metadata is AndroidSnapshotMetadata))
			{
				msg = "Encountered metadata that was not generated by this ISavedGameClient";
			}
			else
			{
				if (((AndroidSnapshotMetadata)metadata).IsOpen)
				{
					((AndroidSnapshotMetadata)metadata).JavaContents.Call<byte[]>("readFully", Array.Empty<object>());
					if (num == 0L)
					{
						goto IL_0059;
					}
					num = (num & -4294967296L) | 1L;
					bits = num;
					goto IL_007a;
				}
				msg = "This method requires an open ISavedGameMetadata.";
			}
			GooglePlayGames.OurUtils.Logger.e(msg);
			goto IL_0059;
			IL_0059:
			num = (num & -4294967296L) | 0xFFFFFFFCL;
			bits = 0L;
			goto IL_007a;
			IL_007a:
			action((SavedGameRequestStatus)__Rewind.Opaque<int>("__frame()"), __Rewind.Reference<byte[]>(bits));
		}

		public void ShowSelectSavedGameUI(string uiTitle, uint maxDisplayedSavedGames, bool showCreateSaveUI, bool showDeleteSaveUI, Action<SelectUIStatus, ISavedGameMetadata> callback)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%2365 Add)");
			long num = 0L;
			Misc.CheckNotNull(uiTitle);
			Misc.CheckNotNull(callback);
			Action<SelectUIStatus, ISavedGameMetadata> action = ToOnGameThread(callback);
			if (maxDisplayedSavedGames != 0)
			{
				AndroidHelperFragment.ShowSelectSnapshotUI(showCreateSaveUI, showDeleteSaveUI, (int)maxDisplayedSavedGames, uiTitle, action);
				return;
			}
			GooglePlayGames.OurUtils.Logger.e("maxDisplayedSavedGames must be greater than 0");
			num = (num & -4294967296L) | 0xFFFFFFFCL;
			action((SelectUIStatus)__Rewind.Opaque<int>("__frame()"), null);
		}

		public void CommitUpdate(ISavedGameMetadata metadata, SavedGameMetadataUpdate updateForMetadata, byte[] updatedBinaryData, Action<SavedGameRequestStatus, ISavedGameMetadata> callback)
		{
			__Rewind.Note("3 part(s) of this method were not recovered: Frame value used as data (%12527 Add); a reference stored over the fields of a struct; Frame value used as data (%12530 Add)");
			SavedGameMetadataUpdate savedGameMetadataUpdate = default;
			Misc.CheckNotNull(metadata);
			Misc.CheckNotNull(updatedBinaryData);
			Misc.CheckNotNull(callback);
			callback = ToOnGameThread(callback);
			string msg;
			if (metadata == null || !(metadata is AndroidSnapshotMetadata) || !(metadata is AndroidSnapshotMetadata))
			{
				msg = "Encountered metadata that was not generated by this ISavedGameClient";
			}
			else
			{
				if (((AndroidSnapshotMetadata)metadata).IsOpen)
				{
					AndroidJavaObject javaContents = ((AndroidSnapshotMetadata)metadata).JavaContents;
					javaContents.Call<bool>("writeBytes", new object[1] { updatedBinaryData });
					if (!savedGameMetadataUpdate.IsDescriptionUpdated)
					{
						GooglePlayGames.OurUtils.Logger.e("This method requires an open ISavedGameMetadata.");
						Action<SavedGameRequestStatus, ISavedGameMetadata> action = callback;
						action((SavedGameRequestStatus)__Rewind.Opaque<int>("__frame()"), null);
					}
					savedGameMetadataUpdate = updateForMetadata;
					SavedGameMetadataUpdate update = savedGameMetadataUpdate;
					AndroidJavaObject androidJavaObject = AsMetadataChange(update);
					AndroidJavaObject androidJavaObject2 = mSnapshotsClient;
					AndroidJavaObject androidJavaObject3 = androidJavaObject;
					savedGameMetadataUpdate.mDescriptionUpdated = false;
					try
					{
						androidJavaObject2.Call<AndroidJavaObject>("commitAndClose", new object[2]
						{
							((AndroidSnapshotMetadata)metadata).JavaSnapshot,
							androidJavaObject3
						});
						Exception ex = null;
						Exception ex2 = ex;
						Exception ex4;
						try
						{
							Action<AndroidJavaObject> callback2 = (AndroidJavaObject snapshotMetadata) =>
							{
								__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%1401 Add)");
								long num = 0L;
								Debug.Log("commitAndClose.succeed");
								Action<SavedGameRequestStatus, ISavedGameMetadata> action3 = callback;
								AndroidSnapshotMetadata arg = new AndroidSnapshotMetadata(snapshotMetadata, null);
								num = (num & 0xFFFFFFFFL) | 0x100000000L;
								action3((SavedGameRequestStatus)__Rewind.Opaque<int>("__frame()"), arg);
							};
							AndroidTaskUtils.AddOnSuccessListener((AndroidJavaObject)(object)ex, disposeResult: false, callback2);
							Action<AndroidJavaObject> callback3 = (AndroidJavaObject exception) =>
							{
								__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%2618 Add)");
								long bits = 0L;
								long num = 0L;
								exception.Call<string>("toString", Array.Empty<object>());
								Debug.Log("commitAndClose.failed: " + __Rewind.Reference<string>(bits));
								bool flag = mAndroidClient.IsAuthenticated();
								Action<SavedGameRequestStatus, ISavedGameMetadata> action3 = callback;
								num = (num & 0xFFFFFFFFL) | (long)(((ulong)(uint)(flag ? (-2) : (-3)) & 0xFFFFFFFFuL) << 32);
								action3((SavedGameRequestStatus)__Rewind.Opaque<int>("__frame()"), null);
							};
							AddOnFailureListenerWithSignOut((AndroidJavaObject)(object)ex2, callback3);
						}
						catch (Exception ex3)
						{
							ex = ex3;
							ex4 = ex3;
							goto IL_01b7;
						}
						ex4 = null;
						goto IL_01b7;
						IL_01b7:
						((IDisposable)ex2)?.Dispose();
						if (ex4 != null)
						{
							throw ex4;
						}
					}
					catch (Exception ex5)
					{
						savedGameMetadataUpdate.mDescriptionUpdated = false;
					}
					((IDisposable)androidJavaObject3)?.Dispose();
					bool isDescriptionUpdated = savedGameMetadataUpdate.IsDescriptionUpdated;
					if ((isDescriptionUpdated ? 1L : 0L) == 0L)
					{
						return;
					}
					throw __Rewind.Reference<Exception>(isDescriptionUpdated ? 1L : 0L);
				}
				msg = "This method requires an open ISavedGameMetadata.";
			}
			GooglePlayGames.OurUtils.Logger.e(msg);
			Action<SavedGameRequestStatus, ISavedGameMetadata> action2 = callback;
			action2((SavedGameRequestStatus)__Rewind.Opaque<int>("__frame()"), null);
		}

		public void FetchAllSavedGames(DataSource source, Action<SavedGameRequestStatus, List<ISavedGameMetadata>> callback)
		{
			Misc.CheckNotNull(callback);
			callback = ToOnGameThread(callback);
			AndroidJavaObject androidJavaObject = mSnapshotsClient;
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
					//IL_00eb: Expected I8, but got Obj
					__Rewind.Note("5 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on; Frame value used as data (%10329 Add)");
					long num = 0L;
					long bits = 0L;
					annotatedData.Call<AndroidJavaObject>("get", Array.Empty<object>());
					Exception ex5 = null;
					Exception ex6 = ex5;
					try
					{
						__Rewind.Opaque<AndroidJavaObject>("__receiver(local48)").Call<int>("getCount", Array.Empty<object>());
						int num2 = (int)num;
						List<ISavedGameMetadata> list = new List<ISavedGameMetadata>();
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
									__Rewind.Opaque<AndroidJavaObject>("__receiver(local51)").Call<AndroidJavaObject>("freeze", Array.Empty<object>());
									AndroidSnapshotMetadata item = new AndroidSnapshotMetadata(__Rewind.Reference<AndroidJavaObject>(bits), null);
									list.Add(item);
								}
								catch (Exception ex7)
								{
									num = 0L;
									ex8 = ex7;
									goto IL_00f4;
								}
								ex8 = null;
								goto IL_00f4;
								IL_00f4:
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
						Action<SavedGameRequestStatus, List<ISavedGameMetadata>> action = callback;
						num = (num & -4294967296L) | 1L;
						action((SavedGameRequestStatus)__Rewind.Opaque<int>("__frame()"), list);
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
					__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%3184 Add)");
					long bits = 0L;
					long num = 0L;
					exception.Call<string>("toString", Array.Empty<object>());
					GooglePlayGames.OurUtils.Logger.d("FetchAllSavedGames failed: " + __Rewind.Reference<string>(bits));
					bool flag2 = mAndroidClient.IsAuthenticated();
					Action<SavedGameRequestStatus, List<ISavedGameMetadata>> action = callback;
					List<ISavedGameMetadata> arg = new List<ISavedGameMetadata>();
					int num2 = (flag2 ? (-2) : (-3));
					num = (num & 0xFFFFFFFFL) | (long)(((ulong)(uint)num2 & 0xFFFFFFFFuL) << 32);
					action((SavedGameRequestStatus)__Rewind.Opaque<int>("__frame()"), arg);
				};
				AddOnFailureListenerWithSignOut((AndroidJavaObject)(object)ex2, callback3);
			}
			catch (Exception ex3)
			{
				ex = ex3;
				ex4 = ex3;
				goto IL_00ab;
			}
			ex4 = null;
			goto IL_00ab;
			IL_00ab:
			((IDisposable)ex2)?.Dispose();
			if (ex4 == null)
			{
				return;
			}
			throw ex4;
		}

		public void Delete(ISavedGameMetadata metadata)
		{
			long num = 0L;
			AndroidSnapshotMetadata androidSnapshotMetadata = ((metadata != null && metadata is AndroidSnapshotMetadata) ? (metadata as AndroidSnapshotMetadata) : null);
			Misc.CheckNotNull(androidSnapshotMetadata);
			AndroidJavaObject androidJavaObject = mSnapshotsClient;
			androidJavaObject.Call<AndroidJavaObject>("delete", new object[1] { androidSnapshotMetadata.JavaMetadata });
			if (num != 0L)
			{
				__Rewind.Reference<IDisposable>(num).Dispose();
			}
		}

		private void AddOnFailureListenerWithSignOut(AndroidJavaObject task, Action<AndroidJavaObject> callback)
		{
			Action<AndroidJavaObject> callback2 = (AndroidJavaObject exception) =>
			{
				long num = 0L;
				exception.Call<int>("getStatusCode", Array.Empty<object>());
				int num2 = (int)((ulong)num >> 32);
				if (num2 == 26502 || num2 == 4)
				{
					mAndroidClient.SignOut();
				}
				Action<AndroidJavaObject> action = callback;
				action(exception);
			};
			AndroidTaskUtils.AddOnFailureListener(task, callback2);
		}

		private ConflictCallback ToOnGameThread(ConflictCallback conflictCallback)
		{
			return (IConflictResolver resolver, ISavedGameMetadata original, byte[] originalData, ISavedGameMetadata unmerged, byte[] unmergedData) =>
			{
				GooglePlayGames.OurUtils.Logger.d("Invoking conflict callback");
				Action action = () =>
				{
					ConflictCallback conflictCallback2 = conflictCallback;
					conflictCallback2(resolver, original, originalData, unmerged, unmergedData);
				};
				PlayGamesHelperObject.RunOnGameThread(action);
			};
		}

		internal static bool IsValidFilename(string filename)
		{
			if (filename != null)
			{
				return ValidFilenameRegex.IsMatch(filename);
			}
			return false;
		}

		private static AndroidJavaObject AsMetadataChange(SavedGameMetadataUpdate update)
		{
			//IL_01f1: Expected I8, but got Obj
			//IL_0214: Expected I8, but got I4
			Exception result = null;
			Exception ex = null;
			object[] args = Array.Empty<object>();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.google.android.gms.games.snapshot.SnapshotMetadataChange$Builder", args);
			AndroidJavaObject androidJavaObject2 = androidJavaObject;
			bool isCoverImageUpdated = update.IsCoverImageUpdated;
			Exception ex2 = null;
			try
			{
				if (!isCoverImageUpdated)
				{
					goto IL_017d;
				}
				AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.graphics.BitmapFactory");
				AndroidJavaClass androidJavaClass2 = androidJavaClass;
				ex = null;
				long bits;
				int num5;
				try
				{
					object[] array = new object[3] { update.UpdatedPngCoverImage, null, null };
					int num = 0;
					array[1] = num;
					int num2 = update.UpdatedPngCoverImage.Length;
					array[2] = num2;
					androidJavaClass.CallStatic<AndroidJavaObject>("decodeByteArray", array);
					Exception ex3 = null;
					Exception ex4 = ex3;
					Exception ex6;
					long num3;
					int num4;
					try
					{
						androidJavaObject2.Call<AndroidJavaObject>("setCoverImage", new object[1] { ex4 });
						if (num != 0)
						{
							__Rewind.Reference<IDisposable>(num).Dispose();
						}
					}
					catch (Exception ex5)
					{
						ex3 = ex5;
						ex6 = ex5;
						num3 = 0L;
						num4 = 0;
						goto IL_0103;
					}
					ex6 = null;
					num3 = num;
					num4 = 2;
					goto IL_0103;
					IL_0103:
					((IDisposable)ex4)?.Dispose();
					if (ex6 != null)
					{
						throw ex6;
					}
					bits = num3;
					num5 = num4;
				}
				catch (Exception ex7)
				{
					ex = ex7;
					bits = 0L;
					num5 = 0;
				}
				((IDisposable)androidJavaClass2)?.Dispose();
				if (ex != null)
				{
					throw ex;
				}
				if ((num5 | 2) == 2)
				{
					goto IL_017d;
				}
				result = __Rewind.Reference<Exception>(bits);
				goto end_IL_002c;
				IL_017d:
				if (update.IsDescriptionUpdated)
				{
					androidJavaObject2.Call<AndroidJavaObject>("setDescription", new object[1] { update.UpdatedDescription });
					((IDisposable)ex)?.Dispose();
				}
				if (update.IsPlayedTimeUpdated)
				{
					object[] array2 = new object[1];
					_ = update.UpdatedPlayedTime.Value;
					TimeSpan timeSpan = update.UpdatedPlayedTime.Value;
					TimeSpan timeSpan2 = timeSpan;
					double totalMilliseconds = timeSpan2.TotalMilliseconds;
					int num2 = (int)Convert.ToInt64(totalMilliseconds);
					array2[0] = (long)num2;
					androidJavaObject2.Call<AndroidJavaObject>("setPlayedTimeMillis", array2);
					((IDisposable)ex)?.Dispose();
				}
				androidJavaObject2.Call<AndroidJavaObject>("build", Array.Empty<object>());
				goto IL_0277;
				end_IL_002c:;
			}
			catch (Exception ex8)
			{
				ex2 = ex8;
			}
			goto IL_027c;
			IL_0277:
			result = ex;
			goto IL_027c;
			IL_027c:
			((IDisposable)androidJavaObject2)?.Dispose();
			if (ex2 == null)
			{
				return (AndroidJavaObject)(object)result;
			}
			throw ex2;
		}

		private static Action<T1, T2> ToOnGameThread<T1, T2>(Action<T1, T2> toConvert)
		{
			__c__DisplayClass17_0<T1, T2> CS_8__locals4 = new __c__DisplayClass17_0<T1, T2>();
			CS_8__locals4.toConvert = toConvert;
			return (T1 val1, T2 val2) =>
			{
				__c__DisplayClass17_1<T1, T2> CS_8__locals7 = (__c__DisplayClass17_1<T1, T2>)FormatterServices.GetUninitializedObject(typeof(__c__DisplayClass17_1<T1, T2>));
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

		static AndroidSavedGameClient()
		{
			Regex validFilenameRegex = new Regex("\\A[a-zA-Z0-9-._~]{1,100}\\Z");
			ValidFilenameRegex = validFilenameRegex;
		}
	}
}
