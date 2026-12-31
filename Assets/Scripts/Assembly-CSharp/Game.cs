using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using VG.Utilites;
using UnityEngine.UI;

public class Game : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	private sealed class __c
	{
		public static readonly __c __9_ef16a332b11a;

		public static UnityAction __9__46_0;

		public static UnityAction __9__46_1;

		public static Action<PlayerData> __9__47_1;

		public static Func<Stickman, bool> __9__48_0;

		public static Action<PlayerData> __9__48_5;

		public static Action<PlayerData> __9__48_6;

		public static Action<PlayerData> __9__48_14;

		public static Action<PlayerData> __9__48_15;

		public static Action<PlayerData> __9__48_16;

		public static Action<PlayerData> __9__48_17;

		public static Action<PlayerData> __9__48_7;

		public static Action<PlayerData> __9__48_8;

		public static Action<PlayerData> __9__48_9;

		public static Action<PlayerData> __9__48_10;

		public static Action<PlayerData> __9__48_18;

		public static Action<PlayerData> __9__48_19;

		public static Action<PlayerData> __9__48_20;

		public static Action<PlayerData> __9__48_21;

		public static Action<PlayerData> __9__48_11;

		public static Action<PlayerData> __9__48_12;

		public static Action<PlayerData> __9__48_13;

		public static Func<Stickman, bool> __9__67_0;

		public static Func<Stickman, int> __9__67_1;

		public static Func<Stickman, bool> __9__72_0;

		public static Func<Stickman, bool> __9__76_0;

		public static Func<Stickman, float> __9__76_1;

		public static Func<Stickman, float> __9__76_2;

		public static Func<Stickman, float> __9__76_3;

		public static Func<Stickman, float> __9__76_4;

		public static Func<Stickman, bool> __9__78_0;

		static __c()
		{
			__c obj = new __c();
			__9_ef16a332b11a = obj;
		}

		internal void Awake__b__46_0()
		{
			SceneManager.LoadScene(1);
		}

		internal void Awake__b__46_1()
		{
			SceneManager.LoadScene(2);
		}

		internal void Start__b__47_1(PlayerData data)
		{
			data.RPGLastLevel = App.CurrentLevel;
		}

		internal bool Update__b__48_0(Stickman s)
		{
			if (s.IsPlayer)
			{
				return false;
			}
			return 0 < s.CurrentHealth;
		}

		internal void Update__b__48_5(PlayerData data)
		{
			data.SetCoopLevelStars(App.CurrentCampaign, App.CurrentLevel, 0);
		}

		internal void Update__b__48_6(PlayerData data)
		{
			data.SetCoopLevelStars(App.CurrentCampaign, App.CurrentLevel, 1);
		}

		internal void Update__b__48_14(PlayerData data)
		{
			data.SetCoopLevelStars(App.CurrentCampaign, App.CurrentLevel, 2);
		}

		internal void Update__b__48_15(PlayerData data)
		{
			data.SetCoopLevelStars(App.CurrentCampaign, App.CurrentLevel, 2);
		}

		internal void Update__b__48_16(PlayerData data)
		{
			data.SetCoopLevelStars(App.CurrentCampaign, App.CurrentLevel, 2);
		}

		internal void Update__b__48_17(PlayerData data)
		{
			data.SetCoopLevelStars(App.CurrentCampaign, App.CurrentLevel, 2);
		}

		internal void Update__b__48_7(PlayerData data)
		{
			data.OpenedCoopLevel = App.CurrentLevel;
		}

		internal void Update__b__48_8(PlayerData data)
		{
			data.OpenedCoopCampaign = App.CurrentCampaign + 1;
			data.OpenedCoopLevel = 0;
		}

		internal void Update__b__48_9(PlayerData data)
		{
			data.SetLevelStars(App.CurrentCampaign, App.CurrentLevel, 0);
		}

		internal void Update__b__48_10(PlayerData data)
		{
			data.SetLevelStars(App.CurrentCampaign, App.CurrentLevel, 1);
		}

		internal void Update__b__48_18(PlayerData data)
		{
			data.SetLevelStars(App.CurrentCampaign, App.CurrentLevel, 2);
		}

		internal void Update__b__48_19(PlayerData data)
		{
			data.SetLevelStars(App.CurrentCampaign, App.CurrentLevel, 2);
		}

		internal void Update__b__48_20(PlayerData data)
		{
			data.SetLevelStars(App.CurrentCampaign, App.CurrentLevel, 2);
		}

		internal void Update__b__48_21(PlayerData data)
		{
			data.SetLevelStars(App.CurrentCampaign, App.CurrentLevel, 2);
		}

		internal void Update__b__48_11(PlayerData data)
		{
			data.OpenedLevel = App.CurrentLevel;
		}

		internal void Update__b__48_12(PlayerData data)
		{
			data.OpenedCampaign = App.CurrentCampaign + 1;
			data.OpenedLevel = 0;
		}

		internal void Update__b__48_13(PlayerData data)
		{
			data.RPGOpenedLevel = App.CurrentLevel;
			data.RPGLastLevel = App.CurrentLevel;
		}

		internal bool ActivateBooster__b__67_0(Stickman s)
		{
			return !s.IsPlayer;
		}

		internal int ActivateBooster__b__67_1(Stickman s)
		{
			return s.CurrentHealth;
		}

		internal bool CompleteLevel__b__72_0(Stickman s)
		{
			return !s.IsPlayer;
		}

		internal bool CameraUpdate__b__76_0(Stickman s)
		{
			if (s.CurrentHealth >= 1)
			{
				return s.gameObject.activeSelf;
			}
			return false;
		}

		internal float CameraUpdate__b__76_1(Stickman s)
		{
			//IL_0008: Expected F4, but got VT
			return s.Position.x;
		}

		internal float CameraUpdate__b__76_2(Stickman s)
		{
			//IL_0008: Expected F4, but got VT
			return s.Position.y;
		}

		internal float CameraUpdate__b__76_3(Stickman s)
		{
			return s.Position.y;
		}

		internal float CameraUpdate__b__76_4(Stickman s)
		{
			return s.Position.y;
		}

		internal bool CpuControl__b__78_0(Stickman s)
		{
			if (s.IsPlayer)
			{
				return 0 < s.CurrentHealth;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Delayed__d__84 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int __1__state;

		private object __2__current;

		public float delay;

		public Action action;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return __2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return __2__current;
			}
		}

		[DebuggerHidden]
		public Delayed__d__84(int __1__state)
		{
			this.__1__state = __1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = __1__state;
			switch (num)
			{
				case 1:
					{
						Action action = this.action;
						__1__state = -1;
						action();
						break;
					}
				case 0:
					{
						float seconds = delay;
						__1__state = -1;
						WaitForSeconds waitForSeconds = new WaitForSeconds(seconds);
						__2__current = waitForSeconds;
						__1__state = 1;
						break;
					}
			}
			return num == 0;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			NotSupportedException ex = new NotSupportedException();
			throw ex;
		}
	}

	[CompilerGenerated]
	private sealed class RecordReplay__d__87 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int __1__state;

		private object __2__current;

		public Game __4__this;

		public float frequency;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return __2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return __2__current;
			}
		}

		[DebuggerHidden]
		public RecordReplay__d__87(int __1__state)
		{
			this.__1__state = __1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			__Rewind.Note("12 part(s) of this method were not recovered: return buffer location not recovered; Frame value used as data (%2525 Add); runtime helper Memcpy not translated; Frame value used as data (%2665 Add)");
			List<Stickman>.Enumerator enumerator = default;
			long bits = 0L;
			Game game = __4__this;
			List<BaseWeapon>.Enumerator enumerator2 = default;
			int num = __1__state;
			if (num != 1)
			{
				if (num != 0)
				{
					return false;
				}
				__1__state = -1;
				game._replayStartTime = Time.time;
			}
			else
			{
				__1__state = -1;
			}
			game._stickmen.GetEnumerator();
			List<Stickman>.Enumerator enumerator3 = enumerator;
			enumerator = game._stickmen.GetEnumerator();
			Exception ex2;
			while (true)
			{
				try
				{
					if (enumerator3.MoveNext())
					{
						__Rewind.Effect("__Memcpy(__frame(), &__frame()._current, sizeof(Stickman))");
						game.AddStickmanKey(__Rewind.Reference<Stickman>(bits));
						continue;
					}
				}
				catch (Exception list)
				{
					Exception ex = list;
					enumerator3.Dispose();
					if (ex == null)
					{
						goto IL_00e2;
					}
					ex2 = ex;
					break;
				}
				enumerator3.Dispose();
				goto IL_00e2;
			IL_00e2:
				game._deadStickmen.GetEnumerator();
				enumerator3 = enumerator;
				while (true)
				{
					try
					{
						if (enumerator3.MoveNext())
						{
							__Rewind.Effect("__Memcpy(__frame(), &__frame()._current, sizeof(Stickman))");
							if (__Rewind.Reference<UnityEngine.Object>(bits) != null)
							{
								game.AddStickmanKey(__Rewind.Reference<Stickman>(bits));
							}
							continue;
						}
					}
					catch (Exception ex3)
					{
						enumerator3.Dispose();
						if (ex3 == null)
						{
							goto IL_015d;
						}
						ex2 = ex3;
						break;
					}
					enumerator3.Dispose();
					goto IL_015d;
				IL_015d:
					game._weapons.GetEnumerator();
					while (true)
					{
						try
						{
							if (enumerator2.MoveNext())
							{
								__Rewind.Effect("__Memcpy(__frame(), &__frame()._current, sizeof(BaseWeapon))");
								if (__Rewind.Reference<UnityEngine.Object>(bits) != null)
								{
									game.AddWeaponKey(__Rewind.Reference<BaseWeapon>(bits));
								}
								continue;
							}
						}
						catch (Exception ex4)
						{
							enumerator2.Dispose();
							if (ex4 == null)
							{
								goto IL_01d1;
							}
							ex2 = ex4;
							break;
						}
						enumerator2.Dispose();
						goto IL_01d1;
					IL_01d1:
						_replayLength = Time.time - game._replayStartTime;
						float seconds = frequency;
						WaitForSeconds waitForSeconds = new WaitForSeconds(seconds);
						__2__current = waitForSeconds;
						__1__state = 1;
						return true;
					}
					break;
				}
				break;
			}
			throw ex2;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			NotSupportedException ex = new NotSupportedException();
			throw ex;
		}
	}

	[CompilerGenerated]
	private sealed class Start__d__47 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int __1__state;

		private object __2__current;

		public Game __4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return __2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return __2__current;
			}
		}

		[DebuggerHidden]
		public Start__d__47(int __1__state)
		{
			this.__1__state = __1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private unsafe bool MoveNext()
		{
			__Rewind.Note("46 part(s) of this method were not recovered: load: address without a typed base; indirect call through Val; return buffer location not recovered; Frame value used as data (%33289 Add)");
			double num = 0.0;
			long num2 = 0L;
			long bits = 0L;
			long num3 = 0L;
			Vector3 position = default;
			Vector3 position2 = default;
			Vector3 position3 = default;
			Exception ex = null;
			Game CS_8__locals201 = __4__this;
			List<StickmanTimeline>.Enumerator enumerator = default;
			List<WeaponTimeline>.Enumerator enumerator2 = default;
			int num4 = __1__state;
			int num5;
			if (num4 > 2)
			{
				if (4 >= num4)
				{
					if (num4 == 3)
					{
						__1__state = -1;
						goto IL_073a;
					}
					if (num4 != 4)
					{
						return false;
					}
					__1__state = -1;
					Text text = CS_8__locals201.Text;
					text.text = "2";
					Transform transform = CS_8__locals201.Text.transform;
					float x = Vector3.one.x;
					float y = Vector3.one.y;
					Vector3 localScale = new Vector3(x * 0.25f, y * 0.25f, Vector3.one.z * 0.25f);
					transform.localScale = localScale;
					Transform transform2 = CS_8__locals201.Text.transform;
					float x2 = Vector3.one.x;
					float y2 = Vector3.one.y;
					float z = Vector3.one.z;
					Vector3 endValue = new Vector3(x2 + x2, y2 + y2, z + z);
					transform2.DOScale(endValue, Time.timeScale * 0.5f).SetEase(Ease.OutExpo);
					float timeScale = Time.timeScale;
					WaitForSeconds waitForSeconds = new WaitForSeconds(timeScale);
					__2__current = waitForSeconds;
					num5 = 5;
				}
				else
				{
					if (num4 != 5)
					{
						if (num4 == 6)
						{
							__1__state = -1;
							Text text2 = CS_8__locals201.Text;
							string value = Sl.GetValue("GameGO!");
							text2.text = value;
							Transform transform3 = CS_8__locals201.Text.transform;
							float x3 = Vector3.one.x;
							float y3 = Vector3.one.y;
							Vector3 localScale2 = new Vector3(x3 * 0.25f, y3 * 0.25f, Vector3.one.z * 0.25f);
							transform3.localScale = localScale2;
							Transform transform4 = CS_8__locals201.Text.transform;
							float x4 = Vector3.one.x;
							float y4 = Vector3.one.y;
							Vector3 endValue2 = new Vector3(x4 * 5f, y4 * 5f, Vector3.one.z * 5f);
							transform4.DOScale(endValue2, 0.5f).SetUpdate(isIndependentUpdate: true).SetEase(Ease.OutExpo);
							CS_8__locals201.Text.DOFade(0f, 0.5f).SetEase(Ease.OutExpo);
							Transform transform5 = CS_8__locals201.transform;
							Vector3 one = Vector3.one;
							transform5.DOScale(one, Time.timeScale * 0.1f).SetEase(Ease.OutExpo);
							Button pause = CS_8__locals201.Pause;
							CS_8__locals201._isReady = true;
							pause.SetActive(isActive: true);
							TL.Play("GameButtonShow", CS_8__locals201.Pause.gameObject).SetUpdate(isIndependentUpdate: true);
							CS_8__locals201.StartCoroutine(CS_8__locals201.RecordReplay(1f / 30f));
							goto IL_0a1e;
						}
						return false;
					}
					__1__state = -1;
					Text text3 = CS_8__locals201.Text;
					text3.text = "1";
					Transform transform6 = CS_8__locals201.Text.transform;
					float x5 = Vector3.one.x;
					float y5 = Vector3.one.y;
					Vector3 localScale3 = new Vector3(x5 * 0.25f, y5 * 0.25f, Vector3.one.z * 0.25f);
					transform6.localScale = localScale3;
					Transform transform7 = CS_8__locals201.Text.transform;
					float x6 = Vector3.one.x;
					float y6 = Vector3.one.y;
					float z2 = Vector3.one.z;
					Vector3 endValue3 = new Vector3(x6 + x6, y6 + y6, z2 + z2);
					transform7.DOScale(endValue3, Time.timeScale * 0.5f).SetEase(Ease.OutExpo);
					float timeScale2 = Time.timeScale;
					WaitForSeconds waitForSeconds2 = new WaitForSeconds(timeScale2);
					__2__current = waitForSeconds2;
					num5 = 6;
				}
				goto IL_0f8c;
			}
			Text text4;
			string key;
			Text text7;
			string text8;
			if (num4 != 0)
			{
				if (num4 != 1)
				{
					if (num4 == 2)
					{
						__1__state = -1;
						PlayerPrefInt music = DeviceData.Music;
						if (music.Value >= 1)
						{
							CS_8__locals201.MusicBox.gameObject.SetActive(value: true);
						}
						if (App.GameType != GameType.Single)
						{
							GameType gameType = App.GameType;
							if (GameType.Versus >= gameType)
							{
								if (gameType == GameType.SingleEndless)
								{
									goto IL_0b57;
								}
								if (gameType == GameType.Versus)
								{
									text4 = CS_8__locals201.Text;
									key = "GameVS";
									goto IL_0b66;
								}
							}
							else
							{
								if (gameType == GameType.MultiEndless)
								{
									goto IL_0b57;
								}
								if (gameType == GameType.RPGMode)
								{
									Text text5 = CS_8__locals201.Text;
									string value2 = Sl.GetValue("level");
									string text6 = value2 + " " + (App.CurrentLevel + 1);
									if ((object)text5 == null)
									{
										goto IL_17e7;
									}
									text7 = text5;
									text8 = text6;
									goto IL_0b75;
								}
							}
							goto IL_0b80;
						}
						goto IL_073a;
					}
					return false;
				}
				__1__state = -1;
				goto IL_0929;
			}
			__1__state = -1;
			Transform transform8 = CS_8__locals201.MainMenu.transform;
			transform8.localScale = Vector3.zero;
			Transform transform9 = CS_8__locals201.NextLevel.transform;
			transform9.localScale = Vector3.zero;
			Text text9 = CS_8__locals201.Text;
			text9.text = "";
			CS_8__locals201.BestScore.gameObject.SetActive(value: false);
			CS_8__locals201._cameraZ = CS_8__locals201.MainCamera.transform.position.z;
			CS_8__locals201.GetComponent<AudioSource>();
			CS_8__locals201._audio = (AudioSource)(object)ex;
			if (App.Replay == null)
			{
				Time.timeScale = 0.01f;
			}
			Transform transform10 = CS_8__locals201.gameObject.transform;
			float x7 = Vector3.one.x;
			float y7 = Vector3.one.y;
			float z3 = Vector3.one.z;
			float timeScale3 = Time.timeScale;
			Vector3 localScale4 = new Vector3(x7 * timeScale3, y7 * timeScale3, z3 * timeScale3);
			transform10.localScale = localScale4;
			CS_8__locals201.Pause.SetActive(isActive: false);
			CS_8__locals201.Replay.SetActive(isActive: false);
			CS_8__locals201.OldTV.SetActive(value: false);
			CS_8__locals201.ReplayObjects.SetActive(value: false);
			CS_8__locals201.Money.gameObject.SetActive(value: false);
			CS_8__locals201.Exp.gameObject.SetActive(value: false);
			CS_8__locals201.MusicBox.gameObject.SetActive(value: false);
			if (App.Replay != null)
			{
				App.CreateArena(_arenaType);
				Transform transform11 = CS_8__locals201.transform;
				transform11.localScale = Vector3.one;
				CS_8__locals201.IsControlsAvailable = false;
				CS_8__locals201.Text.gameObject.SetActive(value: false);
				CS_8__locals201.OldTV.SetActive(value: true);
				CS_8__locals201.Replay.SetActive(isActive: true);
				TL.Play("GameButtonShow", CS_8__locals201.Replay.gameObject).SetDelay(0.35f).SetUpdate(isIndependentUpdate: true);
				CS_8__locals201.Replay.GetComponentInChildren<Text>();
				string value3 = Sl.GetValue("EXIT");
				long num6 = __Rewind.Opaque<long>("__load8(local344)");
				__Rewind.Effect("__call_indirect(__load8((t353 + 1512L)), local344, t352, __load8((t353 + 1520L)), 0L)");
				CS_8__locals201.ReplayObjects.SetActive(value: true);
				Slider.SliderEvent onValueChanged = CS_8__locals201.ReplaySpeedSlider.onValueChanged;
				UnityAction<float> call = (float f) =>
				{
					Transform transform24 = CS_8__locals201.transform;
					Vector3 localScale9 = new Vector3(Vector3.one.x * f, Vector3.one.y * f, Vector3.one.z * f);
					transform24.localScale = localScale9;
				};
				onValueChanged.AddListener(call);
				Slider replaySpeedSlider = CS_8__locals201.ReplaySpeedSlider;
				float timeScale4 = Time.timeScale;
				replaySpeedSlider.value = timeScale4;
				enumerator = App.Replay.StickmanTimelines.GetEnumerator();
				num = 0.0;
				try
				{
					while (enumerator.MoveNext())
					{
						__Rewind.Effect("__Memcpy(__frame(), &__frame()._current, sizeof(StickmanTimeline))");
						Stickman stickman = App.CreateStickman((StickmanType)__Rewind.Opaque<int>("__load4((local361 + 16L))"));
						stickman.SetHead(__Rewind.Opaque<int>("__load4((local361 + 20L))"));
						stickman.PrepareToReplay();
						stickman.gameObject.SetActive(value: false);
						CS_8__locals201._stickmen.Add(stickman);
					}
				}
				finally
				{
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
				}
				enumerator2 = App.Replay.WeaponTimelines.GetEnumerator();
				num = 0.0;
				try
				{
					while (enumerator2.MoveNext())
					{
						__Rewind.Effect("__Memcpy(__frame(), &__frame()._current, sizeof(WeaponTimeline))");
						BaseWeapon baseWeapon = App.CreateWeapon((WeaponType)__Rewind.Opaque<int>("__load4((local361 + 16L))"));
						baseWeapon.PrepareToReplay();
						baseWeapon.gameObject.SetActive(value: false);
						CS_8__locals201._weapons.Add(baseWeapon);
					}
				}
				finally
				{
					((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
				}
				goto IL_0a1e;
			}
			_campaignIsCompleted = false;
			PlayerPrefInt joystickPosition = DeviceData.JoystickPosition;
			switch (joystickPosition.Value)
			{
				case 0:
					{
						vJoystick player1Joystick3 = CS_8__locals201.Player1Joystick;
						CS_8__locals201.Player2Joystick.IsStatic = true;
						player1Joystick3.IsStatic = true;
						break;
					}
				case 1:
					{
						vJoystick player1Joystick4 = CS_8__locals201.Player1Joystick;
						CS_8__locals201.Player2Joystick.IsStatic = true;
						player1Joystick4.IsStatic = true;
						if ((App.GameType == GameType.Single || App.GameType == GameType.SingleEndless || App.GameType == GameType.RPGMode) && !App.IsCooperative)
						{
							CS_8__locals201.Player1Joystick.transform.parent.GetComponent<RectTransform>();
							CS_8__locals201.Player2Joystick.transform.parent.GetComponent<RectTransform>();
							Vector2 anchorMin = __Rewind.Opaque<RectTransform>("__receiver(local344)").anchorMin;
							__Rewind.Opaque<RectTransform>("__receiver(local344)").anchorMin = anchorMin;
							Vector2 anchorMax = __Rewind.Opaque<RectTransform>("__receiver(local344)").anchorMax;
							__Rewind.Opaque<RectTransform>("__receiver(local344)").anchorMax = anchorMax;
							Vector3 anchoredPosition3D = __Rewind.Opaque<RectTransform>("__receiver(local344)").anchoredPosition3D;
							__Rewind.Opaque<RectTransform>("__receiver(local344)").anchoredPosition3D = anchoredPosition3D;
							vJoystick player2Joystick = CS_8__locals201.Player2Joystick;
							vJoystick player1Joystick5 = CS_8__locals201.Player1Joystick;
							player1Joystick5.TouchArea = player2Joystick.TouchArea;
						}
						break;
					}
				case 2:
					{
						vJoystick player1Joystick = CS_8__locals201.Player1Joystick;
						CS_8__locals201.Player2Joystick.IsStatic = false;
						player1Joystick.IsStatic = false;
						if ((App.GameType == GameType.Single || App.GameType == GameType.SingleEndless || App.GameType == GameType.RPGMode) && !App.IsCooperative)
						{
							vJoystick player1Joystick2 = CS_8__locals201.Player1Joystick;
							float width = player1Joystick2.TouchArea.width;
							float width2 = width + width;
							Rect touchArea = player1Joystick2.TouchArea;
							touchArea.width = width2;
							player1Joystick2.TouchArea = touchArea;
						}
						break;
					}
			}
			if (App.GameType == GameType.Versus)
			{
				App.CreateArena(_arenaType = App.VersusSettings.Arena);
				CS_8__locals201.Player2Joystick.gameObject.SetActive(value: true);
				CS_8__locals201.Player1Stickman = App.CreateStickman(App.VersusSettings.P1Stickman);
				Vector3 position4 = new Vector3(-20f, 3f);
				CS_8__locals201.Player1Stickman.transform.position = position4;
				Stickman player1Stickman = CS_8__locals201.Player1Stickman;
				player1Stickman.IsPlayer = true;
				CS_8__locals201.GiveWeaponL(player1Stickman, App.VersusSettings.P1LeftWeapon);
				Stickman player1Stickman2 = CS_8__locals201.Player1Stickman;
				CS_8__locals201.GiveWeaponR(player1Stickman2, App.VersusSettings.P1RigthtWeapon);
				Stickman player1Stickman3 = CS_8__locals201.Player1Stickman;
				CS_8__locals201.AddStickman(player1Stickman3, App.VersusSettings.P1Stickman);
				CS_8__locals201.Player2Stickman = App.CreateStickman(App.VersusSettings.P2Stickman);
				Vector3 position5 = new Vector3(20f, 3f);
				CS_8__locals201.Player2Stickman.transform.position = position5;
				Stickman player2Stickman = CS_8__locals201.Player2Stickman;
				player2Stickman.IsPlayer = false;
				CS_8__locals201.GiveWeaponL(player2Stickman, App.VersusSettings.P2LeftWeapon);
				Stickman player2Stickman2 = CS_8__locals201.Player2Stickman;
				CS_8__locals201.GiveWeaponR(player2Stickman2, App.VersusSettings.P2RigthtWeapon);
				Stickman player2Stickman3 = CS_8__locals201.Player2Stickman;
				CS_8__locals201.AddStickman(player2Stickman3, App.VersusSettings.P2Stickman);
			}
			else
			{
				if (App.GameType == GameType.Single)
				{
					int campaignIndex = CS_8__locals201.CampaignIndex;
					if (campaignIndex >= 0)
					{
						App.CurrentCampaign = campaignIndex;
					}
					int levelIndex = CS_8__locals201.LevelIndex;
					if (levelIndex >= 0)
					{
						App.CurrentLevel = levelIndex;
					}
					SortedList<int, Campaign> sortedList;
					if (App.IsCooperative)
					{
						SortedList<int, Campaign> coopCampaigns = App.CoopCampaigns;
						sortedList = coopCampaigns;
					}
					else
					{
						SortedList<int, Campaign> campaigns = App.Campaigns;
						sortedList = campaigns;
					}
					num3 = (num3 & -4294967296L) | (long)((ulong)(uint)App.CurrentCampaign & 0xFFFFFFFFuL);
					_ = sortedList[(int)__Rewind.Opaque<long>("__frame()")];
					CS_8__locals201._campaign = (Campaign)(object)ex;
					Campaign campaign = CS_8__locals201._campaign;
					List<Level> levels = campaign.Levels;
					_ = levels[App.CurrentLevel];
					CS_8__locals201._level = (Level)(object)ex;
					App.CreateArena(_arenaType = CS_8__locals201._level.ArenaType);
					GameObject gameObject = CS_8__locals201.Player2Joystick.gameObject;
					gameObject.SetActive(App.IsCooperative);
					CS_8__locals201.Player1Stickman = App.CreateStickman(CS_8__locals201._level.Player1.Type);
					Transform transform12 = CS_8__locals201.Player1Stickman.transform;
					StickmanDesc player = CS_8__locals201._level.Player1;
					Vector3 position6 = new Vector3(player.Position.x, player.Position.y);
					transform12.position = position6;
					Stickman player1Stickman4 = CS_8__locals201.Player1Stickman;
					player1Stickman4.IsPlayer = true;
					Campaign campaign2 = CS_8__locals201._campaign;
					float healthModifier = CS_8__locals201._level.Player1.HealthModifier;
					player1Stickman4.Health = Mathf.RoundToInt(campaign2.PlayerHealthModifier * (float)player1Stickman4.Health * healthModifier);
					CS_8__locals201.GiveWeaponL(CS_8__locals201.Player1Stickman, CS_8__locals201._level.Player1.LeftWeapon);
					CS_8__locals201.GiveWeaponR(CS_8__locals201.Player1Stickman, CS_8__locals201._level.Player1.RightWeapon);
					CS_8__locals201.AddStickman(CS_8__locals201.Player1Stickman, CS_8__locals201._level.Player1.Type);
					if (App.IsCooperative)
					{
						CS_8__locals201.Player2Stickman = App.CreateStickman(CS_8__locals201._level.Player2.Type);
						Transform transform13 = CS_8__locals201.Player2Stickman.transform;
						StickmanDesc player2 = CS_8__locals201._level.Player2;
						Vector3 position7 = new Vector3(player2.Position.x, player2.Position.y);
						transform13.position = position7;
						Stickman player2Stickman4 = CS_8__locals201.Player2Stickman;
						player2Stickman4.IsPlayer = true;
						Campaign campaign3 = CS_8__locals201._campaign;
						float healthModifier2 = CS_8__locals201._level.Player2.HealthModifier;
						player2Stickman4.Health = Mathf.RoundToInt(campaign3.PlayerHealthModifier * (float)player2Stickman4.Health * healthModifier2);
						CS_8__locals201.GiveWeaponL(CS_8__locals201.Player2Stickman, CS_8__locals201._level.Player2.LeftWeapon);
						CS_8__locals201.GiveWeaponR(CS_8__locals201.Player2Stickman, CS_8__locals201._level.Player2.RightWeapon);
						CS_8__locals201.AddStickman(CS_8__locals201.Player2Stickman, CS_8__locals201._level.Player2.Type);
					}
					Level level = CS_8__locals201._level;
					int num7 = 0;
					while (true)
					{
						List<StickmanDesc> enemies = level.Enemies;
						if (enemies.Count <= num7)
						{
							break;
						}
						_ = enemies[num7];
						Stickman stickman2 = App.CreateStickman((StickmanType)__Rewind.Opaque<int>("__load4((BitConverter.DoubleToInt64Bits(local344) + 16L))"));
						Transform transform14 = stickman2.transform;
						_ = CS_8__locals201._level.Enemies[num7];
						int num8 = __Rewind.Opaque<int>("__load4((BitConverter.DoubleToInt64Bits(local344) + 20L))");
						position.x = *(float*)(&num8);
						int num9 = __Rewind.Opaque<int>("__load4((BitConverter.DoubleToInt64Bits(local344) + 24L))");
						position.y = *(float*)(&num9);
						position.z = 0f;
						transform14.position = position;
						stickman2.IsPlayer = false;
						int health = stickman2.Health;
						float enemyHealthModifier = CS_8__locals201._campaign.EnemyHealthModifier;
						_ = CS_8__locals201._level.Enemies[num7];
						float num10 = enemyHealthModifier * (float)health;
						int num11 = __Rewind.Opaque<int>("__load4((BitConverter.DoubleToInt64Bits(local344) + 36L))");
						float num12 = num10 * *(float*)(&num11);
						double num13 = num12;
						double num14 = num13;
						double num15 = Math.Truncate(num14);
						num = num15;
						double num16 = ((!double.IsInfinity(num14)) ? (num14 - num15) : (0.0 / num14));
						double num17;
						byte b;
						double num18;
						if (!(0f <= num12))
						{
							if (num16 == -0.5)
							{
								num17 = num + -1.0;
								b = (byte)(long)num;
								goto IL_15ea;
							}
							num18 = Math.Ceiling(num13 + -0.5);
						}
						else
						{
							if (num16 == 0.5)
							{
								num17 = num + 1.0;
								b = (byte)(long)num;
								goto IL_15ea;
							}
							num18 = Math.Floor(num13 + 0.5);
						}
						goto IL_1640;
					IL_1640:
						stickman2.Health = ((num18 != 1.0 / 0.0) ? ((int)num18) : (-2147483648));
						_ = CS_8__locals201._level.Enemies[num7];
						CS_8__locals201.GiveWeaponL(stickman2, (WeaponType)__Rewind.Opaque<int>("__load4((BitConverter.DoubleToInt64Bits(local344) + 28L))"));
						_ = CS_8__locals201._level.Enemies[num7];
						CS_8__locals201.GiveWeaponR(stickman2, (WeaponType)__Rewind.Opaque<int>("__load4((BitConverter.DoubleToInt64Bits(local344) + 32L))"));
						_ = CS_8__locals201._level.Enemies[num7];
						CS_8__locals201.AddStickman(stickman2, (StickmanType)__Rewind.Opaque<int>("__load4((BitConverter.DoubleToInt64Bits(local344) + 16L))"));
						Level level2 = CS_8__locals201._level;
						int num19 = num7 + 1;
						if (level2 == null)
						{
							goto IL_17e7;
						}
						level = level2;
						num7 = num19;
						continue;
					IL_15ea:
						double num20 = num;
						num18 = (((b & 1L) != 0L) ? num17 : num20);
						goto IL_1640;
					}
					Level level3 = level;
					int num21 = 0;
					while (true)
					{
						List<WeaponDesc> weapons = level3.Weapons;
						if (weapons.Count <= num21)
						{
							break;
						}
						_ = weapons[num21];
						BaseWeapon baseWeapon2 = App.CreateWeapon((WeaponType)__Rewind.Opaque<int>("__load4((BitConverter.DoubleToInt64Bits(local344) + 16L))"));
						Transform transform15 = baseWeapon2.transform;
						_ = CS_8__locals201._level.Weapons[num21];
						int num22 = __Rewind.Opaque<int>("__load4((BitConverter.DoubleToInt64Bits(local344) + 20L))");
						position2.x = *(float*)(&num22);
						int num23 = __Rewind.Opaque<int>("__load4((BitConverter.DoubleToInt64Bits(local344) + 24L))");
						position2.y = *(float*)(&num23);
						position2.z = 0f;
						transform15.position = position2;
						_ = CS_8__locals201._level.Weapons[num21];
						CS_8__locals201.AddWeapon(baseWeapon2, (WeaponType)__Rewind.Opaque<int>("__load4((BitConverter.DoubleToInt64Bits(local344) + 16L))"));
						level3 = CS_8__locals201._level;
						num21++;
					}
					Physics.SyncTransforms();
					CS_8__locals201.Money.gameObject.SetActive(value: true);
					Text money = CS_8__locals201.Money;
					string text10 = BaseGameData<PlayerData>.Cached.Money.ToString();
					money.text = text10;
					CS_8__locals201.BestScore.gameObject.SetActive(value: true);
					Text bestScore = CS_8__locals201.BestScore;
					string text11 = Sl.GetValue("Time:") + " 0";
					bestScore.text = text11;
					if (CS_8__locals201._level.Type == LevelType.KillCountOfEnemies)
					{
						CS_8__locals201.Kills.gameObject.SetActive(value: true);
						Text kills = CS_8__locals201.Kills;
						string text12 = Sl.GetValue("Kills:") + " 0";
						kills.text = text12;
					}
					LevelWindow levelWindow = CS_8__locals201.LevelWindow;
					int currentCampaign = App.CurrentCampaign;
					levelWindow.Init(currentCampaign, App.CurrentLevel);
					if (!App.WasRestart)
					{
						CS_8__locals201.LevelWindow.Show();
						Time.timeScale = 0f;
						Transform transform16 = CS_8__locals201.gameObject.transform;
						Vector3 one2 = Vector3.one;
						float timeScale5 = Time.timeScale;
						Vector3 localScale5 = new Vector3(one2.x * timeScale5, one2.y * timeScale5, one2.z * timeScale5);
						transform16.localScale = localScale5;
						CS_8__locals201.IsControlsAvailable = false;
						goto IL_0929;
					}
					goto IL_0a92;
				}
				Text bestScore3;
				string text15;
				string text16;
				if (App.GameType == GameType.SingleEndless || App.GameType == GameType.MultiEndless)
				{
					_arenaType = ArenaType.Origin;
					App.CreateArena(ArenaType.Origin);
					CS_8__locals201.BestScore.gameObject.SetActive(value: true);
					CS_8__locals201.Player1Stickman = App.CreateStickman(StickmanType.Player1);
					Vector3 position8 = new Vector3(-20f, 3f);
					CS_8__locals201.Player1Stickman.transform.position = position8;
					Stickman player1Stickman5 = CS_8__locals201.Player1Stickman;
					player1Stickman5.IsPlayer = true;
					CS_8__locals201.AddStickman(player1Stickman5, StickmanType.Player1);
					Text bestScore2 = CS_8__locals201.BestScore;
					string value4 = Sl.GetValue("Best:");
					string text13 = value4 + " " + BaseGameData<PlayerData>.Cached.BestSingleEndless;
					bestScore2.text = text13;
					if (App.GameType != GameType.MultiEndless)
					{
						goto IL_0f5d;
					}
					CS_8__locals201.Player2Joystick.gameObject.SetActive(value: true);
					CS_8__locals201.Player2Stickman = App.CreateStickman(StickmanType.Player2);
					Vector3 position9 = new Vector3(20f, 3f);
					CS_8__locals201.Player2Stickman.transform.position = position9;
					Stickman player2Stickman5 = CS_8__locals201.Player2Stickman;
					player2Stickman5.IsPlayer = true;
					CS_8__locals201.AddStickman(player2Stickman5, StickmanType.Player2);
					bestScore3 = CS_8__locals201.BestScore;
					string value5 = Sl.GetValue("Best:");
					string text14 = BaseGameData<PlayerData>.Cached.BestMultiEndless.ToString();
					text15 = text14;
					text16 = value5;
				}
				else
				{
					if (App.GameType != GameType.RPGMode)
					{
						goto IL_0f5d;
					}
					CS_8__locals201._level = App.GenerateRPGLevel(App.CurrentLevel);
					Action<PlayerData> dataAction = (PlayerData data) =>
					{
						data.RPGLastLevel = App.CurrentLevel;
					};
					BaseGameData<PlayerData>.Save(dataAction);
					App.CreateArena(_arenaType = CS_8__locals201._level.ArenaType);
					CS_8__locals201.Player2Joystick.gameObject.SetActive(value: false);
					CS_8__locals201.Player1Stickman = App.CreateStickman(StickmanType.RPGStickman);
					Transform transform17 = CS_8__locals201.Player1Stickman.transform;
					StickmanDesc player3 = CS_8__locals201._level.Player1;
					Vector3 position10 = new Vector3(player3.Position.x, player3.Position.y);
					transform17.position = position10;
					Stickman player1Stickman6 = CS_8__locals201.Player1Stickman;
					player1Stickman6.IsPlayer = true;
					player1Stickman6.Damage = BaseGameData<PlayerData>.Cached.Power;
					Stickman player1Stickman7 = CS_8__locals201.Player1Stickman;
					player1Stickman7.Health = BaseGameData<PlayerData>.Cached.Health;
					Stickman player1Stickman8 = CS_8__locals201.Player1Stickman;
					int movingForce = player1Stickman8.MovingForce;
					player1Stickman8.MovingForce = movingForce + BaseGameData<PlayerData>.Cached.Speed * 300 + -300;
					Stickman player1Stickman9 = CS_8__locals201.Player1Stickman;
					player1Stickman9.CriticalChance = BaseGameData<PlayerData>.Cached.Crit;
					Stickman player1Stickman10 = CS_8__locals201.Player1Stickman;
					player1Stickman10.StunningTime = BaseGameData<PlayerData>.Cached.Stunning;
					Stickman player1Stickman11 = CS_8__locals201.Player1Stickman;
					player1Stickman11.SetHead(BaseGameData<PlayerData>.Cached.Head);
					Stickman player1Stickman12 = CS_8__locals201.Player1Stickman;
					PlayerData cached = BaseGameData<PlayerData>.Cached;
					Color headColor = cached.HeadColor.ToColor();
					player1Stickman12.SetHeadColor(headColor);
					Stickman player1Stickman13 = CS_8__locals201.Player1Stickman;
					PlayerData cached2 = BaseGameData<PlayerData>.Cached;
					Color color = cached2.BodyColor1.ToColor();
					PlayerData cached3 = BaseGameData<PlayerData>.Cached;
					Color color2 = cached3.BodyColor2.ToColor();
					player1Stickman13.SetBodyColor(color, color2);
					Stickman player1Stickman14 = CS_8__locals201.Player1Stickman;
					PlayerData cached4 = BaseGameData<PlayerData>.Cached;
					Color color3 = cached4.LegsColor1.ToColor();
					PlayerData cached5 = BaseGameData<PlayerData>.Cached;
					Color color4 = cached5.LegsColor2.ToColor();
					player1Stickman14.SetLegsColor(color3, color4);
					Stickman player1Stickman15 = CS_8__locals201.Player1Stickman;
					player1Stickman15.Height = BaseGameData<PlayerData>.Cached.Height;
					Stickman player1Stickman16 = CS_8__locals201.Player1Stickman;
					player1Stickman16.Thickness = BaseGameData<PlayerData>.Cached.Thickness;
					Dictionary<string, RPGWeaponDesc> rPGWeapons = App.RPGWeapons;
					_ = rPGWeapons[BaseGameData<PlayerData>.Cached.RPGCurrentWeapon];
					Stickman player1Stickman17 = CS_8__locals201.Player1Stickman;
					int weaponType = __Rewind.Opaque<int>("__load4((BitConverter.DoubleToInt64Bits(local344) + 24L))");
					CS_8__locals201.GiveWeaponR(player1Stickman17, (WeaponType)weaponType, __Rewind.Opaque<RPGWeaponDesc>("__receiver(local344)").GetCurrentDamage());
					Stickman player1Stickman18 = CS_8__locals201.Player1Stickman;
					int weaponType2 = ((__Rewind.Opaque<byte>("__load1((BitConverter.DoubleToInt64Bits(local344) + 28L))") == 0) ? (-1) : __Rewind.Opaque<int>("__load4((BitConverter.DoubleToInt64Bits(local344) + 24L))"));
					CS_8__locals201.GiveWeaponL(player1Stickman18, (WeaponType)weaponType2, __Rewind.Opaque<RPGWeaponDesc>("__receiver(local344)").GetCurrentDamage());
					Stickman player1Stickman19 = CS_8__locals201.Player1Stickman;
					CS_8__locals201.AddStickman(player1Stickman19, StickmanType.RPGStickman, BaseGameData<PlayerData>.Cached.Head);
					Level level4 = CS_8__locals201._level;
					int num24 = 0;
					while (true)
					{
						List<StickmanDesc> enemies2 = level4.Enemies;
						if (enemies2.Count <= num24)
						{
							break;
						}
						_ = enemies2[num24];
						Stickman stickman3 = App.CreateStickman((StickmanType)__Rewind.Opaque<int>("__load4((BitConverter.DoubleToInt64Bits(local344) + 16L))"));
						Transform transform18 = stickman3.transform;
						_ = CS_8__locals201._level.Enemies[num24];
						int num25 = __Rewind.Opaque<int>("__load4((BitConverter.DoubleToInt64Bits(local344) + 20L))");
						position3.x = *(float*)(&num25);
						int num26 = __Rewind.Opaque<int>("__load4((BitConverter.DoubleToInt64Bits(local344) + 24L))");
						position3.y = *(float*)(&num26);
						position3.z = 0f;
						transform18.position = position3;
						stickman3.IsPlayer = false;
						int health2 = stickman3.Health;
						_ = CS_8__locals201._level.Enemies[num24];
						int num27 = __Rewind.Opaque<int>("__load4((BitConverter.DoubleToInt64Bits(local344) + 36L))");
						float num28 = *(float*)(&num27) * (float)health2;
						double num29 = num28;
						double num30 = num29;
						double num31 = Math.Truncate(num30);
						num = num31;
						double num32 = ((!double.IsInfinity(num30)) ? (num30 - num31) : (0.0 / num30));
						double num33;
						byte b2;
						double num34;
						if (!(0f <= num28))
						{
							if (num32 == -0.5)
							{
								num33 = num + -1.0;
								b2 = (byte)(long)num;
								goto IL_1dfc;
							}
							num34 = Math.Ceiling(num29 + -0.5);
						}
						else
						{
							if (num32 == 0.5)
							{
								num33 = num + 1.0;
								b2 = (byte)(long)num;
								goto IL_1dfc;
							}
							num34 = Math.Floor(num29 + 0.5);
						}
						goto IL_1e52;
					IL_1e52:
						stickman3.Health = ((num34 != 1.0 / 0.0) ? ((int)num34) : (-2147483648));
						stickman3.CanHoldWeapon = true;
						_ = CS_8__locals201._level.Enemies[num24];
						CS_8__locals201.GiveWeaponL(stickman3, (WeaponType)__Rewind.Opaque<int>("__load4((BitConverter.DoubleToInt64Bits(local344) + 28L))"));
						_ = CS_8__locals201._level.Enemies[num24];
						CS_8__locals201.GiveWeaponR(stickman3, (WeaponType)__Rewind.Opaque<int>("__load4((BitConverter.DoubleToInt64Bits(local344) + 32L))"));
						_ = CS_8__locals201._level.Enemies[num24];
						CS_8__locals201.AddStickman(stickman3, (StickmanType)__Rewind.Opaque<int>("__load4((BitConverter.DoubleToInt64Bits(local344) + 16L))"));
						Level level5 = CS_8__locals201._level;
						int num35 = num24 + 1;
						if (level5 == null)
						{
							goto IL_17e7;
						}
						level4 = level5;
						num24 = num35;
						continue;
					IL_1dfc:
						double num36 = num;
						num34 = (((b2 & 1L) != 0L) ? num33 : num36);
						goto IL_1e52;
					}
					CS_8__locals201.Money.gameObject.SetActive(value: false);
					CS_8__locals201.Exp.gameObject.SetActive(value: true);
					Text exp = CS_8__locals201.Exp;
					string text17 = BaseGameData<PlayerData>.Cached.Exp.ToString();
					exp.text = text17;
					CS_8__locals201.BestScore.gameObject.SetActive(value: true);
					bestScore3 = CS_8__locals201.BestScore;
					string value6 = Sl.GetValue("Health:");
					string text18 = CS_8__locals201.Player1Stickman.CurrentHealth.ToString();
					text15 = text18;
					text16 = value6;
				}
				string text19 = text16 + " " + text15;
				bestScore3.text = text19;
			}
			goto IL_0f5d;
		IL_0a92:
			App.WasRestart = false;
			goto IL_0f5d;
		IL_0f5d:
			Physics.SyncTransforms();
			float timeScale6 = Time.timeScale;
			WaitForSeconds waitForSeconds3 = new WaitForSeconds(timeScale6 * 0.5f);
			__2__current = waitForSeconds3;
			num5 = 2;
			goto IL_0f8c;
		IL_0b57:
			text4 = CS_8__locals201.Text;
			key = "GameEndless";
			goto IL_0b66;
		IL_17e7:
			throw new NullReferenceException();
		IL_073a:
			Text text20 = CS_8__locals201.Text;
			text20.text = "3";
			Transform transform19 = CS_8__locals201.Text.transform;
			float x8 = Vector3.one.x;
			float y8 = Vector3.one.y;
			Vector3 localScale6 = new Vector3(x8 * 0.25f, y8 * 0.25f, Vector3.one.z * 0.25f);
			transform19.localScale = localScale6;
			Transform transform20 = CS_8__locals201.Text.transform;
			float x9 = Vector3.one.x;
			float y9 = Vector3.one.y;
			float z4 = Vector3.one.z;
			Vector3 endValue4 = new Vector3(x9 + x9, y9 + y9, z4 + z4);
			transform20.DOScale(endValue4, Time.timeScale * 0.5f).SetEase(Ease.OutExpo);
			float timeScale7 = Time.timeScale;
			WaitForSeconds waitForSeconds4 = new WaitForSeconds(timeScale7);
			__2__current = waitForSeconds4;
			num5 = 4;
			goto IL_0f8c;
		IL_0b80:
			Transform transform21 = CS_8__locals201.Text.transform;
			float x10 = Vector3.one.x;
			float y10 = Vector3.one.y;
			Vector3 localScale7 = new Vector3(x10 * 0.25f, y10 * 0.25f, Vector3.one.z * 0.25f);
			transform21.localScale = localScale7;
			Transform transform22 = CS_8__locals201.Text.transform;
			float x11 = Vector3.one.x;
			float y11 = Vector3.one.y;
			float z5 = Vector3.one.z;
			Vector3 endValue5 = new Vector3(x11 * 1.5f, y11 * 1.5f, z5 * 1.5f);
			transform22.DOScale(endValue5, Time.timeScale * 0.5f).SetEase(Ease.OutExpo);
			float timeScale8 = Time.timeScale;
			WaitForSeconds waitForSeconds5 = new WaitForSeconds(timeScale8);
			__2__current = waitForSeconds5;
			num5 = 3;
			goto IL_0f8c;
		IL_0f8c:
			__1__state = num5;
			return true;
		IL_0b75:
			text7.text = text8;
			goto IL_0b80;
		IL_0b66:
			string value7 = Sl.GetValue(key);
			text7 = text4;
			text8 = value7;
			goto IL_0b75;
		IL_0a1e:
			return false;
		IL_0929:
			if (CS_8__locals201.LevelWindow.IsShown)
			{
				WaitForEndOfFrame waitForEndOfFrame = new WaitForEndOfFrame();
				__2__current = waitForEndOfFrame;
				__1__state = 1;
				return true;
			}
			Time.timeScale = 0.01f;
			Transform transform23 = CS_8__locals201.gameObject.transform;
			float x12 = Vector3.one.x;
			float y12 = Vector3.one.y;
			float z6 = Vector3.one.z;
			float timeScale9 = Time.timeScale;
			Vector3 localScale8 = new Vector3(x12 * timeScale9, y12 * timeScale9, z6 * timeScale9);
			transform23.localScale = localScale8;
			CS_8__locals201.IsControlsAvailable = true;
			goto IL_0a92;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			NotSupportedException ex = new NotSupportedException();
			throw ex;
		}
	}

	private static bool _campaignIsCompleted;

	private static float _replayLength;

	private static ArenaType _arenaType;

	private static int _unityAdsCount;

	public int IterationsCount = 6;

	public float FixedTimeStep = 0.02f;

	public float Gravity = -30f;

	public float SlowMoScale = 0.25f;

	public float CameraSmoothTime = 0.1f;

	public float BlowForce = 250f;

	public float BlowTime = 0.25f;

	public GameObject CirclePrefab;

	public GameObject QuadPrefab;

	public FlyingText FlyingTextPrefab;

	public FlyingText MoneyFlyingTextPrefab;

	public FlyingText ExpFlyingTextPrefab;

	public ParticleSystem StunnedParticlesPrefab;

	[Space(10f)]
	public int CampaignIndex = -1;

	public int LevelIndex = -1;

	public Camera MainCamera;

	public Stickman Player1Stickman;

	public Stickman Player2Stickman;

	public vJoystick Player1Joystick;

	public vJoystick Player2Joystick;

	public Text Text;

	public Text BestScore;

	public Text Kills;

	public Text Money;

	public Text Exp;

	public UnityEngine.UI.Button MainMenu;

	public UnityEngine.UI.Button NextLevel;

	public UnityEngine.UI.Button Pause;

	public UnityEngine.UI.Button Replay;

	public GameObject ReplayObjects;

	public GameObject OldTV;

	public UnityEngine.UI.Slider ReplaySpeedSlider;

	public TutorWindow TutorWindow;

	public GameWindow GameWindow;

	public LevelWindow LevelWindow;

	public MusicBox MusicBox;

	public AudioClip[] HitAudioClips;

	public AudioClip[] BlockAudioClips;

	public AudioClip[] SwordAudioClips;

	public AudioClip HeadAudioClip;

	public AudioClip DeathAudioClip;

	public AudioClip ShootAudioClip;

	private readonly List<Stickman> _stickmen = new List<Stickman>();

	private readonly List<Stickman> _deadStickmen = new List<Stickman>();

	private readonly List<BaseWeapon> _weapons = new List<BaseWeapon>();

	private float _cameraZ;

	private float _cameraSizeVelocity;

	private Vector3 _cameraPositionVelocity;

	private AudioSource _audio;

	private bool _isReady;

	private bool _soundsOn;

	private bool _bloodOn;

	private int _enemiesKilled;

	private bool _wasBooster;

	private int _emit;

	private float _time;

	private Campaign _campaign;

	private Level _level;

	private readonly Dictionary<int, StickmanTimeline> _stickmanTimeLines = new Dictionary<int, StickmanTimeline>();

	private readonly List<ReplayEvent> _events = new List<ReplayEvent>();

	private readonly Dictionary<int, WeaponTimeline> _weaponTimeLines = new Dictionary<int, WeaponTimeline>();

	private float _replayStartTime;

	public float CurrentTimeStep;

	public bool IsOver { get; private set; }

	public bool IsControlsAvailable
	{
		get
		{
			return Player1Joystick.gameObject.activeSelf;
		}
		set
		{
			Player1Joystick.gameObject.SetActive(value);
			if (App.GameType == GameType.Versus || App.GameType == GameType.MultiEndless || App.IsCooperative)
			{
				Player2Joystick.gameObject.SetActive(value);
			}
		}
	}

	private unsafe void Awake()
	{
		App.Init();
		if (App.GameType == GameType.None)
		{
			App.GameType = GameType.Single;
		}
		Button.ButtonClickedEvent onClick = MainMenu.onClick;
		UnityAction call = () =>
		{
			SceneManager.LoadScene(1);
		};
		onClick.AddListener(call);
		Button.ButtonClickedEvent onClick2 = NextLevel.onClick;
		UnityAction call2 = () =>
		{
			SceneManager.LoadScene(2);
		};
		onClick2.AddListener(call2);
		PlayerPrefInt gravity = DeviceData.Gravity;
		int value = gravity.Value;
		float gravity2 = -(value + (value << 2));
		Gravity = gravity2;
		PlayerPrefInt blowForce = DeviceData.BlowForce;
		float blowForce2 = blowForce.Value * 10000;
		BlowForce = blowForce2;
		PlayerPrefInt slowMo = DeviceData.SlowMo;
		float slowMoScale = (float)slowMo.Value * -0.05f + 0.5f;
		SlowMoScale = slowMoScale;
		PlayerPrefInt precisePhysics = DeviceData.PrecisePhysics;
		int num = ((precisePhysics.Value != 1) ? 1015222895 : 1008981770);
		FixedTimeStep = *(float*)(&num);
		PlayerPrefInt sounds = DeviceData.Sounds;
		_soundsOn = sounds.Value == 1;
		PlayerPrefInt particles = DeviceData.Particles;
		int value2 = particles.Value;
		Button pause = Pause;
		_bloodOn = value2 == 1;
		Button.ButtonClickedEvent onClick3 = pause.onClick;
		UnityAction call3 = PauseOnClicked;
		onClick3.AddListener(call3);
		Button.ButtonClickedEvent onClick4 = Replay.onClick;
		UnityAction call4 = ReplayOnClicked;
		onClick4.AddListener(call4);
		GameWindow.SetActive(isActive: false);
		GameWindow.Init(this);
		if (BaseGameData<PlayerData>.Cached.DontShowTutorial || App.Replay != null)
		{
			TutorWindow.Hide();
		}
		else if (App.GameType == GameType.Single)
		{
			TutorWindow.Show();
		}
		if (App.Replay == null && ++_unityAdsCount == 3)
		{
			// AdsManager.Instance.Show("video");
			// AdsManager.Instance.Load("video");
			_unityAdsCount = 0;
		}
	}

	private IEnumerator Start()
	{
		MainMenu.transform.localScale = Vector3.zero;
		NextLevel.transform.localScale = Vector3.zero;
		Text.text = "";
		BestScore.gameObject.SetActive(false);
		_cameraZ = MainCamera.transform.position.z;
		_audio = GetComponent<AudioSource>();
		if (App.Replay == null)
		{
			Time.timeScale = 0.01f;
		}
		transform.localScale = Vector3.one * Time.timeScale;
		Pause.SetActive(false);
		Replay.SetActive(false);
		OldTV.SetActive(false);
		ReplayObjects.SetActive(false);
		Money.gameObject.SetActive(false);
		Exp.gameObject.SetActive(false);
		MusicBox.gameObject.SetActive(false);
		if (App.Replay != null)
		{
			App.CreateArena(_arenaType);
			transform.localScale = Vector3.one;
			IsControlsAvailable = false;
			Text.gameObject.SetActive(false);
			OldTV.SetActive(true);
			Replay.SetActive(true);
			TL.Play("GameButtonShow", Replay.gameObject).SetDelay(0.35f).SetUpdate(true);
			ReplayObjects.SetActive(true);
			foreach (StickmanTimeline timeline in App.Replay.StickmanTimelines)
			{
				Stickman stickman = App.CreateStickman(timeline.StickmanType);
				stickman.SetHead(timeline.StickmanHead);
				stickman.PrepareToReplay();
				stickman.gameObject.SetActive(false);
				_stickmen.Add(stickman);
			}
			foreach (WeaponTimeline timeline in App.Replay.WeaponTimelines)
			{
				BaseWeapon weapon = App.CreateWeapon(timeline.WeaponType);
				weapon.PrepareToReplay();
				weapon.gameObject.SetActive(false);
				_weapons.Add(weapon);
			}
			yield break;
		}
		_campaignIsCompleted = false;
		int joystickPosition = DeviceData.JoystickPosition.Value;
		if (joystickPosition == 2)
		{
			Player1Joystick.IsStatic = false;
			Player2Joystick.IsStatic = false;
		}
		else
		{
			Player1Joystick.IsStatic = true;
			Player2Joystick.IsStatic = true;
		}
		if (joystickPosition == 1 && (App.GameType == GameType.Single || App.GameType == GameType.SingleEndless || App.GameType == GameType.RPGMode) && !App.IsCooperative)
		{
			Player1Joystick.TouchArea = Player2Joystick.TouchArea;
		}
		if (joystickPosition == 2 && (App.GameType == GameType.Single || App.GameType == GameType.SingleEndless || App.GameType == GameType.RPGMode) && !App.IsCooperative)
		{
			Rect area = Player1Joystick.TouchArea;
			area.width += area.width;
			Player1Joystick.TouchArea = area;
		}
		if (App.GameType == GameType.Versus)
		{
			App.CreateArena(_arenaType = App.VersusSettings.Arena);
			Player2Joystick.gameObject.SetActive(true);
			Player1Stickman = App.CreateStickman(App.VersusSettings.P1Stickman);
			PlaceStickman(Player1Stickman, -20f, 3f);
			Player1Stickman.IsPlayer = true;
			GiveWeaponL(Player1Stickman, App.VersusSettings.P1LeftWeapon);
			GiveWeaponR(Player1Stickman, App.VersusSettings.P1RigthtWeapon);
			AddStickman(Player1Stickman, App.VersusSettings.P1Stickman);
			Player2Stickman = App.CreateStickman(App.VersusSettings.P2Stickman);
			PlaceStickman(Player2Stickman, 20f, 3f);
			Player2Stickman.IsPlayer = false;
			GiveWeaponL(Player2Stickman, App.VersusSettings.P2LeftWeapon);
			GiveWeaponR(Player2Stickman, App.VersusSettings.P2RigthtWeapon);
			AddStickman(Player2Stickman, App.VersusSettings.P2Stickman);
		}
		else if (App.GameType == GameType.Single)
		{
			if (CampaignIndex >= 0)
			{
				App.CurrentCampaign = CampaignIndex;
			}
			if (LevelIndex >= 0)
			{
				App.CurrentLevel = LevelIndex;
			}
			SortedList<int, Campaign> campaigns = App.IsCooperative ? App.CoopCampaigns : App.Campaigns;
			_campaign = campaigns[App.CurrentCampaign];
			_level = _campaign.Levels[App.CurrentLevel];
			App.CreateArena(_arenaType = _level.ArenaType);
			Player2Joystick.gameObject.SetActive(App.IsCooperative);
			Player1Stickman = App.CreateStickman(_level.Player1.Type);
			PlaceStickman(Player1Stickman, _level.Player1.Position.x, _level.Player1.Position.y);
			Player1Stickman.IsPlayer = true;
			Player1Stickman.Health = Mathf.RoundToInt(_campaign.PlayerHealthModifier * Player1Stickman.Health * _level.Player1.HealthModifier);
			GiveWeaponL(Player1Stickman, _level.Player1.LeftWeapon);
			GiveWeaponR(Player1Stickman, _level.Player1.RightWeapon);
			AddStickman(Player1Stickman, _level.Player1.Type);
			if (App.IsCooperative)
			{
				Player2Stickman = App.CreateStickman(_level.Player2.Type);
				PlaceStickman(Player2Stickman, _level.Player2.Position.x, _level.Player2.Position.y);
				Player2Stickman.IsPlayer = true;
				Player2Stickman.Health = Mathf.RoundToInt(_campaign.PlayerHealthModifier * Player2Stickman.Health * _level.Player2.HealthModifier);
				GiveWeaponL(Player2Stickman, _level.Player2.LeftWeapon);
				GiveWeaponR(Player2Stickman, _level.Player2.RightWeapon);
				AddStickman(Player2Stickman, _level.Player2.Type);
			}
			for (int i = 0; i < _level.Enemies.Count; i++)
			{
				StickmanDesc enemy = _level.Enemies[i];
				Stickman stickman = App.CreateStickman(enemy.Type);
				PlaceStickman(stickman, enemy.Position.x, enemy.Position.y);
				stickman.IsPlayer = false;
				stickman.Health = Mathf.RoundToInt(_campaign.EnemyHealthModifier * stickman.Health * enemy.HealthModifier);
				GiveWeaponL(stickman, enemy.LeftWeapon);
				GiveWeaponR(stickman, enemy.RightWeapon);
				AddStickman(stickman, enemy.Type);
			}
			for (int i = 0; i < _level.Weapons.Count; i++)
			{
				WeaponDesc weaponDesc = _level.Weapons[i];
				BaseWeapon weapon = App.CreateWeapon(weaponDesc.Type);
				weapon.transform.position = new Vector3(weaponDesc.Position.x, weaponDesc.Position.y);
				AddWeapon(weapon, weaponDesc.Type);
			}
			Physics.SyncTransforms();
			if (Player1Stickman != null)
			{
				Vector3 cameraPosition = MainCamera.transform.position;
				MainCamera.transform.position = new Vector3(Player1Stickman.Position.x, Player1Stickman.Position.y, cameraPosition.z);
				MainCamera.orthographicSize = 30f;
			}
			Money.gameObject.SetActive(true);
			Money.text = BaseGameData<PlayerData>.Cached.Money.ToString();
			BestScore.gameObject.SetActive(true);
			BestScore.text = Sl.GetValue("Time:") + " 0";
			if (_level.Type == LevelType.KillCountOfEnemies)
			{
				Kills.gameObject.SetActive(true);
				Kills.text = Sl.GetValue("Kills:") + " 0";
			}
			LevelWindow.Init(App.CurrentCampaign, App.CurrentLevel);
			if (!App.WasRestart)
			{
				LevelWindow.Show();
				Time.timeScale = 0f;
				transform.localScale = Vector3.zero;
				IsControlsAvailable = false;
				while (LevelWindow.IsShown)
				{
					yield return new WaitForEndOfFrame();
				}
				Time.timeScale = 0.01f;
				transform.localScale = Vector3.one * Time.timeScale;
				IsControlsAvailable = true;
			}
			App.WasRestart = false;
		}
		else if (App.GameType == GameType.SingleEndless || App.GameType == GameType.MultiEndless)
		{
			_arenaType = ArenaType.Origin;
			App.CreateArena(ArenaType.Origin);
			BestScore.gameObject.SetActive(true);
			Player1Stickman = App.CreateStickman(StickmanType.Player1);
			PlaceStickman(Player1Stickman, -20f, 3f);
			Player1Stickman.IsPlayer = true;
			AddStickman(Player1Stickman, StickmanType.Player1);
			BestScore.text = Sl.GetValue("Best:") + " " + BaseGameData<PlayerData>.Cached.BestSingleEndless;
			if (App.GameType == GameType.MultiEndless)
			{
				Player2Joystick.gameObject.SetActive(true);
				Player2Stickman = App.CreateStickman(StickmanType.Player2);
				PlaceStickman(Player2Stickman, 20f, 3f);
				Player2Stickman.IsPlayer = true;
				AddStickman(Player2Stickman, StickmanType.Player2);
				BestScore.text = Sl.GetValue("Best:") + " " + BaseGameData<PlayerData>.Cached.BestMultiEndless;
			}
		}
		else if (App.GameType == GameType.RPGMode)
		{
			_level = App.GenerateRPGLevel(App.CurrentLevel);
			BaseGameData<PlayerData>.Save(data => data.RPGLastLevel = App.CurrentLevel);
			App.CreateArena(_arenaType = _level.ArenaType);
			Player2Joystick.gameObject.SetActive(false);
			Player1Stickman = App.CreateStickman(StickmanType.RPGStickman);
			PlaceStickman(Player1Stickman, _level.Player1.Position.x, _level.Player1.Position.y);
			Player1Stickman.IsPlayer = true;
			PlayerData cached = BaseGameData<PlayerData>.Cached;
			Player1Stickman.Damage = cached.Power;
			Player1Stickman.Health = cached.Health;
			Player1Stickman.MovingForce = Player1Stickman.MovingForce + cached.Speed * 300 - 300;
			Player1Stickman.CriticalChance = cached.Crit;
			Player1Stickman.StunningTime = cached.Stunning;
			Player1Stickman.SetHead(cached.Head);
			Player1Stickman.SetHeadColor(cached.HeadColor.ToColor());
			Player1Stickman.SetBodyColor(cached.BodyColor1.ToColor(), cached.BodyColor2.ToColor());
			Player1Stickman.SetLegsColor(cached.LegsColor1.ToColor(), cached.LegsColor2.ToColor());
			Player1Stickman.Height = cached.Height;
			Player1Stickman.Thickness = cached.Thickness;
			RPGWeaponDesc rpgWeapon = App.RPGWeapons[cached.RPGCurrentWeapon];
			GiveWeaponR(Player1Stickman, rpgWeapon.Type, rpgWeapon.GetCurrentDamage());
			GiveWeaponL(Player1Stickman, rpgWeapon.IsDouble ? rpgWeapon.Type : (WeaponType)(-1), rpgWeapon.GetCurrentDamage());
			AddStickman(Player1Stickman, StickmanType.RPGStickman, cached.Head);
			for (int i = 0; i < _level.Enemies.Count; i++)
			{
				StickmanDesc enemy = _level.Enemies[i];
				Stickman stickman = App.CreateStickman(enemy.Type);
				PlaceStickman(stickman, enemy.Position.x, enemy.Position.y);
				stickman.IsPlayer = false;
				stickman.Health = Mathf.RoundToInt(stickman.Health * enemy.HealthModifier);
				stickman.CanHoldWeapon = true;
				GiveWeaponL(stickman, enemy.LeftWeapon);
				GiveWeaponR(stickman, enemy.RightWeapon);
				AddStickman(stickman, enemy.Type);
			}
			Money.gameObject.SetActive(false);
			Exp.gameObject.SetActive(true);
			Exp.text = cached.Exp.ToString();
			BestScore.gameObject.SetActive(true);
			BestScore.text = Sl.GetValue("Health:") + " " + Player1Stickman.CurrentHealth;
		}
		Physics.SyncTransforms();
		if (Player1Stickman != null)
		{
			Vector3 cameraPosition = MainCamera.transform.position;
			MainCamera.transform.position = new Vector3(Player1Stickman.Position.x, Player1Stickman.Position.y, cameraPosition.z);
			MainCamera.orthographicSize = 30f;
		}
		yield return new WaitForSeconds(Time.timeScale * 0.5f);
		if (DeviceData.Music.Value >= 1)
		{
			MusicBox.gameObject.SetActive(true);
		}
		if (App.GameType != GameType.Single)
		{
			if (App.GameType == GameType.SingleEndless || App.GameType == GameType.MultiEndless)
			{
				Text.text = Sl.GetValue("GameEndless");
			}
			else if (App.GameType == GameType.Versus)
			{
				Text.text = Sl.GetValue("GameVS");
			}
			else if (App.GameType == GameType.RPGMode)
			{
				Text.text = Sl.GetValue("level") + " " + (App.CurrentLevel + 1);
			}
			Text.transform.localScale = Vector3.one * 0.25f;
			Text.transform.DOScale(Vector3.one * 1.5f, Time.timeScale * 0.5f).SetEase(Ease.OutExpo);
			yield return new WaitForSeconds(Time.timeScale);
		}
		Text.text = "3";
		Text.transform.localScale = Vector3.one * 0.25f;
		Text.transform.DOScale(Vector3.one * 2f, Time.timeScale * 0.5f).SetEase(Ease.OutExpo);
		yield return new WaitForSeconds(Time.timeScale);
		Text.text = "2";
		Text.transform.localScale = Vector3.one * 0.25f;
		Text.transform.DOScale(Vector3.one * 2f, Time.timeScale * 0.5f).SetEase(Ease.OutExpo);
		yield return new WaitForSeconds(Time.timeScale);
		Text.text = "1";
		Text.transform.localScale = Vector3.one * 0.25f;
		Text.transform.DOScale(Vector3.one * 2f, Time.timeScale * 0.5f).SetEase(Ease.OutExpo);
		yield return new WaitForSeconds(Time.timeScale);
		Text.text = Sl.GetValue("GameGO!");
		Text.transform.localScale = Vector3.one * 0.25f;
		Text.transform.DOScale(Vector3.one * 5f, 0.5f).SetUpdate(true).SetEase(Ease.OutExpo);
		Text.DOFade(0f, 0.5f).SetEase(Ease.OutExpo);
		transform.DOScale(Vector3.one, Time.timeScale * 0.1f).SetEase(Ease.OutExpo);
		_isReady = true;
		IsControlsAvailable = true;
		Pause.SetActive(true);
		TL.Play("GameButtonShow", Pause.gameObject).SetUpdate(true);
		StartCoroutine(RecordReplay(1f / 30f));
	}

	private unsafe void Update()
	{
		__Rewind.Note("30 part(s) of this method were not recovered: load: address without a typed base; an instance method called on an object of a type it cannot be called on; Frame value used as data (%38959 Add); Frame value used as data (%48243 Add)");
		double num = 0.0;
		if (Input.GetKeyDown(KeyCode.Space))
		{
			string text = "CRIT -" + 10;
			Color color = new Color(1f, 0.5f, 0.25f);
			CreateText(text, color, Vector2.zero);
		}
		int iterationsCount = IterationsCount;
		if (iterationsCount != Physics.defaultSolverIterations)
		{
			Physics.defaultSolverIterations = IterationsCount;
		}
		float gravity = Gravity;
		if (gravity != Physics.gravity.y)
		{
			Vector3 gravity2 = new Vector3(0f, Gravity);
			Physics.gravity = gravity2;
		}
		if (this.transform.localScale.x != Time.timeScale)
		{
			Time.timeScale = this.transform.localScale.x;
			if (0f < Time.timeScale)
			{
				float fixedTimeStep = FixedTimeStep;
				Time.fixedDeltaTime = fixedTimeStep * Time.timeScale;
				CurrentTimeStep = Time.fixedDeltaTime;
			}
		}
		if (App.Replay != null)
		{
			ReplayUpdate();
		}
		if (IsOver || !_isReady)
		{
			return;
		}
		if (App.GameType == GameType.Single)
		{
			float time = _time;
			float deltaTime = Time.deltaTime;
			Text bestScore = BestScore;
			_time = time + deltaTime;
			string value = Sl.GetValue("Time:");
			string text2 = value + " " + (int)_time;
			bestScore.text = text2;
			Level level = _level;
			Level level2;
			if (level.Type == LevelType.SurviveTime)
			{
				if ((float)level.TypeValue <= _time)
				{
					Text bestScore2 = BestScore;
					Color color2 = new Color(0.5f, 1f, 0.5f);
					bestScore2.color = color2;
					level2 = _level;
				}
				else
				{
					level2 = level;
				}
			}
			else
			{
				level2 = level;
			}
			if (level2.Type == LevelType.KillCountOfEnemies)
			{
				Text kills = Kills;
				string value2 = Sl.GetValue("Kills:");
				string text3 = value2 + " " + _enemiesKilled;
				kills.text = text3;
				if (_enemiesKilled >= _level.TypeValue)
				{
					Text kills2 = Kills;
					Color color3 = new Color(0.5f, 1f, 0.5f);
					kills2.color = color3;
				}
			}
		}
		else if (App.GameType == GameType.RPGMode)
		{
			Text bestScore3 = BestScore;
			string value3 = Sl.GetValue("Health:");
			string text4 = value3 + " " + Player1Stickman.CurrentHealth;
			bestScore3.text = text4;
		}
		int currentHealth = Player1Stickman.CurrentHealth;
		int num2 = ((Player2Stickman != null && Player2Stickman.CurrentHealth < 1) ? 1 : 0);
		List<Stickman> stickmen = _stickmen;
		Func<Stickman, bool> predicate = (Stickman s) => !s.IsPlayer && 0 < s.CurrentHealth;
		int num3 = Enumerable.Count(stickmen, predicate);
		Text nextLevelText = NextLevel.GetComponentInChildren<Text>();
		if (App.GameType == GameType.SingleEndless || App.GameType == GameType.MultiEndless)
		{
			if (App.GameType == GameType.SingleEndless && _enemiesKilled > BaseGameData<PlayerData>.Cached.BestSingleEndless)
			{
				Text bestScore4 = BestScore;
				string value4 = Sl.GetValue("Best:");
				string text5 = value4 + " " + _enemiesKilled;
				bestScore4.text = text5;
				Action<PlayerData> dataAction = (PlayerData data) =>
				{
					data.BestSingleEndless = _enemiesKilled;
				};
				BaseGameData<PlayerData>.Save(dataAction);
			}
			else if (App.GameType == GameType.MultiEndless && _enemiesKilled > BaseGameData<PlayerData>.Cached.BestMultiEndless)
			{
				Text bestScore5 = BestScore;
				string value5 = Sl.GetValue("Best:");
				string text6 = value5 + " " + _enemiesKilled;
				bestScore5.text = text6;
				Action<PlayerData> dataAction2 = (PlayerData data) =>
				{
					data.BestMultiEndless = _enemiesKilled;
				};
				BaseGameData<PlayerData>.Save(dataAction2);
			}
			if (num3 == 0)
			{
				int num4 = UnityEngine.Random.Range(-40, 40);
				int num5 = UnityEngine.Random.Range(3, 40);
				Stickman player1Stickman = Player1Stickman;
				int num6 = num5;
				int num7 = 0;
				float num8;
				float num9;
				while (true)
				{
					Vector2 position = player1Stickman.Position;
					num8 = num4;
					num9 = num6;
					float num10 = num8 - position.x;
					float num11 = num9 - position.y;
					if (15f < (float)Math.Sqrt(num10 * num10 + num11 * num11))
					{
						break;
					}
					if (Player2Stickman != null)
					{
						Vector2 position2 = Player2Stickman.Position;
						float num12 = num8 - position2.x;
						float num13 = num9 - position2.y;
						if (15f < (float)Math.Sqrt(num12 * num12 + num13 * num13) || (uint)num7 >= 9u)
						{
							break;
						}
					}
					else if (8u < (uint)num7)
					{
						break;
					}
					num7++;
					num4 = UnityEngine.Random.Range(-40, 40);
					int num14 = UnityEngine.Random.Range(3, 40);
					player1Stickman = Player1Stickman;
					num6 = num14;
				}
				int enemiesKilled = _enemiesKilled;
				int type;
				if (enemiesKilled >= 20)
				{
					type = 17;
				}
				else
				{
					type = ((enemiesKilled >= 10) ? 15 : 12);
				}
				Stickman stickman = App.CreateStickman((StickmanType)type);
				PlaceStickman(stickman, num8, num9);
				stickman.IsPlayer = false;
				stickman.Health = 1;
				AddStickman(stickman, (StickmanType)type);
			}
			if (0 < currentHealth || (((uint)num2 | ((Player2Stickman == null) ? 1u : 0u)) & 1) == 0)
			{
				return;
			}
			Text text7 = Text;
			IsOver = true;
			string text8 = _enemiesKilled.ToString();
			string text9 = text8 + " " + Sl.GetValue("KILLS");
			text7.text = text9;
			Transform transform = Text.transform;
			Vector3 one = Vector3.one;
			Vector3 localScale = new Vector3(one.x * 0.25f, one.y * 0.25f, one.z * 0.25f);
			transform.localScale = localScale;
			Text text10 = Text;
			text10.DOFade(1f, Time.timeScale * 0.25f).SetEase(Ease.OutExpo);
			Transform target = Text.transform;
			Vector3 one2 = Vector3.one;
			Vector3 endValue = new Vector3(one2.x + one2.x, one2.y + one2.y, one2.z + one2.z);
			target.DOScale(endValue, Time.timeScale * 0.5f).SetEase(Ease.OutExpo);
			string value6 = Sl.GetValue("RETRY");
			NextLevel.GetComponentInChildren<Text>().text = value6;
			TL.Play("GameButtonShow", MainMenu.gameObject).SetUpdate(isIndependentUpdate: true);
			TL.Play("GameButtonShow", NextLevel.gameObject).SetUpdate(isIndependentUpdate: true);
			IsControlsAvailable = false;
			Tweener t = TL.Play("PauseButtonHide", Pause.gameObject).SetUpdate(isIndependentUpdate: true);
			TweenCallback action = () =>
			{
				Pause.SetActive(isActive: false);
				Replay.SetActive(isActive: true);
				TL.Play("GameButtonShow", Replay.gameObject).SetUpdate(isIndependentUpdate: true);
			};
			t.OnComplete(action);
			goto IL_1b46;
		}
		if (num3 == 0)
		{
			Level level3 = _level;
			if (level3 != null)
			{
				List<List<StickmanDesc>> emitEnemies = level3.EmitEnemies;
				int emit = _emit;
				if (emitEnemies.Count > emit)
				{
					List<StickmanDesc> wave = emitEnemies[emit];
					for (int i = 0; i < wave.Count; i++)
					{
						StickmanDesc desc = wave[i];
						Stickman stickman2 = App.CreateStickman(desc.Type);
						Vector2 freePosition = GetFreePosition();
						PlaceStickman(stickman2, freePosition.x, freePosition.y);
						stickman2.IsPlayer = false;
						if (App.GameType == GameType.RPGMode)
						{
							stickman2.Health = Mathf.RoundToInt(stickman2.Health * desc.HealthModifier);
							stickman2.CanHoldWeapon = true;
						}
						else
						{
							stickman2.Health = Mathf.RoundToInt(_campaign.EnemyHealthModifier * stickman2.Health * desc.HealthModifier);
						}
						AddStickman(stickman2, desc.Type);
						GiveWeaponL(stickman2, desc.LeftWeapon);
						GiveWeaponR(stickman2, desc.RightWeapon);
					}
					_emit++;
				}
				else
				{
					if (level3.EndlessEnemies.Count < 1)
					{
						goto IL_042c;
					}
					for (int i = 0; i < level3.EndlessEnemies.Count; i++)
					{
						StickmanDesc desc = level3.EndlessEnemies[i];
						Stickman stickman3 = App.CreateStickman(desc.Type);
						Vector2 freePosition2 = GetFreePosition();
						PlaceStickman(stickman3, freePosition2.x, freePosition2.y);
						stickman3.IsPlayer = false;
						stickman3.Health = Mathf.RoundToInt(_campaign.EnemyHealthModifier * stickman3.Health * desc.HealthModifier);
						AddStickman(stickman3, desc.Type);
						GiveWeaponL(stickman3, desc.LeftWeapon);
						GiveWeaponR(stickman3, desc.RightWeapon);
					}
				}
				Physics.SyncTransforms();
				return;
			}
		}
		goto IL_042c;
	IL_17d6:
		Text text11 = Text;
		string value7 = Sl.GetValue("GameWIN!");
		text11.text = value7;
		nextLevelText.text = Sl.GetValue("NEXT LEVEL");
		goto IL_18bc;
	IL_0f95:
		int num49;
		Action<PlayerData> action3;
		Action<PlayerData> dataAction5;
		Action<PlayerData> action8;
		Action<PlayerData> dataAction8;
		if (num49 != 0)
		{
			if (App.GameType == GameType.Single)
			{
				if (App.IsCooperative)
				{
					Action<PlayerData> dataAction3 = (PlayerData data) =>
					{
						data.SetCoopLevelStars(App.CurrentCampaign, App.CurrentLevel, 0);
					};
					BaseGameData<PlayerData>.Save(dataAction3);
					if (!_wasBooster)
					{
						Action<PlayerData> dataAction4 = (PlayerData data) =>
						{
							data.SetCoopLevelStars(App.CurrentCampaign, App.CurrentLevel, 1);
						};
						BaseGameData<PlayerData>.Save(dataAction4);
					}
					Level level6 = _level;
					Star3Type star3Type = level6.Star3Type;
					if (Star3Type.MoreThanTime >= star3Type)
					{
						if (star3Type == Star3Type.Health)
						{
							Stickman player1Stickman2 = Player1Stickman;
							float num50 = player1Stickman2.Health;
							float num51 = level6.Star3Value;
							if (!(num51 <= (float)player1Stickman2.CurrentHealth * 100f / num50))
							{
								float num52 = (float)Player2Stickman.CurrentHealth * 100f;
								float num53 = num52 / num50;
								if (!(num51 <= num53))
								{
									goto IL_1530;
								}
							}
							Action<PlayerData> action2 = __c.__9__48_14;
							if (action2 == null)
							{
								action3 = (__c.__9__48_14 = (PlayerData data) =>
								{
									data.SetCoopLevelStars(App.CurrentCampaign, App.CurrentLevel, 2);
								});
								goto IL_1523;
							}
							dataAction5 = action2;
							goto IL_1528;
						}
						if (star3Type == Star3Type.MoreThanTime)
						{
							float time2 = _time;
							float num54 = level6.Star3Value;
							if (num54 <= time2)
							{
								Action<PlayerData> action4 = __c.__9__48_15;
								if (action4 == null)
								{
									action3 = (__c.__9__48_15 = (PlayerData data) =>
									{
										data.SetCoopLevelStars(App.CurrentCampaign, App.CurrentLevel, 2);
									});
									goto IL_1523;
								}
								dataAction5 = action4;
								goto IL_1528;
							}
						}
					}
					else if (star3Type != Star3Type.LessThanTime)
					{
						if (star3Type == Star3Type.EnemiesCount && _enemiesKilled >= level6.Star3Value)
						{
							Action<PlayerData> action5 = __c.__9__48_17;
							if (action5 == null)
							{
								action3 = (__c.__9__48_17 = (PlayerData data) =>
								{
									data.SetCoopLevelStars(App.CurrentCampaign, App.CurrentLevel, 2);
								});
								goto IL_1523;
							}
							dataAction5 = action5;
							goto IL_1528;
						}
					}
					else
					{
						float time3 = _time;
						if (time3 == 1f / 0f || level6.Star3Value >= (int)time3)
						{
							Action<PlayerData> action6 = __c.__9__48_16;
							if (action6 == null)
							{
								action3 = (__c.__9__48_16 = (PlayerData data) =>
								{
									data.SetCoopLevelStars(App.CurrentCampaign, App.CurrentLevel, 2);
								});
								goto IL_1523;
							}
							dataAction5 = action6;
							goto IL_1528;
						}
					}
					goto IL_1530;
				}
				Action<PlayerData> dataAction6 = (PlayerData data) =>
				{
					data.SetLevelStars(App.CurrentCampaign, App.CurrentLevel, 0);
				};
				BaseGameData<PlayerData>.Save(dataAction6);
				if (!_wasBooster)
				{
					Action<PlayerData> dataAction7 = (PlayerData data) =>
					{
						data.SetLevelStars(App.CurrentCampaign, App.CurrentLevel, 1);
					};
					BaseGameData<PlayerData>.Save(dataAction7);
				}
				Level level7 = _level;
				Star3Type star3Type2 = level7.Star3Type;
				if (Star3Type.MoreThanTime >= star3Type2)
				{
					if (star3Type2 != Star3Type.Health)
					{
						if (star3Type2 == Star3Type.MoreThanTime)
						{
							float time4 = _time;
							float num55 = level7.Star3Value;
							if (num55 <= time4)
							{
								Action<PlayerData> action7 = __c.__9__48_19;
								if (action7 == null)
								{
									action8 = (__c.__9__48_19 = (PlayerData data) =>
									{
										data.SetLevelStars(App.CurrentCampaign, App.CurrentLevel, 2);
									});
									goto IL_16d7;
								}
								dataAction8 = action7;
								goto IL_16dc;
							}
						}
					}
					else
					{
						Stickman player1Stickman3 = Player1Stickman;
						float num56 = (float)player1Stickman3.CurrentHealth * 100f / (float)player1Stickman3.Health;
						float num57 = level7.Star3Value;
						if (num57 <= num56)
						{
							Action<PlayerData> action9 = __c.__9__48_18;
							if (action9 == null)
							{
								action8 = (__c.__9__48_18 = (PlayerData data) =>
								{
									data.SetLevelStars(App.CurrentCampaign, App.CurrentLevel, 2);
								});
								goto IL_16d7;
							}
							dataAction8 = action9;
							goto IL_16dc;
						}
					}
				}
				else if (star3Type2 != Star3Type.LessThanTime)
				{
					if (star3Type2 == Star3Type.EnemiesCount && _enemiesKilled >= level7.Star3Value)
					{
						Action<PlayerData> action10 = __c.__9__48_21;
						if (action10 == null)
						{
							action8 = (__c.__9__48_21 = (PlayerData data) =>
							{
								data.SetLevelStars(App.CurrentCampaign, App.CurrentLevel, 2);
							});
							goto IL_16d7;
						}
						dataAction8 = action10;
						goto IL_16dc;
					}
				}
				else
				{
					float time5 = _time;
					if (time5 == 1f / 0f || level7.Star3Value >= (int)time5)
					{
						Action<PlayerData> action11 = __c.__9__48_20;
						if (action11 == null)
						{
							action8 = (__c.__9__48_20 = (PlayerData data) =>
							{
								data.SetLevelStars(App.CurrentCampaign, App.CurrentLevel, 2);
							});
							goto IL_16d7;
						}
						dataAction8 = action11;
						goto IL_16dc;
					}
				}
				goto IL_16e4;
			}
			goto IL_18bc;
		}
		Text text12 = Text;
		bool flag;
		string value8 = Sl.GetValue((!flag) ? "GameLOSE!" : "GameDRAW!");
		text12.text = value8;
		Transform transform4 = Text.transform;
		Vector3 one3 = Vector3.one;
		Vector3 localScale2 = new Vector3(one3.x * 0.25f, one3.y * 0.25f, one3.z * 0.25f);
		transform4.localScale = localScale2;
		Text text13 = Text;
		text13.DOFade(1f, Time.timeScale * 0.25f).SetEase(Ease.OutExpo);
		Transform target2 = Text.transform;
		Vector3 one4 = Vector3.one;
		Vector3 endValue2 = new Vector3(one4.x + one4.x, one4.y + one4.y, one4.z + one4.z);
		target2.DOScale(endValue2, Time.timeScale * 0.5f).SetEase(Ease.OutExpo);
		if (App.GameType == GameType.Versus)
		{
			Text text14 = Text;
			string value9 = Sl.GetValue((!flag) ? "GameP2WINS!" : "GameDRAW!");
			text14.text = value9;
		}
		else if (App.GameType != GameType.RPGMode)
		{
			goto IL_1afb;
		}
		goto IL_1974;
	IL_05f0:
		throw new NullReferenceException();
	IL_184e:
		Action<PlayerData> action12;
		Action<PlayerData> dataAction9 = action12;
		goto IL_1853;
	IL_0f4f:
		byte b4;
		bool completed = b4 != 0;
		goto IL_0f59;
	IL_1b46:
		Action action13 = StopReplay;
		this.Delay(1f, action13);
		return;
	IL_1974:
		string value10 = Sl.GetValue("RETRY");
		NextLevel.GetComponentInChildren<Text>().text = value10;
		TL.Play("GameButtonShow", MainMenu.gameObject).SetUpdate(isIndependentUpdate: true);
		Button nextLevel = NextLevel;
		if ((object)nextLevel == null)
		{
			goto IL_05f0;
		}
		Button button = nextLevel;
		goto IL_1ae2;
	IL_1853:
		BaseGameData<PlayerData>.Save(dataAction9);
		goto IL_185b;
	IL_18bc:
		Text text15 = Text;
		text15.DOFade(1f, Time.timeScale * 0.25f).SetEase(Ease.OutExpo);
		Transform target3 = Text.transform;
		Vector3 one5 = Vector3.one;
		Vector3 endValue3 = new Vector3(one5.x + one5.x, one5.y + one5.y, one5.z + one5.z);
		target3.DOScale(endValue3, Time.timeScale * 0.5f).SetEase(Ease.OutExpo);
		if (App.GameType == GameType.Versus)
		{
			Text text16 = Text;
			string value11 = Sl.GetValue("GameP1WINS!");
			text16.text = value11;
			goto IL_1974;
		}
		if (App.GameType == GameType.RPGMode)
		{
			App.CurrentLevel++;
			int currentLevel = App.CurrentLevel;
			if (currentLevel > BaseGameData<PlayerData>.Cached.RPGOpenedLevel)
			{
				Action<PlayerData> dataAction10 = (PlayerData data) =>
				{
					data.RPGOpenedLevel = App.CurrentLevel;
					data.RPGLastLevel = App.CurrentLevel;
				};
				BaseGameData<PlayerData>.Save(dataAction10);
			}
			int currentLevel2 = App.CurrentLevel;
			Text text17 = Text;
			if (App.RPGLevels.Count > currentLevel2)
			{
				string value12 = Sl.GetValue("RPGLevelCompleted!");
				int currentLevel3 = App.CurrentLevel;
				string text18 = string.Format(value12, currentLevel3);
				text17.text = text18;
				TL.Play("GameButtonShow", NextLevel.gameObject).SetUpdate(isIndependentUpdate: true);
			}
			else
			{
				string value13 = Sl.GetValue("RPGModeCompleted!");
				text17.text = value13;
			}
			Text text19 = Text;
			text19.fontSize = Mathf.RoundToInt((float)text19.fontSize * 0.6f);
			button = MainMenu;
			goto IL_1ae2;
		}
		goto IL_1afb;
	IL_16e4:
		App.CurrentLevel++;
		int currentCampaign = App.CurrentCampaign;
		if (currentCampaign == BaseGameData<PlayerData>.Cached.OpenedCampaign)
		{
			int currentLevel4 = App.CurrentLevel;
			if (currentLevel4 > BaseGameData<PlayerData>.Cached.OpenedLevel)
			{
				Action<PlayerData> dataAction11 = (PlayerData data) =>
				{
					data.OpenedLevel = App.CurrentLevel;
				};
				BaseGameData<PlayerData>.Save(dataAction11);
			}
		}
		Transform transform5 = Text.transform;
		Vector3 one6 = Vector3.one;
		Vector3 localScale3 = new Vector3(one6.x * 0.25f, one6.y * 0.25f, one6.z * 0.25f);
		transform5.localScale = localScale3;
		int currentLevel5 = App.CurrentLevel;
		if (App.Campaigns[App.CurrentCampaign].Levels.Count - 1 > currentLevel5)
		{
			goto IL_17d6;
		}
		PlayerData cached = BaseGameData<PlayerData>.Cached;
		int openedCampaign = cached.OpenedCampaign;
		if (App.CurrentCampaign + 1 > openedCampaign)
		{
			Action<PlayerData> action14 = __c.__9__48_12;
			if (action14 == null)
			{
				action12 = (__c.__9__48_12 = (PlayerData data) =>
				{
					data.OpenedCampaign = App.CurrentCampaign + 1;
					data.OpenedLevel = 0;
				});
				goto IL_184e;
			}
			dataAction9 = action14;
			goto IL_1853;
		}
		goto IL_185b;
	IL_16d7:
		dataAction8 = action8;
		goto IL_16dc;
	IL_16dc:
		BaseGameData<PlayerData>.Save(dataAction8);
		goto IL_16e4;
	IL_185b:
		Text text20 = Text;
		string value14 = Sl.GetValue("GameCampaignCompleted!");
		string text21 = string.Format(value14, Sl.GetValue(_campaign.Name));
		text20.text = text21;
		Text text22 = Text;
		text22.fontSize = Mathf.RoundToInt((float)text22.fontSize * 0.6f);
		_campaignIsCompleted = true;
		goto IL_18bc;
	IL_1ae2:
		TL.Play("GameButtonShow", button.gameObject).SetUpdate(isIndependentUpdate: true);
		goto IL_1afb;
	IL_042c:
		if (App.IsCooperative)
		{
			int num59 = ((1 > currentHealth) ? num2 : 0);
			if (num3 != 0 && (num59 & 1) == 0)
			{
				return;
			}
		}
		else if (currentHealth >= 1 && num3 != 0)
		{
			return;
		}
		IsOver = true;
		completed = false;
		flag = !((1 <= currentHealth) | (num3 != 0));
		if (App.GameType == GameType.Single || App.GameType == GameType.RPGMode)
		{
			Level level8 = _level;
			if (level8 != null)
			{
				LevelType type4 = level8.Type;
				bool flag2;
				if (type4 != LevelType.SurviveTime)
				{
					if (type4 != LevelType.KillCountOfEnemies)
					{
						if (type4 == LevelType.KillThemAll)
						{
							b4 = (byte)((num3 == 0) ? ((currentHealth > 0) ? 1 : ((byte)num2 ^ 1)) : 0);
							goto IL_0f4f;
						}
						goto IL_0f59;
					}
					flag2 = _enemiesKilled < level8.TypeValue;
				}
				else
				{
					float time6 = _time;
					float num60 = level8.TypeValue;
					flag2 = !(num60 <= time6);
				}
				b4 = ((!flag2) ? ((byte)1) : ((byte)0));
				goto IL_0f4f;
			}
			goto IL_0f59;
		}
		if (App.GameType != GameType.Versus)
		{
			goto IL_0f8b;
		}
		num49 = ((completed = 0 < currentHealth) ? 1 : 0);
		goto IL_0f95;
	IL_1523:
		dataAction5 = action3;
		goto IL_1528;
	IL_1530:
		App.CurrentLevel++;
		int currentCampaign2 = App.CurrentCampaign;
		if (currentCampaign2 == BaseGameData<PlayerData>.Cached.OpenedCoopCampaign)
		{
			int currentLevel6 = App.CurrentLevel;
			if (currentLevel6 > BaseGameData<PlayerData>.Cached.OpenedCoopLevel)
			{
				Action<PlayerData> dataAction12 = (PlayerData data) =>
				{
					data.OpenedCoopLevel = App.CurrentLevel;
				};
				BaseGameData<PlayerData>.Save(dataAction12);
			}
		}
		Transform transform6 = Text.transform;
		Vector3 one7 = Vector3.one;
		Vector3 localScale4 = new Vector3(one7.x * 0.25f, one7.y * 0.25f, one7.z * 0.25f);
		transform6.localScale = localScale4;
		int currentLevel7 = App.CurrentLevel;
		if (currentLevel7 < App.CoopCampaigns[App.CurrentCampaign].Levels.Count - 1)
		{
			goto IL_17d6;
		}
		PlayerData cached2 = BaseGameData<PlayerData>.Cached;
		int openedCoopCampaign = cached2.OpenedCoopCampaign;
		if (App.CurrentCampaign + 1 > openedCoopCampaign)
		{
			Action<PlayerData> action15 = __c.__9__48_8;
			if (action15 == null)
			{
				action12 = (__c.__9__48_8 = (PlayerData data) =>
				{
					data.OpenedCoopCampaign = App.CurrentCampaign + 1;
					data.OpenedCoopLevel = 0;
				});
				goto IL_184e;
			}
			dataAction9 = action15;
			goto IL_1853;
		}
		goto IL_185b;
	IL_0f59:
		if (App.GameType == GameType.Single)
		{
			Action action16 = () =>
			{
				LevelWindow.Show(onEnd: true, completed);
			};
			StartCoroutine(Delayed(action16, 0.35f));
		}
		goto IL_0f8b;
	IL_1528:
		BaseGameData<PlayerData>.Save(dataAction5);
		goto IL_1530;
	IL_1afb:
		IsControlsAvailable = false;
		Pause.SetActive(isActive: false);
		Replay.transform.SetActive(isActive: true);
		TL.Play("GameButtonShow", Replay.gameObject).SetDelay(0.35f).SetUpdate(isIndependentUpdate: true);
		goto IL_1b46;
	IL_0f8b:
		num49 = (completed ? 1 : 0);
		goto IL_0f95;
	}

	private void LateUpdate()
	{
		CameraUpdate();
	}

	private void FixedUpdate()
	{
		if (_isReady)
		{
			PlayerControl();
			CpuControl();
		}
	}

	private void OnDestroy()
	{
		if (Pause != null)
		{
			Pause.onClick.RemoveAllListeners();
		}
		if (Replay != null)
		{
			Replay.onClick.RemoveAllListeners();
		}
		if (ReplaySpeedSlider != null)
		{
			ReplaySpeedSlider.onValueChanged.RemoveAllListeners();
		}
		App.GPGSSaveToCloud();
	}

	public void SlowMo(bool twice = false)
	{
		DOTween.Kill(gameObject.transform);
		byte b = ((App.GameType != GameType.SingleEndless && App.GameType != GameType.MultiEndless && twice) ? ((byte)1) : ((byte)0));
		Transform transform = this.transform;
		float slowMoScale = SlowMoScale;
		float num = (((b & 1) == 0) ? 1f : 0.5f);
		float x = Vector3.one.x;
		float y = Vector3.one.y;
		Vector3 localScale = new Vector3(x * slowMoScale * num, y * slowMoScale * num, num * (Vector3.one.z * slowMoScale));
		transform.localScale = localScale;
		Transform target = this.transform;
		Vector3 one = Vector3.one;
		target.DOScale(one, Time.timeScale * 0.15f).SetEase(Ease.OutExpo).SetDelay(0.25f);
	}

	public void CreateHitParticles(Vector2 position, bool withCircle)
	{
		if (_bloodOn)
		{
			ParticlesManager.CreateParticle(ParticlesType.Blood, new Vector3(position.x, position.y), Vector3.zero);
		}
		if (withCircle)
		{
			ParticlesManager.CreateParticle(ParticlesType.HitCircle, new Vector3(position.x, position.y), Vector3.zero);
		}
		bool flag = withCircle;
		AddReplayEvent(ReplayEventType.HitParticles, position, flag);
	}

	public void CreateBlockParticles(Vector2 position)
	{
		ParticlesManager.CreateParticle(ParticlesType.Block, new Vector3(position.x, position.y), Vector3.zero);
		AddReplayEvent(ReplayEventType.BlockParticles, position);
	}

	public void PlayHitSound(bool head = false)
	{
		if (_soundsOn)
		{
			AudioSource audio;
			AudioClip clip;
			if (head)
			{
				audio = _audio;
				clip = HeadAudioClip;
			}
			else
			{
				AudioClip[] hitAudioClips = HitAudioClips;
				int num = UnityEngine.Random.Range(0, hitAudioClips.Length);
				audio = _audio;
				clip = hitAudioClips[num];
			}
			audio.PlayOneShot(clip);
		}
	}

	public void PlaySwordSound()
	{
		if (_soundsOn)
		{
			AudioClip[] swordAudioClips = SwordAudioClips;
			_audio.PlayOneShot(swordAudioClips[UnityEngine.Random.Range(0, swordAudioClips.Length)]);
		}
	}

	public void PlayBlockSound()
	{
		if (_soundsOn)
		{
			AudioClip[] blockAudioClips = BlockAudioClips;
			_audio.PlayOneShot(blockAudioClips[UnityEngine.Random.Range(0, blockAudioClips.Length)]);
		}
	}

	public void PlayDeathSound()
	{
		if (_soundsOn)
		{
			_audio.PlayOneShot(DeathAudioClip);
		}
	}

	public void PlayShootSound()
	{
		if (_soundsOn)
		{
			_audio.PlayOneShot(ShootAudioClip);
		}
	}

	public void ActivateBooster(BoosterType type)
	{
		__Rewind.Note("2 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on; load: address without a typed base");
		long bits = 0L;
		int currentHealth = Player1Stickman.CurrentHealth;
		bool isCooperative = App.IsCooperative;
		if (isCooperative && 0 >= currentHealth)
		{
			if (1 > Player2Stickman.CurrentHealth)
			{
				return;
			}
		}
		else if (!isCooperative && currentHealth < 1)
		{
			return;
		}
		if (_wasBooster)
		{
			return;
		}
		_wasBooster = true;
		if (type != BoosterType.Kill)
		{
			float y;
			float x;
			float y2;
			float x2;
			float z;
			int type2;
			switch (type)
			{
				default:
					return;
				case BoosterType.Health:
					{
						Player1Stickman.Heal();
						Vector2 position3 = Player1Stickman.Position;
						Vector3 point2 = new Vector3(position3.x, position3.y);
						ParticlesManager.CreateParticle(ParticlesType.Health, point2, Vector3.zero);
						if (!App.IsCooperative)
						{
							return;
						}
						Player2Stickman.Heal();
						Vector2 position4 = Player2Stickman.Position;
						Vector3 zero2 = Vector3.zero;
						y = zero2.y;
						x = position4.x;
						y2 = position4.y;
						x2 = zero2.x;
						z = zero2.z;
						type2 = 2;
						break;
					}
				case BoosterType.Strength:
					{
						Stickman player1Stickman = Player1Stickman;
						player1Stickman.Damage <<= 1;
						Vector2 position = player1Stickman.Position;
						Vector3 point = new Vector3(position.x, position.y);
						ParticlesManager.CreateParticle(ParticlesType.Strength, point, Vector3.zero);
						if (!App.IsCooperative)
						{
							return;
						}
						Stickman player2Stickman = Player2Stickman;
						player2Stickman.Damage <<= 1;
						Vector2 position2 = player2Stickman.Position;
						Vector3 zero = Vector3.zero;
						y = zero.y;
						x = position2.x;
						y2 = position2.y;
						x2 = zero.x;
						z = zero.z;
						type2 = 3;
						break;
					}
			}
			Vector3 point3 = new Vector3(x, y2);
			Vector3 rotation = new Vector3(x2, y, z);
			ParticlesManager.CreateParticle((ParticlesType)type2, point3, rotation);
		}
		else
		{
			List<Stickman> stickmen = _stickmen;
			Func<Stickman, bool> predicate = (Stickman s) => !s.IsPlayer;
			IEnumerable<Stickman> source = stickmen.Where(predicate);
			Func<Stickman, int> keySelector = (Stickman s) => s.CurrentHealth;
			source.OrderByDescending(keySelector).FirstOrDefault();
			if (__Rewind.Reference<UnityEngine.Object>(bits) != null)
			{
				__Rewind.Opaque<Stickman>("__receiver(local32)").Hit(__Rewind.Opaque<int>("__load4((local32 + 284L))"));
			}
		}
	}

	public void AddStickmanKey(Stickman stickman)
	{
		StickmanTimeline timeline = _stickmanTimeLines[stickman.Id];
		StickmanKey item = new StickmanKey(Time.time - _replayStartTime, stickman.GetPose());
		timeline.Keys.Add(item);
	}

	public void AddReplayEvent(ReplayEventType type, Vector2 position, object data = null)
	{
		List<ReplayEvent> events = _events;
		float time = Time.time;
		float replayStartTime = _replayStartTime;
		ReplayEvent item = new ReplayEvent(time - replayStartTime, type, position, data);
		events.Add(item);
	}

	public void AddWeaponKey(BaseWeapon weapon)
	{
		WeaponTimeline timeline = _weaponTimeLines[weapon.Id];
		WeaponKey item = new WeaponKey(Time.time - _replayStartTime, weapon.GetPoses(), weapon.GetAdditionalPose());
		timeline.Keys.Add(item);
	}

	public FlyingText CreateText(string text, Color color, Vector2 position, int size = 0, float time = 0f, float moveSpeed = -1f, float moveTime = 0f, float fadeDelay = 0f)
	{
		FlyingText flyingText = UnityEngine.Object.Instantiate(FlyingTextPrefab);
		flyingText.TextMesh.text = text;
		flyingText.transform.position = new Vector3(position.x, position.y);
		flyingText.TextMesh.color = color;
		if (size >= 1)
		{
			flyingText.TextMesh.fontSize = size;
		}
		if (0f < time)
		{
			flyingText.LifeTime = time;
		}
		if (-1f < moveSpeed)
		{
			flyingText.MoveSpeed = moveSpeed;
		}
		if (0f < moveTime)
		{
			flyingText.MoveTime = moveTime;
		}
		if (0f < fadeDelay)
		{
			flyingText.FadeDelay = fadeDelay;
		}
		return flyingText;
	}

	[ContextMenu("Complete Level")]
	private void CompleteLevel()
	{
		List<Stickman> stickmen = _stickmen;
		Func<Stickman, bool> predicate = (Stickman s) => !s.IsPlayer;
		IEnumerable<Stickman> enumerable = stickmen.Where(predicate);
		foreach (Stickman item in enumerable)
		{
			item.Hit(item.CurrentHealth);
		}
	}

	[ContextMenu("Health Booster")]
	private void HealthBooster()
	{
		ActivateBooster(BoosterType.Health);
	}

	[ContextMenu("Strength Booster")]
	private void StrengthBooster()
	{
		ActivateBooster(BoosterType.Strength);
	}

	[ContextMenu("Kill Booster")]
	private void KillBooster()
	{
		ActivateBooster(BoosterType.Kill);
	}

	private void CameraUpdate()
	{
		List<Stickman> stickmen = _stickmen;
		Func<Stickman, bool> predicate = (Stickman s) => s.CurrentHealth >= 1 && s.gameObject.activeSelf;
		List<Stickman> list = stickmen.Where(predicate).ToList();
		if (list.Count != 0)
		{
			Func<Stickman, float> selector = (Stickman s) => s.Position.x;
			float num = list.Min(selector);
			Func<Stickman, float> selector2 = (Stickman s) => s.Position.x;
			float num2 = list.Max(selector2);
			Func<Stickman, float> selector3 = (Stickman s) => s.Position.y;
			float num3 = list.Max(selector3);
			Func<Stickman, float> selector4 = (Stickman s) => s.Position.y;
			float num4 = list.Min(selector4);
			Camera mainCamera = MainCamera;
			float num5 = num + -3f;
			float num6 = num2 + 3f;
			float num7 = num3 + 3f;
			float num8 = num4 + -3f;
			float num9 = num6 - num5;
			float num10 = num7 - num8;
			float num11 = ((!(num10 < num9)) ? (num10 * 1.5f) : (num9 * 0.85f)) * 0.5f;
			float cameraZ = _cameraZ;
			float orthographicSize = mainCamera.orthographicSize;
			float smoothTime = CameraSmoothTime * Mathf.Max(Time.timeScale, 0.01f);
			mainCamera.orthographicSize = Mathf.SmoothDamp(orthographicSize, (!(num11 < 20f)) ? num11 : 20f, ref _cameraSizeVelocity, smoothTime, 300f, Time.unscaledDeltaTime);
			Transform transform = MainCamera.transform;
			Vector3 position = MainCamera.transform.position;
			Vector3 position2 = Vector3.SmoothDamp(position, new Vector3((num5 + num6) * 0.5f, (num7 + num8) * 0.5f, cameraZ), ref _cameraPositionVelocity, smoothTime, 300f, Time.unscaledDeltaTime);
			transform.position = position2;
		}
	}

	private void PlayerControl()
	{
		if (Player1Stickman != null && Player1Stickman.CurrentHealth >= 1)
		{
			float num;
			float num2;
			if (Player1Joystick != null)
			{
				if (Player1Joystick.gameObject.activeSelf)
				{
					vJoystick player1Joystick = Player1Joystick;
					num = player1Joystick.Value.x;
					num2 = player1Joystick.Value.y;
				}
				else
				{
					num = 0f;
					num2 = 0f;
				}
			}
			else
			{
				num = 0f;
				num2 = 0f;
			}
			bool key = Input.GetKey(KeyCode.LeftArrow);
			bool key2 = Input.GetKey(KeyCode.RightArrow);
			bool key3 = Input.GetKey(KeyCode.UpArrow);
			float num3 = ((!key) ? num : (num + -1f));
			float num4 = ((!key) ? num2 : (num2 + 0f));
			float num5 = ((!key2) ? num3 : (num3 + 1f));
			float num6 = ((!key2) ? num4 : (num4 + 0f));
			float num7 = ((!key3) ? num5 : (num5 + 0f));
			float num8 = ((!key3) ? num6 : (num6 + 1f));
			bool key4 = Input.GetKey(KeyCode.DownArrow);
			Vector2 direction = new Vector2((!key4) ? num7 : (num7 + 0f), (!key4) ? num8 : (num8 + -1f));
			if (direction.sqrMagnitude > 0.0001f)
			{
				Player1Stickman.Move(direction);
			}
			else
			{
				AutoMovePlayer(Player1Stickman);
			}
		}
		if (!(Player2Stickman != null) || Player2Stickman.CurrentHealth < 1)
		{
			return;
		}
		float num9;
		float num10;
		if (Player2Joystick != null)
		{
			if (Player2Joystick.gameObject.activeSelf)
			{
				vJoystick player2Joystick = Player2Joystick;
				num9 = player2Joystick.Value.x;
				num10 = player2Joystick.Value.y;
			}
			else
			{
				num9 = 0f;
				num10 = 0f;
			}
		}
		else
		{
			num9 = 0f;
			num10 = 0f;
		}
		bool key5 = Input.GetKey(KeyCode.A);
		bool key6 = Input.GetKey(KeyCode.D);
		bool key7 = Input.GetKey(KeyCode.W);
		float num11 = ((!key5) ? num9 : (num9 + -1f));
		float num12 = ((!key5) ? num10 : (num10 + 0f));
		float num13 = ((!key6) ? num11 : (num11 + 1f));
		float num14 = ((!key6) ? num12 : (num12 + 0f));
		float num15 = ((!key7) ? num13 : (num13 + 0f));
		float num16 = ((!key7) ? num14 : (num14 + 1f));
		bool key8 = Input.GetKey(KeyCode.S);
		Vector2 direction2 = new Vector2((!key8) ? num15 : (num15 + 0f), (!key8) ? num16 : (num16 + -1f));
		if (direction2.sqrMagnitude > 0.0001f)
		{
			Player2Stickman.Move(direction2);
		}
		else if (Player2Stickman.IsPlayer)
		{
			AutoMovePlayer(Player2Stickman);
		}
	}

	private void AutoMovePlayer(Stickman player)
	{
		Stickman target = null;
		float best = float.MaxValue;
		for (int i = 0; i < _stickmen.Count; i++)
		{
			Stickman s = _stickmen[i];
			if (s.IsPlayer || s.CurrentHealth < 1)
			{
				continue;
			}
			Vector2 d = player.Position - s.Position;
			float dist = (float)Math.Sqrt(d.x * d.x + d.y * d.y);
			if (dist < best)
			{
				best = dist;
				target = s;
			}
		}
		if (target == null)
		{
			return;
		}
		Vector2 delta = target.Position - player.Position;
		float yDir = (-20f < delta.y) ? 1f : 0f;
		player.Move(new Vector2(delta.x, yDir));
	}

	private void CpuControl()
	{
		List<Stickman> source = new List<Stickman>();
		List<Stickman> list = new List<Stickman>();
		for (int i = 0; i < _stickmen.Count; i++)
		{
			Stickman s = _stickmen[i];
			if (s.IsPlayer && s.CurrentHealth > 0)
			{
				source.Add(s);
			}
			else if (!s.IsPlayer && s != Player1Stickman && s != Player2Stickman)
			{
				list.Add(s);
			}
		}
		if (list.Count < 1)
		{
			return;
		}
		for (int num = 0; num < list.Count; num++)
		{
			Stickman cpuStickman = list[num];
			if (cpuStickman.CurrentHealth > 0)
			{
				Stickman target = null;
				float best = float.MaxValue;
				for (int i = 0; i < source.Count; i++)
				{
					Vector2 d = cpuStickman.Position - source[i].Position;
					float dist = (float)Math.Sqrt(d.x * d.x + d.y * d.y);
					if (dist < best)
					{
						best = dist;
						target = source[i];
					}
				}
				Vector2 position = cpuStickman.Position;
				Collider[] array = Physics.OverlapSphere(new Vector3(position.x, position.y), cpuStickman.Difficulty + 15);
				int frameHash;
				unchecked
				{
					frameHash = Time.frameCount * -286331153 + 143165576;
				}
				uint rotatedFrameHash = ((uint)frameHash >> 3) | ((uint)frameHash << 29);
				if (rotatedFrameHash <= 0x02222222u && UnityEngine.Random.Range(0, 100) > cpuStickman.Difficulty * 10)
				{
					cpuStickman.TimeToWait = 1f;
				}
				if (target == null || target.CurrentHealth < 1 || cpuStickman.TimeToWait > 0f)
				{
					if (array.Length == 0)
					{
						cpuStickman.Move(Vector2.up);
					}
				}
				else
				{
					Vector2 delta = target.Position - cpuStickman.Position;
					float y = (-20f < delta.y) ? 1f : 0f;
					float xDir = delta.x;
					float yDir = y;
					if (Math.Abs((float)Math.Sqrt(delta.x * delta.x + delta.y * delta.y)) < 30f)
					{
						Vector2 velocity = cpuStickman.Velocity;
						if (20f < (float)Math.Sqrt(velocity.x * velocity.x + velocity.y * velocity.y) && cpuStickman.IsUseRoll)
						{
							xDir = 0f - delta.x;
							yDir = -1f;
						}
					}
					for (int i = 0; i < array.Length; i++)
					{
						if (array[i].GetComponent<DamagableObject>() != null)
						{
							Vector3 obstacle = array[i].transform.position;
							xDir = (cpuStickman.Position.x <= obstacle.x) ? -1f : 1f;
							yDir = (cpuStickman.Position.y <= obstacle.y) ? -1f : 1f;
							UnityEngine.Debug.DrawLine(new Vector3(cpuStickman.Position.x, cpuStickman.Position.y), obstacle);
						}
					}
					cpuStickman.Move(new Vector2(xDir, yDir));
				}
			}
			else
			{
				_enemiesKilled++;
				StartCoroutine(Delayed(() => cpuStickman.Destroy(), 5f));
				if (App.GameType == GameType.Single && App.CurrentCampaign >= 0)
				{
					BaseGameData<PlayerData>.Save(data =>
					{
						data.Money = cpuStickman.Money + data.Money;
						Money.text = data.Money.ToString();
					});
					FlyingText flyingText = UnityEngine.Object.Instantiate(MoneyFlyingTextPrefab);
					flyingText.TextMesh.text = cpuStickman.Money.ToString();
					flyingText.transform.position = new Vector3(cpuStickman.Position.x, cpuStickman.Position.y, -1f);
				}
				else if (App.GameType == GameType.RPGMode)
				{
					int exp = cpuStickman.Money;
					if (cpuStickman.WeaponL != null)
					{
						exp += 5;
					}
					if (cpuStickman.WeaponR != null)
					{
						exp += 5;
					}
					BaseGameData<PlayerData>.Save(data => data.Exp = exp + data.Exp);
					Exp.text = BaseGameData<PlayerData>.Cached.Exp.ToString();
					FlyingText flyingText2 = UnityEngine.Object.Instantiate(ExpFlyingTextPrefab);
					flyingText2.TextMesh.text = exp.ToString();
					flyingText2.transform.position = new Vector3(cpuStickman.Position.x, cpuStickman.Position.y, -1f);
				}
				_deadStickmen.Add(cpuStickman);
				_stickmen.Remove(cpuStickman);
			}
		}
	}

	private void GiveWeaponL(Stickman stickman, WeaponType weaponType, int damage = 0)
	{
		if (weaponType != WeaponType.None)
		{
			BaseWeapon baseWeapon = App.CreateWeapon(weaponType);
			if (damage >= 1)
			{
				baseWeapon.DamageMultiplier = 1f;
				baseWeapon.AdditionalDamage = damage;
			}
			if (App.GameType == GameType.RPGMode)
			{
				baseWeapon.CanBeReleased = false;
			}
			Transform transform = baseWeapon.transform;
			Vector3 position = stickman.WeaponLTransform.position;
			transform.position = position;
			Transform transform2 = baseWeapon.transform;
			Quaternion rotation = stickman.WeaponLTransform.rotation;
			transform2.rotation = rotation;
			AddWeapon(baseWeapon, weaponType);
			baseWeapon.SetToStickman(stickman, stickman.WeaponLTransform.parent.GetComponent<StickmanPart>());
		}
	}

	private void GiveWeaponR(Stickman stickman, WeaponType weaponType, int damage = 0)
	{
		if (weaponType != WeaponType.None)
		{
			BaseWeapon baseWeapon = App.CreateWeapon(weaponType);
			if (damage >= 1)
			{
				baseWeapon.DamageMultiplier = 1f;
				baseWeapon.AdditionalDamage = damage;
			}
			if (App.GameType == GameType.RPGMode)
			{
				baseWeapon.CanBeReleased = false;
			}
			Transform transform = baseWeapon.transform;
			Vector3 position = stickman.WeaponRTransform.position;
			transform.position = position;
			Transform transform2 = baseWeapon.transform;
			Quaternion rotation = stickman.WeaponRTransform.rotation;
			transform2.rotation = rotation;
			AddWeapon(baseWeapon, weaponType);
			baseWeapon.SetToStickman(stickman, stickman.WeaponRTransform.parent.GetComponent<StickmanPart>());
		}
	}

	private Vector2 GetFreePosition()
	{
		__Rewind.Note("1 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on");
		long num = 0L;
		int num2 = 0;
		while (true)
		{
			int num3 = UnityEngine.Random.Range(-35, 35);
			int num4 = UnityEngine.Random.Range(3, 40);
			List<Stickman> stickmen = _stickmen;
			float num5 = num3;
			float num6 = num4;
			int num7 = 0;
			int num10;
			while (true)
			{
				if (stickmen.Count > num7)
				{
					_ = stickmen[num7];
					Vector2 position = stickmen[num7].Position;
					float num8 = num5 - position.x;
					float num9 = num6 - position.y;
					if (15f < (float)Math.Sqrt(num8 * num8 + num9 * num9))
					{
						stickmen = _stickmen;
						num7++;
						continue;
					}
					num10 = num2 + 1;
					if (num10 != 10)
					{
						break;
					}
				}
				return new Vector2(num5, num6);
			}
			num2 = num10;
		}
	}

	private void AddStickman(Stickman stickman, StickmanType type, int head = -1)
	{
		_stickmen.Add(stickman);
		_stickmanTimeLines.Add(stickman.Id, new StickmanTimeline(type, head));
	}

	private static void PlaceStickman(Stickman stickman, float x, float y)
	{
		stickman.gameObject.SetActive(true);
		stickman.transform.position = new Vector3(x, y, 0f);
		stickman.Color = stickman.Color;
		Rigidbody[] bodies = stickman.GetComponentsInChildren<Rigidbody>();
		for (int i = 0; i < bodies.Length; i++)
		{
			Rigidbody body = bodies[i];
			body.position = body.transform.position;
			body.linearVelocity = Vector3.zero;
			body.angularVelocity = Vector3.zero;
		}
		Renderer[] renderers = stickman.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < renderers.Length; i++)
		{
			renderers[i].enabled = true;
		}
	}

	private void AddWeapon(BaseWeapon weapon, WeaponType type)
	{
		_weapons.Add(weapon);
		_weaponTimeLines.Add(weapon.Id, new WeaponTimeline(type));
	}

	private IEnumerator Delayed(Action action, float delay)
	{
		yield return new WaitForSeconds(delay);
		if (action != null)
		{
			action();
		}
	}

	private void PauseOnClicked()
	{
		GameWindow gameWindow2;
		string lockText;
		byte isLocked;
		string key;
		GameWindow gameWindow3;
		if (App.GameType == GameType.Single)
		{
			GameWindow gameWindow = GameWindow;
			if (!_wasBooster)
			{
				gameWindow2 = gameWindow;
				lockText = null;
				isLocked = 0;
				goto IL_004e;
			}
			key = "OnlyOneBooster";
			gameWindow3 = gameWindow;
		}
		else
		{
			gameWindow3 = GameWindow;
			key = "BoostersUnavailable";
		}
		string value = Sl.GetValue(key);
		gameWindow2 = gameWindow3;
		lockText = value;
		isLocked = 1;
		goto IL_004e;
	IL_004e:
		gameWindow2.Show(isLocked != 0, lockText);
	}

	private void ReplayOnClicked()
	{
		if (App.Replay != null)
		{
			App.Replay = null;
			SceneManager.LoadScene(_campaignIsCompleted ? 1 : 2);
		}
		else
		{
			LoadReplay();
		}
	}

	private IEnumerator RecordReplay(float frequency)
	{
		_replayStartTime = Time.time;
		while (true)
		{
			for (int i = 0; i < _stickmen.Count; i++)
			{
				Stickman stickman = _stickmen[i];
				if (stickman != null)
				{
					AddStickmanKey(stickman);
				}
			}
			for (int i = 0; i < _deadStickmen.Count; i++)
			{
				Stickman stickman = _deadStickmen[i];
				if (stickman != null)
				{
					AddStickmanKey(stickman);
				}
			}
			for (int i = 0; i < _weapons.Count; i++)
			{
				BaseWeapon weapon = _weapons[i];
				if (weapon != null)
				{
					AddWeaponKey(weapon);
				}
			}
			_replayLength = Time.time - _replayStartTime;
			yield return new WaitForSeconds(frequency);
		}
	}

	private void StopReplay()
	{
		StopAllCoroutines();
	}

	private void LoadReplay()
	{
		StopAllCoroutines();
		Replay replay = new Replay();
		List<StickmanTimeline> stickmanTimelines = replay.StickmanTimelines;
		stickmanTimelines.AddRange(_stickmanTimeLines.Values);
		List<WeaponTimeline> weaponTimelines = replay.WeaponTimelines;
		weaponTimelines.AddRange(_weaponTimeLines.Values);
		replay.EventsTimeline.Keys.AddRange(_events);
		App.Replay = replay;
		SceneManager.LoadScene(2);
	}

	private unsafe void ReplayUpdate()
	{
		__Rewind.Note("64 part(s) of this method were not recovered: store: absolute address 0x1AA72AA; load: address without a typed base; an instance method called on an object of a type it cannot be called on; load: absolute address 0x1AA72AA");
		long num = 0L;
		Vector2 position = default;
		Vector2 position2 = default;
		if (_stickmen.Count != App.Replay.StickmanTimelines.Count)
		{
			return;
		}
		int num2 = 0;
		while (true)
		{
			if (1 == 0)
			{
				__Rewind.Effect("__store1(27947690L, 1)");
			}
			if (App.Replay.StickmanTimelines.Count > num2)
			{
				if (1 == 0)
				{
					__Rewind.Effect("__store1(27947690L, 1)");
				}
				_ = App.Replay.StickmanTimelines[num2];
				_ = _stickmen[num2];
				_ = __Rewind.Opaque<List<StickmanKey>>("__receiver(__load8((local41 + 24L)))")[0];
				float time = _time;
				int num3 = __Rewind.Opaque<int>("__load4((local41 + 16L))");
				if (!(time < *(float*)(&num3)))
				{
					long num4 = __Rewind.Opaque<long>("__load8((local41 + 24L))");
					_ = __Rewind.Opaque<List<StickmanKey>>("__receiver(t42)")[__Rewind.Opaque<int>("__load4((t42 + 24L))") + -1];
					int num5 = __Rewind.Opaque<int>("__load4((local41 + 16L))");
					if (!(*(float*)(&num5) < _time))
					{
						if (!__Rewind.Opaque<Component>("__receiver(local41)").gameObject.activeSelf)
						{
							__Rewind.Opaque<Component>("__receiver(local41)").gameObject.SetActive(value: true);
						}
						_ = __Rewind.Opaque<List<StickmanKey>>("__receiver(__load8((local41 + 24L)))")[0];
						long num6 = __Rewind.Opaque<long>("__load8((local41 + 24L))");
						_ = __Rewind.Opaque<List<StickmanKey>>("__receiver(t43)")[__Rewind.Opaque<int>("__load4((t43 + 24L))") + -1];
						long bits = __Rewind.Opaque<long>("__load8((local41 + 24L))");
						int num7 = 0;
						while (true)
						{
							int num8 = num7 + 1;
							if (__Rewind.Opaque<int>("__load4((m1 + 24L))") > num8)
							{
								_ = __Rewind.Reference<List<StickmanKey>>(bits)[num8];
								float time2 = _time;
								int num9 = __Rewind.Opaque<int>("__load4((local41 + 16L))");
								if (!(time2 < *(float*)(&num9)))
								{
									long num10 = __Rewind.Opaque<long>("__load8((local41 + 24L))");
									int num11 = num7 + 1;
									if (num10 == 0L)
									{
										break;
									}
									bits = num10;
									num7 = num11;
									continue;
								}
								_ = __Rewind.Opaque<List<StickmanKey>>("__receiver(__load8((local41 + 24L)))")[num7];
								_ = __Rewind.Opaque<List<StickmanKey>>("__receiver(__load8((local41 + 24L)))")[num7 + 1];
							}
							long num12 = num;
							long num13 = num;
							int num14 = __Rewind.Opaque<int>("__load4((m3 + 16L))");
							Stickman stickman = __Rewind.Opaque<Stickman>("__receiver(local41)");
							StickmanPose poseStart = __Rewind.Opaque<StickmanPose>("__load8((m3 + 24L))");
							StickmanPose poseEnd = __Rewind.Opaque<StickmanPose>("__load8((m4 + 24L))");
							float num15 = _time - *(float*)(&num14);
							int num16 = __Rewind.Opaque<int>("__load4((m4 + 16L))");
							stickman.SetPose(poseStart, poseEnd, num15 / (*(float*)(&num16) - *(float*)(&num14)));
							goto IL_02da;
						}
						break;
					}
					if (__Rewind.Opaque<Component>("__receiver(local41)").gameObject.activeSelf)
					{
						__Rewind.Opaque<Component>("__receiver(local41)").gameObject.SetActive(value: false);
					}
				}
				goto IL_02da;
			}
			int num17 = 0;
			while (true)
			{
				if (__Rewind.Opaque<byte>("__load1(27947690L)") == 0)
				{
					__Rewind.Effect("__store1(27947690L, 1)");
				}
				if (App.Replay.WeaponTimelines.Count > num17)
				{
					if (__Rewind.Opaque<byte>("__load1(27947690L)") == 0)
					{
						__Rewind.Effect("__store1(27947690L, 1)");
					}
					_ = App.Replay.WeaponTimelines[num17];
					_ = _weapons[num17];
					_ = __Rewind.Opaque<List<WeaponKey>>("__receiver(__load8((local41 + 24L)))")[0];
					float time3 = _time;
					int num18 = __Rewind.Opaque<int>("__load4((local41 + 16L))");
					if (!(time3 < *(float*)(&num18)))
					{
						long num19 = __Rewind.Opaque<long>("__load8((local41 + 24L))");
						_ = __Rewind.Opaque<List<WeaponKey>>("__receiver(t51)")[__Rewind.Opaque<int>("__load4((t51 + 24L))") + -1];
						int num20 = __Rewind.Opaque<int>("__load4((local41 + 16L))");
						if (!(*(float*)(&num20) < _time))
						{
							if (!__Rewind.Opaque<Component>("__receiver(local41)").gameObject.activeSelf)
							{
								__Rewind.Opaque<Component>("__receiver(local41)").gameObject.SetActive(value: true);
							}
							_ = __Rewind.Opaque<List<WeaponKey>>("__receiver(__load8((local41 + 24L)))")[0];
							long num21 = __Rewind.Opaque<long>("__load8((local41 + 24L))");
							_ = __Rewind.Opaque<List<WeaponKey>>("__receiver(t52)")[__Rewind.Opaque<int>("__load4((t52 + 24L))") + -1];
							long bits2 = __Rewind.Opaque<long>("__load8((local41 + 24L))");
							int num22 = 0;
							while (true)
							{
								int num23 = num22 + 1;
								if (__Rewind.Opaque<int>("__load4((m6 + 24L))") > num23)
								{
									_ = __Rewind.Reference<List<WeaponKey>>(bits2)[num23];
									float time4 = _time;
									int num24 = __Rewind.Opaque<int>("__load4((local41 + 16L))");
									if (!(time4 < *(float*)(&num24)))
									{
										long num25 = __Rewind.Opaque<long>("__load8((local41 + 24L))");
										int num26 = num22 + 1;
										if (num25 == 0L)
										{
											break;
										}
										bits2 = num25;
										num22 = num26;
										continue;
									}
									_ = __Rewind.Opaque<List<WeaponKey>>("__receiver(__load8((local41 + 24L)))")[num22];
									_ = __Rewind.Opaque<List<WeaponKey>>("__receiver(__load8((local41 + 24L)))")[num22 + 1];
								}
								long num27 = num;
								long num28 = num;
								__Rewind.Effect("__load4((m22 + 16L))");
								__Rewind.Effect("__load4((m23 + 16L))");
								long num29 = __Rewind.Opaque<long>("__load8(local41)");
								__Rewind.Effect("__call_indirect(__load8((t60 + 488L)), local41, __load8((m22 + 24L)), __load8((m23 + 24L)), __load8((t60 + 496L)))");
								long num30 = __Rewind.Opaque<long>("__load8(local41)");
								__Rewind.Effect("__call_indirect(__load8((t63 + 504L)), local41, __load8((m22 + 32L)), __load8((m23 + 32L)), __load8((t63 + 512L)))");
								goto IL_0571;
							}
							break;
						}
						if (__Rewind.Opaque<Component>("__receiver(local41)").gameObject.activeSelf)
						{
							__Rewind.Opaque<Component>("__receiver(local41)").gameObject.SetActive(value: false);
						}
					}
					goto IL_0571;
				}
				int num31 = 0;
				while (true)
				{
					if (__Rewind.Opaque<byte>("__load1(27947690L)") == 0)
					{
						__Rewind.Effect("__store1(27947690L, 1)");
					}
					if (App.Replay.EventsTimeline.Keys.Count <= num31)
					{
						break;
					}
					if (__Rewind.Opaque<byte>("__load1(27947690L)") == 0)
					{
						__Rewind.Effect("__store1(27947690L, 1)");
					}
					_ = App.Replay.EventsTimeline.Keys[num31];
					float time5 = _time;
					int num32 = __Rewind.Opaque<int>("__load4((local41 + 16L))");
					if (!(time5 < *(float*)(&num32)))
					{
						float num33 = *(float*)(&num32);
						int num34 = __Rewind.Opaque<int>("__load4((local41 + 20L))");
						if (!(num33 + *(float*)(&num34) < time5) && !_events.Contains(__Rewind.Reference<ReplayEvent>(num)))
						{
							_events.Add(__Rewind.Reference<ReplayEvent>(num));
							switch (__Rewind.Opaque<int>("__load4((local41 + 24L))"))
							{
								case 0:
									{
										int num37 = __Rewind.Opaque<int>("__load4((local41 + 28L))");
										int num38 = __Rewind.Opaque<int>("__load4((local41 + 32L))");
										position.x = *(float*)(&num37);
										position.y = *(float*)(&num38);
										CreateHitParticles(position, (bool)__Rewind.Opaque<object>("__load8((local41 + 40L))"));
										break;
									}
								case 1:
									{
										int num35 = __Rewind.Opaque<int>("__load4((local41 + 28L))");
										position2.x = *(float*)(&num35);
										int num36 = __Rewind.Opaque<int>("__load4((local41 + 32L))");
										position2.y = *(float*)(&num36);
										CreateBlockParticles(position2);
										break;
									}
							}
						}
					}
					num31++;
				}
				float time6 = _time;
				float num39 = (_time = time6 + Time.deltaTime);
				if (_replayLength <= num39)
				{
					SceneManager.LoadScene(2);
				}
				return;
			IL_0571:
				num17++;
			}
			break;
		IL_02da:
			num2++;
		}
		throw new NullReferenceException();
	}
}
