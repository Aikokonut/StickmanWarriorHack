using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace VG.Utilites
{
	public class ScreenManager : MonoBehaviour
	{
		private static ScreenManager _instance;

		[CompilerGenerated]
		private static Action<IScreen> m_ScreenHide;

		[CompilerGenerated]
		private static Action<IScreen> m_ScreenShow;

		private readonly Dictionary<Type, IScreen> _menus = new Dictionary<Type, IScreen>();

		private IScreen _current;

		private bool _isShowing;

		public static IScreen Last { get; private set; }

		public static event Action<IScreen> ScreenHide
		{
			[CompilerGenerated]
			add
			{
				Action<IScreen> action = ScreenManager.m_ScreenHide;
				while (true)
				{
					Delegate obj = Delegate.Combine(action, value);
					Action<IScreen> value2;
					if ((object)obj != null)
					{
						Action<IScreen> action2 = obj as Action<IScreen>;
						value2 = action2;
					}
					else
					{
						value2 = null;
					}
					Action<IScreen> action3 = Interlocked.CompareExchange(ref ScreenManager.m_ScreenHide, value2, action);
					if ((object)action3 == action)
					{
						break;
					}
					action = action3;
				}
			}
			[CompilerGenerated]
			remove
			{
				Action<IScreen> action = ScreenManager.m_ScreenHide;
				while (true)
				{
					Delegate obj = Delegate.Remove(action, value);
					Action<IScreen> value2;
					if ((object)obj != null)
					{
						Action<IScreen> action2 = obj as Action<IScreen>;
						value2 = action2;
					}
					else
					{
						value2 = null;
					}
					Action<IScreen> action3 = Interlocked.CompareExchange(ref ScreenManager.m_ScreenHide, value2, action);
					if ((object)action3 == action)
					{
						break;
					}
					action = action3;
				}
			}
		}

		public static event Action<IScreen> ScreenShow
		{
			[CompilerGenerated]
			add
			{
				Action<IScreen> action = ScreenManager.m_ScreenShow;
				while (true)
				{
					Delegate obj = Delegate.Combine(action, value);
					Action<IScreen> value2;
					if ((object)obj != null)
					{
						Action<IScreen> action2 = obj as Action<IScreen>;
						value2 = action2;
					}
					else
					{
						value2 = null;
					}
					Action<IScreen> action3 = Interlocked.CompareExchange(ref ScreenManager.m_ScreenShow, value2, action);
					if ((object)action3 == action)
					{
						break;
					}
					action = action3;
				}
			}
			[CompilerGenerated]
			remove
			{
				Action<IScreen> action = ScreenManager.m_ScreenShow;
				while (true)
				{
					Delegate obj = Delegate.Remove(action, value);
					Action<IScreen> value2;
					if ((object)obj != null)
					{
						Action<IScreen> action2 = obj as Action<IScreen>;
						value2 = action2;
					}
					else
					{
						value2 = null;
					}
					Action<IScreen> action3 = Interlocked.CompareExchange(ref ScreenManager.m_ScreenShow, value2, action);
					if ((object)action3 == action)
					{
						break;
					}
					action = action3;
				}
			}
		}

		private void Awake()
		{
			_instance = this;
			IScreen[] componentsInChildren = GetComponentsInChildren<IScreen>(includeInactive: true);
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				IScreen screen = componentsInChildren[num];
				Dictionary<Type, IScreen> menus = _menus;
				menus.Add(screen.GetType(), screen);
				((MonoBehaviour)screen).gameObject.SetActive(value: false);
				long num2 = num + 1L;
				if (num + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = num2;
			}
		}

		public static void Show<T>() where T : IScreen
		{
			Show<T>(null);
		}

		public static void Show<T>(object data) where T : IScreen
		{
			string text;
			string message;
			if (_instance == null)
			{
				text = "ScreenManager: there is no instance";
			}
			else
			{
				ScreenManager instance = _instance;
				if (!instance._isShowing)
				{
					Dictionary<Type, IScreen> menus = instance._menus;
					if (menus.ContainsKey(typeof(T)))
					{
						ScreenManager instance2 = _instance;
						instance2.StartCoroutine(instance2.DoShow(menus[typeof(T)], data));
						return;
					}
					Type typeFromHandle = typeof(T);
					string text2 = "ScreenManager: does not contain screen " + typeFromHandle.Name;
					message = text2;
					goto IL_0041;
				}
				text = "ScreenManager: is still showing screen";
			}
			message = text;
			goto IL_0041;
			IL_0041:
			Debug.LogWarning(message);
		}

		public static void Show(IScreen screen, object data = null)
		{
			string message;
			if (_instance == null)
			{
				message = "ScreenManager: there is no instance";
			}
			else
			{
				ScreenManager instance = _instance;
				if (instance._isShowing)
				{
					message = "ScreenManager: is still showing screen";
				}
				else
				{
					if (instance._menus.ContainsValue(screen))
					{
						ScreenManager instance2 = _instance;
						instance2.StartCoroutine(instance2.DoShow(screen, data));
						return;
					}
					Type type = screen.GetType();
					string text = "ScreenManager: does not contain screen " + type.Name;
					message = text;
				}
			}
			Debug.LogWarning(message);
		}

		public static bool IsCurrent<T>() where T : IScreen
		{
			if (!(_instance == null))
			{
				IScreen current = _instance._current;
				if (current != null)
				{
					Type type = current.GetType();
					return type == typeof(T);
				}
			}
			return false;
		}

		public static T Get<T>() where T : class, IScreen
		{
			string message;
			if (_instance == null)
			{
				message = "ScreenManager: there is no instance";
			}
			else
			{
				Dictionary<Type, IScreen> menus = _instance._menus;
				if (menus.ContainsKey(typeof(T)))
				{
					return menus[typeof(T)] as T;
				}
				Type typeFromHandle = typeof(T);
				string text = "ScreenManager: does not contain screen " + typeFromHandle.Name;
				message = text;
			}
			Debug.LogWarning(message);
			goto IL_00b8;
			IL_00b8:
			return null;
		}

		private IEnumerator DoShow(IScreen menu, object data)
		{
			if (menu == null)
			{
				yield break;
			}
			IScreen current = _current;
			if (menu == current)
			{
				yield break;
			}
			_isShowing = true;
			Last = current;
			_current = menu;
			IScreen last = Last;
			if (last != null)
			{
				ScreenManager.m_ScreenHide?.Invoke(last);
				IScreen last2 = Last;
				last2.Hide();
				IScreen last3 = Last;
				float hideTime = last3.HideTime;
				if (0f < hideTime)
				{
					float hideTime2 = Last.HideTime;
					yield return new WaitForSecondsRealtime(hideTime2);
				}
			}
			ScreenManager.m_ScreenShow?.Invoke(Last);
			IScreen current2 = _current;
			current2.Show(data);
			IScreen current3 = _current;
			float showTime = current3.ShowTime;
			if (0f < showTime)
			{
				IScreen current4 = _current;
				float showTime2 = current4.ShowTime;
				yield return new WaitForSecondsRealtime(showTime2);
			}
			_isShowing = false;
		}
	}
}
