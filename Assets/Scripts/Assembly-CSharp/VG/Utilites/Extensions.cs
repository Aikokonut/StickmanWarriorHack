using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.UI;

namespace VG.Utilites
{
	public static class Extensions
	{
		[CompilerGenerated]
		private sealed class DoTween__d__48<T> : IEnumerator<object>, IEnumerator, IDisposable where T : struct
		{
			private int __1__state;

			private object __2__current;

			public Func<T> getter;

			public Action<T> setter;

			public Func<T, T, float, T> lerp;

			public T toValue;

			public float duration;

			private float time__5__2;

			private T fromValue__5__3;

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
			public DoTween__d__48(int __1__state)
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
				if (num != 1)
				{
					if (num != 0)
					{
						return false;
					}
					__1__state = -1;
					time__5__2 = 0f;
					fromValue__5__3 = getter();
				}
				else
				{
					__1__state = -1;
				}
				if (time__5__2 < duration)
				{
					float arg = time__5__2 / duration;
					setter(lerp(fromValue__5__3, toValue, arg));
					time__5__2 += Time.deltaTime;
					__2__current = new WaitForEndOfFrame();
					__1__state = 1;
					return true;
				}
				setter(toValue);
				return false;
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

		public static void SetPosition(this Transform transform, float x, float y, float z)
		{
			transform.position = new Vector3(x, y, z);
		}

		public static void SetPosition(this Transform transform, float x, float y)
		{
			Vector3 position = new Vector3(x, y, transform.position.z);
			transform.position = position;
		}

		public static void SetPositionX(this Transform transform, float x)
		{
			Vector3 position = transform.position;
			Vector3 position2 = transform.position;
			Vector3 position3 = new Vector3(x, position.y, position2.z);
			transform.position = position3;
		}

		public static void SetPositionY(this Transform transform, float y)
		{
			Vector3 position = transform.position;
			Vector3 position2 = transform.position;
			Vector3 position3 = new Vector3(position.x, y, position2.z);
			transform.position = position3;
		}

		public static void SetPositionZ(this Transform transform, float z)
		{
			Vector3 position = transform.position;
			Vector3 position2 = transform.position;
			Vector3 position3 = new Vector3(position.x, position2.y, z);
			transform.position = position3;
		}

		public static void SetLocalPosition(this Transform transform, float x, float y, float z)
		{
			transform.localPosition = new Vector3(x, y, z);
		}

		public static void SetLocalPositionX(this Transform transform, float x)
		{
			Vector3 localPosition = transform.localPosition;
			Vector3 localPosition2 = transform.localPosition;
			Vector3 localPosition3 = new Vector3(x, localPosition.y, localPosition2.z);
			transform.localPosition = localPosition3;
		}

		public static void SetLocalPositionY(this Transform transform, float y)
		{
			Vector3 localPosition = transform.localPosition;
			Vector3 localPosition2 = transform.localPosition;
			Vector3 localPosition3 = new Vector3(localPosition.x, y, localPosition2.z);
			transform.localPosition = localPosition3;
		}

		public static void SetLocalPositionZ(this Transform transform, float z)
		{
			Vector3 localPosition = transform.localPosition;
			Vector3 localPosition2 = transform.localPosition;
			Vector3 localPosition3 = new Vector3(localPosition.x, localPosition2.y, z);
			transform.localPosition = localPosition3;
		}

		public static void SetRotation(this Transform transform, float x, float y, float z)
		{
			transform.eulerAngles = new Vector3(x, y, z);
		}

		public static void SetRotationX(this Transform transform, float x)
		{
			Vector3 eulerAngles = transform.eulerAngles;
			Vector3 eulerAngles2 = transform.eulerAngles;
			Vector3 eulerAngles3 = new Vector3(x, eulerAngles.y, eulerAngles2.z);
			transform.eulerAngles = eulerAngles3;
		}

		public static void SetRotationY(this Transform transform, float y)
		{
			Vector3 eulerAngles = transform.eulerAngles;
			Vector3 eulerAngles2 = transform.eulerAngles;
			Vector3 eulerAngles3 = new Vector3(eulerAngles.x, y, eulerAngles2.z);
			transform.eulerAngles = eulerAngles3;
		}

		public static void SetRotationZ(this Transform transform, float z)
		{
			Vector3 eulerAngles = transform.eulerAngles;
			Vector3 eulerAngles2 = transform.eulerAngles;
			Vector3 eulerAngles3 = new Vector3(eulerAngles.x, eulerAngles2.y, z);
			transform.eulerAngles = eulerAngles3;
		}

		public static void SetLocalRotation(this Transform transform, float x, float y, float z)
		{
			transform.localEulerAngles = new Vector3(x, y, z);
		}

		public static void SetLocalRotationX(this Transform transform, float x)
		{
			Vector3 localEulerAngles = transform.localEulerAngles;
			Vector3 localEulerAngles2 = transform.localEulerAngles;
			Vector3 localEulerAngles3 = new Vector3(x, localEulerAngles.y, localEulerAngles2.z);
			transform.localEulerAngles = localEulerAngles3;
		}

		public static void SetLocalRotationY(this Transform transform, float y)
		{
			Vector3 localEulerAngles = transform.localEulerAngles;
			Vector3 localEulerAngles2 = transform.localEulerAngles;
			Vector3 localEulerAngles3 = new Vector3(localEulerAngles.x, y, localEulerAngles2.z);
			transform.localEulerAngles = localEulerAngles3;
		}

		public static void SetLocalRotationZ(this Transform transform, float z)
		{
			Vector3 localEulerAngles = transform.localEulerAngles;
			Vector3 localEulerAngles2 = transform.localEulerAngles;
			Vector3 localEulerAngles3 = new Vector3(localEulerAngles.x, localEulerAngles2.y, z);
			transform.localEulerAngles = localEulerAngles3;
		}

		public static void SetScale(this Transform transform, float x, float y, float z)
		{
			Transform parent = transform.parent;
			transform.SetParent(null, worldPositionStays: false);
			transform.localScale = new Vector3(x, y, z);
			transform.SetParent(parent, worldPositionStays: false);
		}

		public static void SetScale(this Transform transform, float scale)
		{
			Transform parent = transform.parent;
			transform.SetParent(null, worldPositionStays: false);
			transform.localScale = new Vector3(scale, scale, scale);
			transform.SetParent(parent, worldPositionStays: false);
		}

		public static void SetScaleX(this Transform transform, float x)
		{
			Transform parent = transform.parent;
			transform.SetParent(null, worldPositionStays: false);
			Vector3 localScale = transform.localScale;
			Vector3 localScale2 = transform.localScale;
			Vector3 localScale3 = new Vector3(x, localScale.y, localScale2.z);
			transform.localScale = localScale3;
			transform.SetParent(parent, worldPositionStays: false);
		}

		public static void SetScaleY(this Transform transform, float y)
		{
			Transform parent = transform.parent;
			transform.SetParent(null, worldPositionStays: false);
			Vector3 localScale = transform.localScale;
			Vector3 localScale2 = transform.localScale;
			Vector3 localScale3 = new Vector3(localScale.x, y, localScale2.z);
			transform.localScale = localScale3;
			transform.SetParent(parent, worldPositionStays: false);
		}

		public static void SetScaleZ(this Transform transform, float z)
		{
			Transform parent = transform.parent;
			transform.SetParent(null, worldPositionStays: false);
			Vector3 localScale = transform.localScale;
			Vector3 localScale2 = transform.localScale;
			Vector3 localScale3 = new Vector3(localScale.x, localScale2.y, z);
			transform.localScale = localScale3;
			transform.SetParent(parent, worldPositionStays: false);
		}

		public static void SetLocalScale(this Transform transform, float x, float y, float z)
		{
			transform.localScale = new Vector3(x, y, z);
		}

		public static void SetLocalScale(this Transform transform, float scale)
		{
			transform.localScale = new Vector3(scale, scale, scale);
		}

		public static void SetLocalScaleX(this Transform transform, float x)
		{
			Vector3 localScale = transform.localScale;
			Vector3 localScale2 = transform.localScale;
			Vector3 localScale3 = new Vector3(x, localScale.y, localScale2.z);
			transform.localScale = localScale3;
		}

		public static void SetLocalScaleY(this Transform transform, float y)
		{
			Vector3 localScale = transform.localScale;
			Vector3 localScale2 = transform.localScale;
			Vector3 localScale3 = new Vector3(localScale.x, y, localScale2.z);
			transform.localScale = localScale3;
		}

		public static void SetLocalScaleZ(this Transform transform, float z)
		{
			Vector3 localScale = transform.localScale;
			Vector3 localScale2 = transform.localScale;
			Vector3 localScale3 = new Vector3(localScale.x, localScale2.y, z);
			transform.localScale = localScale3;
		}

		public static void SetColor(this Graphic graphic, float r, float g, float b, float a)
		{
			graphic.color = new Color(r, g, b, a);
		}

		public static void SetColorR(this Graphic graphic, float r)
		{
			Color color = graphic.color;
			Color color2 = graphic.color;
			Color color3 = graphic.color;
			Color color4 = new Color(r, color.g, color2.b, color3.a);
			graphic.color = color4;
		}

		public static void SetColorG(this Graphic graphic, float g)
		{
			Color color = graphic.color;
			Color color2 = graphic.color;
			Color color3 = graphic.color;
			Color color4 = new Color(color.r, g, color2.b, color3.a);
			graphic.color = color4;
		}

		public static void SetColorB(this Graphic graphic, float b)
		{
			Color color = graphic.color;
			Color color2 = graphic.color;
			Color color3 = graphic.color;
			Color color4 = new Color(color.r, color2.g, b, color3.a);
			graphic.color = color4;
		}

		public static void SetColorA(this Graphic graphic, float a)
		{
			Color color = graphic.color;
			Color color2 = graphic.color;
			Color color3 = graphic.color;
			Color color4 = new Color(color.r, color2.g, color3.b, a);
			graphic.color = color4;
		}

		public static void SetColor(this SpriteRenderer sprite, float r, float g, float b, float a)
		{
			sprite.color = new Color(r, g, b, a);
		}

		public static void SetColorR(this SpriteRenderer sprite, float r)
		{
			Color color = sprite.color;
			Color color2 = sprite.color;
			Color color3 = sprite.color;
			Color color4 = new Color(r, color.g, color2.b, color3.a);
			sprite.color = color4;
		}

		public static void SetColorG(this SpriteRenderer sprite, float g)
		{
			Color color = sprite.color;
			Color color2 = sprite.color;
			Color color3 = sprite.color;
			Color color4 = new Color(color.r, g, color2.b, color3.a);
			sprite.color = color4;
		}

		public static void SetColorB(this SpriteRenderer sprite, float b)
		{
			Color color = sprite.color;
			Color color2 = sprite.color;
			Color color3 = sprite.color;
			Color color4 = new Color(color.r, color2.g, b, color3.a);
			sprite.color = color4;
		}

		public static void SetColorA(this SpriteRenderer sprite, float a)
		{
			Color color = sprite.color;
			Color color2 = sprite.color;
			Color color3 = sprite.color;
			Color color4 = new Color(color.r, color2.g, color3.b, a);
			sprite.color = color4;
		}

		public static List<Transform> GetChildren(this Transform transform, bool recursive = false)
		{
			List<Transform> list = new List<Transform>();
			if (transform.childCount >= 1)
			{
				int num = 0;
				while (true)
				{
					Transform child = transform.GetChild(num);
					list.Add(child);
					if (recursive)
					{
						list.AddRange(child.GetChildren(recursive: true));
					}
					int num2 = num + 1;
					if (num2 >= transform.childCount)
					{
						break;
					}
					num = num2;
				}
			}
			return list;
		}

		public static List<T> GetChildren<T>(this Transform transform, bool recursive = false) where T : UnityEngine.Component
		{
			List<T> list = new List<T>();
			if (transform.childCount >= 1)
			{
				int num = 0;
				while (true)
				{
					Transform child = transform.GetChild(num);
					T component = child.GetComponent<T>();
					if (component != null)
					{
						list.Add(component);
					}
					if (recursive)
					{
						list.AddRange(child.GetChildren<T>(recursive: true));
					}
					int num2 = num + 1;
					if (num2 >= transform.childCount)
					{
						break;
					}
					num = num2;
				}
			}
			return list;
		}

		public static string ToColor(this string text, Color color)
		{
			return "<color=#" + ColorUtility.ToHtmlStringRGBA(color) + ">" + text + "</color>";
		}

		public static void Delay(this MonoBehaviour mb, float delay, Action action)
		{
			if (action != null)
			{
				mb.StartCoroutine(DoDelay(action, delay, isRealtime: false));
			}
		}

		public static void DelayRealtime(this MonoBehaviour mb, float delay, Action action)
		{
			if (action != null)
			{
				mb.StartCoroutine(DoDelay(action, delay, isRealtime: true));
			}
		}

		private static IEnumerator DoDelay(Action action, float delay, bool isRealtime)
		{
			if (isRealtime)
			{
				yield return new WaitForSecondsRealtime(delay);
			}
			else
			{
				yield return new WaitForSeconds(delay);
			}
			action();
		}

		public static void Tween(this MonoBehaviour mb, Func<float> getter, Action<float> setter, float toValue, float duration)
		{
			mb.StartCoroutine(DoTween(getter, setter, toValue, duration, Mathf.Lerp));
		}

		public static void Tween(this MonoBehaviour mb, Func<Color> getter, Action<Color> setter, Color toValue, float duration)
		{
			mb.StartCoroutine(DoTween(getter, setter, toValue, duration, Color.Lerp));
		}

		public static void Tween(this MonoBehaviour mb, Func<Vector2> getter, Action<Vector2> setter, Vector2 toValue, float duration)
		{
			mb.StartCoroutine(DoTween(getter, setter, toValue, duration, Vector2.Lerp));
		}

		public static void Tween(this MonoBehaviour mb, Func<Vector3> getter, Action<Vector3> setter, Vector3 toValue, float duration)
		{
			mb.StartCoroutine(DoTween(getter, setter, toValue, duration, Vector3.Lerp));
		}

		public static void Tween(this MonoBehaviour mb, Func<Vector4> getter, Action<Vector4> setter, Vector4 toValue, float duration)
		{
			mb.StartCoroutine(DoTween(getter, setter, toValue, duration, Vector4.Lerp));
		}

		[IteratorStateMachine(typeof(DoTween__d__48<>))]
		private static IEnumerator DoTween<T>(Func<T> getter, Action<T> setter, T toValue, float duration, Func<T, T, float, T> lerp) where T : struct
		{
			DoTween__d__48<T> obj = new DoTween__d__48<T>(0);
			obj.getter = getter;
			obj.setter = setter;
			obj.toValue = toValue;
			obj.duration = duration;
			obj.lerp = lerp;
			return obj;
		}

		public static void SetActive(this UnityEngine.Component component, bool isActive)
		{
			component.gameObject.SetActive(isActive);
		}

		public static bool IsActive(this UnityEngine.Component component, bool inHierarchy = false)
		{
			if (inHierarchy)
			{
				return component.gameObject.activeInHierarchy;
			}
			return component.gameObject.activeSelf;
		}

		public static int RoundToInt(this float value, MidpointRounding mode = MidpointRounding.AwayFromZero)
		{
			double value2 = value;
			double num = Math.Round(value2, 0, mode);
			return (int)num;
		}

		public static int RoundTo(this int value, int round)
		{
			return value / round * round;
		}

		public static int RoundTo(this float value, int round)
		{
			return (int)value / round * round;
		}

		public static string ToFormat(this string str, params object[] args)
		{
			return string.Format(str, args);
		}

		public static string JoinToString(this IEnumerable collection, string separator)
		{
			if (collection != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (object item in collection)
				{
					stringBuilder.Append(item);
					stringBuilder.Append(separator);
				}
				if (stringBuilder.Length >= 1)
				{
					int length = stringBuilder.Length;
					int length2 = separator.Length;
					stringBuilder.Remove(length - length2, length2);
				}
				return stringBuilder.ToString();
			}
			return string.Empty;
		}

		public static string JoinToString<T, TResult>(this IEnumerable<T> collection, Func<T, TResult> selector, string separator)
		{
			if (collection != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (T item in collection)
				{
					stringBuilder.Append(selector(item));
					stringBuilder.Append(separator);
				}
				if (stringBuilder.Length >= 1)
				{
					int length = stringBuilder.Length;
					int length2 = separator.Length;
					stringBuilder.Remove(length - length2, length2);
				}
				return stringBuilder.ToString();
			}
			return string.Empty;
		}

		public static void ForEach<T>(this IEnumerable<T> collection, Action<T> action)
		{
			if (action == null)
			{
				return;
			}
			foreach (T item in collection)
			{
				action(item);
			}
		}

		public static void ForEach<T>(this IEnumerable<T> collection, Action<int, T> action)
		{
			if (action == null)
			{
				return;
			}
			int num = 0;
			foreach (T item in collection)
			{
				action(num, item);
				num++;
			}
		}

		public static string GetDescription<T>(this T enumValue) where T : Enum
		{
			Type type = enumValue.GetType();
			DescriptionAttribute customAttribute = type.GetField(enumValue.ToString()).GetCustomAttribute<DescriptionAttribute>();
			if (customAttribute != null)
			{
				return customAttribute.Description;
			}
			return enumValue.ToString();
		}

		public static Sprite ToSprite(this Texture2D texture)
		{
			int width = texture.width;
			int height = texture.height;
			Vector2 one = Vector2.one;
			Rect rect = new Rect(0f, 0f, width, height);
			Vector2 pivot = new Vector2(one.x * 0.5f, one.y * 0.5f);
			return Sprite.Create(texture, rect, pivot);
		}

		public static string GetSystemInfo()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Build Version: " + Application.version);
			stringBuilder.AppendLine(string.Empty);
			string[] array = new string[5] { "System Memory: ", null, null, null, null };
			long totalAllocatedMemoryLong = Profiler.GetTotalAllocatedMemoryLong();
			array[1] = (((totalAllocatedMemoryLong >= 0L) ? totalAllocatedMemoryLong : (totalAllocatedMemoryLong + 1048575L)) >> 20).ToString();
			array[2] = "/";
			array[3] = SystemInfo.systemMemorySize.ToString();
			array[4] = " Mb";
			stringBuilder.AppendLine(string.Concat(array));
			stringBuilder.AppendLine(string.Empty);
			stringBuilder.AppendLine("CPU: " + SystemInfo.processorType);
			stringBuilder.AppendLine("CPU Cores x Frequency: " + SystemInfo.processorCount + " x " + (float)SystemInfo.processorFrequency / 1000f + " GHz");
			stringBuilder.AppendLine(string.Empty);
			string text = Screen.width.ToString();
			stringBuilder.AppendLine("Resolution: " + text + "x" + Screen.height);
			stringBuilder.AppendLine("Video: " + SystemInfo.graphicsDeviceName);
			stringBuilder.AppendLine("Video Memory: " + SystemInfo.graphicsMemorySize + " Mb");
			stringBuilder.AppendLine("Shader Model: " + SystemInfo.graphicsShaderLevel.ToString().Insert(1, "."));
			stringBuilder.AppendLine("Graphics MultiThreaded: " + ((!SystemInfo.graphicsMultiThreaded) ? "No" : "Yes"));
			return stringBuilder.ToString();
		}

		public static T Log<T>(this T message, string text = null, UnityEngine.Object context = null)
		{
			string text3 = message != null ? message.ToString() : null;
			UnityEngine.Debug.Log(text + text3, context);
			return message;
		}

		public static T LogWarning<T>(this T message, string text = null, UnityEngine.Object context = null)
		{
			string text3 = message != null ? message.ToString() : null;
			UnityEngine.Debug.LogWarning(text + text3, context);
			return message;
		}

		public static T LogAssertion<T>(this T message, string text = null, UnityEngine.Object context = null)
		{
			return message;
		}

		public static T LogError<T>(this T message, string text = null, UnityEngine.Object context = null)
		{
			string text3 = message != null ? message.ToString() : null;
			UnityEngine.Debug.LogError(text + text3, context);
			return message;
		}

		public static T LogException<T>(this T exception, UnityEngine.Object context = null) where T : Exception
		{
			UnityEngine.Debug.LogException(exception, context);
			return exception;
		}
	}
}
