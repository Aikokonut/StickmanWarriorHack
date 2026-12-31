using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using UnityEngine.EventSystems;

namespace VG.Utilites
{
	[RequireComponent(typeof(RectTransform))]
	public class SwipeDetector : MonoBehaviour
	{
		[SerializeField]
		private int _minOffset = 100;

		[SerializeField]
		private float _swipeTime = 1f;

		[SerializeField]
		private bool _isBlockedByGUI;

		[CompilerGenerated]
		private Action<SwipeDirection> m_Swiped;

		private Vector3 _firstPosition;

		private Vector3 _lastPosition;

		private SwipeDirection _dirSwipe;

		private RectTransform _rect;

		private Camera _camera;

		private float _time;

		public event Action<SwipeDirection> Swiped
		{
			[CompilerGenerated]
			add
			{
				Action<SwipeDirection> action = this.m_Swiped;
				while (true)
				{
					Delegate obj = Delegate.Combine(action, value);
					Action<SwipeDirection> value2;
					if ((object)obj != null)
					{
						Action<SwipeDirection> action2 = obj as Action<SwipeDirection>;
						value2 = action2;
					}
					else
					{
						value2 = null;
					}
					Action<SwipeDirection> action3 = Interlocked.CompareExchange(ref this.m_Swiped, value2, action);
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
				Action<SwipeDirection> action = this.m_Swiped;
				while (true)
				{
					Delegate obj = Delegate.Remove(action, value);
					Action<SwipeDirection> value2;
					if ((object)obj != null)
					{
						Action<SwipeDirection> action2 = obj as Action<SwipeDirection>;
						value2 = action2;
					}
					else
					{
						value2 = null;
					}
					Action<SwipeDirection> action3 = Interlocked.CompareExchange(ref this.m_Swiped, value2, action);
					if ((object)action3 == action)
					{
						break;
					}
					action = action3;
				}
			}
		}

		private void Start()
		{
			__Rewind.Note("1 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on");
			long bits = 0L;
			GetComponent<RectTransform>();
			_rect = __Rewind.Reference<RectTransform>(bits);
			GetComponentInParent<Canvas>();
			_camera = __Rewind.Opaque<Canvas>("__receiver(local0)").worldCamera;
		}

		private void Update()
		{
			__Rewind.Note("2 part(s) of this method were not recovered: Frame value used as data (%2845 Add); Frame value used as data (%2848 Add)");
			long num = 0L;
			RectTransform rect = _rect;
			Vector3 mousePosition = Input.mousePosition;
			Vector2 screenPoint = new Vector2(mousePosition.x, mousePosition.y);
			bool flag = RectTransformUtility.RectangleContainsScreenPoint(rect, screenPoint, _camera);
			byte b = (((!_isBlockedByGUI) ? flag : (!EventSystem.current.IsPointerOverGameObject() & flag)) ? ((byte)1) : ((byte)0));
			byte b2 = b;
			bool mouseButtonDown = Input.GetMouseButtonDown(0);
			if ((b2 & 1) != 0 && mouseButtonDown)
			{
				Vector3 mousePosition2 = Input.mousePosition;
				_firstPosition = mousePosition2;
				_time = Time.realtimeSinceStartup;
			}
			if (((Input.GetMouseButtonUp(0) ? 1u : 0u) & (uint)b2 & 1) == 0 || _swipeTime < Time.realtimeSinceStartup - _time)
			{
				return;
			}
			Vector3 mousePosition3 = Input.mousePosition;
			float x = _firstPosition.x;
			float y = _firstPosition.y;
			int minOffset = _minOffset;
			float num2 = minOffset;
			_lastPosition = mousePosition3;
			float num3 = Math.Abs(mousePosition3.x - x);
			float num4 = Math.Abs(mousePosition3.y - y);
			if (num3 < num2 && num4 < num2)
			{
				return;
			}
			Action<SwipeDirection> action = this.m_Swiped;
			int num5;
			if (num4 < num3)
			{
				if (!(x < mousePosition3.x))
				{
					if (action != null)
					{
						num &= 0xFFFFFFFFL;
						action((SwipeDirection)__Rewind.Opaque<int>("__frame()"));
					}
					return;
				}
				if (action == null)
				{
					return;
				}
				num5 = 1;
			}
			else if (y < mousePosition3.y)
			{
				if (action == null)
				{
					return;
				}
				num5 = 2;
			}
			else
			{
				if (action == null)
				{
					return;
				}
				num5 = 3;
			}
			num = (num & 0xFFFFFFFFL) | (long)(((ulong)(uint)num5 & 0xFFFFFFFFuL) << 32);
			action((SwipeDirection)__Rewind.Opaque<int>("__frame()"));
		}
	}
}
