using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

namespace VG.Utilites
{
	[RequireComponent(typeof(Camera))]
	public class CameraScrollAndZoom : MonoBehaviour
	{
		public enum CameraZoomType
		{
			Orthographic,
			PositionZ,
			FieldOfView
		}

		[SerializeField]
		private LayerMask _ignoreMask;

		[SerializeField]
		private float _scrollZ;

		[SerializeField]
		private float _scrollThreshold = 10f;

		[SerializeField]
		private Rect _scrollArea = new Rect(-50f, -50f, 100f, 100f);

		[SerializeField]
		private bool _ignoreCameraEdges;

		[SerializeField]
		private bool _inertia;

		[SerializeField]
		private float _inertiaRate = 1f;

		[SerializeField]
		private CameraZoomType _zoomType;

		[SerializeField]
		private bool _isZoomToCursor = true;

		[SerializeField]
		private bool _isZoomByMouseWheel = true;

		[SerializeField]
		private KeyCode _zoomInKey;

		[SerializeField]
		private KeyCode _zoomOutKey;

		[SerializeField]
		private float _minZoom = 1f;

		[SerializeField]
		private float _maxZoom = 100f;

		[SerializeField]
		private float _mouseWheelZoomSpeed = 1f;

		[SerializeField]
		private float _keysZoomSpeed = 10f;

		[SerializeField]
		private bool _isKeysZoomStepped;

		[SerializeField]
		private float _touchesZoomSpeed = 1f;

		[SerializeField]
		private bool _isLinearZoomSpeed = true;

		[SerializeField]
		private float _zoomSmoothTime = 0.1f;

		private Camera _camera;

		private int _touches;

		private Vector2 _cursorPosition;

		private Vector2 _lastCursorPosition;

		private Vector2 _startCursorPosition2D;

		private bool _breakThreshold;

		private Vector2 _cursorPosition2D;

		private Vector2 _lastCursorPosition2D;

		private float _lastPinch;

		private bool _isMoving;

		private bool _isScrollStart;

		private Vector2 _scrollShift;

		private float _zoomVel;

		private float _targetZoom;

		private bool _isZoomEnd = true;

		private bool _isStartInZone = true;

		private Coroutine _inertiaScrollCoroutine;

		public Camera Camera
		{
			get
			{
				long bits = 0L;
				if (_camera == null)
				{
					GetComponent<Camera>();
					_camera = __Rewind.Reference<Camera>(bits);
					return __Rewind.Reference<Camera>(bits);
				}
				return _camera;
			}
		}

		public float ScrollZ
		{
			get
			{
				return _scrollZ;
			}
			set
			{
				_scrollZ = value;
			}
		}

		public float ScrollThreshold
		{
			get
			{
				return _scrollThreshold;
			}
			set
			{
				_scrollThreshold = value;
			}
		}

		public Rect ScrollArea
		{
			get
			{
				return _scrollArea;
			}
			set
			{
				_scrollArea = value;
			}
		}

		public bool IgnoreCameraEdges
		{
			get
			{
				return _ignoreCameraEdges;
			}
			set
			{
				_ignoreCameraEdges = value;
			}
		}

		public bool Inertia
		{
			get
			{
				return _inertia;
			}
			set
			{
				_inertia = value;
			}
		}

		public float InertiaRate
		{
			get
			{
				return _inertiaRate;
			}
			set
			{
				_inertiaRate = value;
			}
		}

		public CameraZoomType ZoomType
		{
			get
			{
				return _zoomType;
			}
			set
			{
				_zoomType = value;
			}
		}

		public bool IsZoomToCursor
		{
			get
			{
				return _isZoomToCursor;
			}
			set
			{
				_isZoomToCursor = value;
			}
		}

		public bool IsZoomByMouseWheel
		{
			get
			{
				return _isZoomByMouseWheel;
			}
			set
			{
				_isZoomByMouseWheel = value;
			}
		}

		public KeyCode ZoomInKey
		{
			get
			{
				return _zoomInKey;
			}
			set
			{
				_zoomInKey = value;
			}
		}

		public KeyCode ZoomOutKey
		{
			get
			{
				return _zoomOutKey;
			}
			set
			{
				_zoomOutKey = value;
			}
		}

		public float MinZoom
		{
			get
			{
				return _minZoom;
			}
			set
			{
				_minZoom = value;
			}
		}

		public float MaxZoom
		{
			get
			{
				return _maxZoom;
			}
			set
			{
				_maxZoom = value;
			}
		}

		public float MouseWheelZoomSpeed
		{
			get
			{
				return _mouseWheelZoomSpeed;
			}
			set
			{
				_mouseWheelZoomSpeed = value;
			}
		}

		public float KeysZoomSpeed
		{
			get
			{
				return _keysZoomSpeed;
			}
			set
			{
				_keysZoomSpeed = value;
			}
		}

		public float TouchesZoomSpeed
		{
			get
			{
				return _touchesZoomSpeed;
			}
			set
			{
				_touchesZoomSpeed = value;
			}
		}

		public bool IsLinearZoomSpeed
		{
			get
			{
				return _isLinearZoomSpeed;
			}
			set
			{
				_isLinearZoomSpeed = value;
			}
		}

		public float ZoomSmoothTime
		{
			get
			{
				return _zoomSmoothTime;
			}
			set
			{
				_zoomSmoothTime = value;
			}
		}

		public bool IsPointerIgnored { get; private set; }

		private void Awake()
		{
			_targetZoom = GetZoom();
		}

		private void Update()
		{
			if (_isMoving && Input.GetMouseButtonUp(0))
			{
				_inertiaScrollCoroutine = StartCoroutine(InertiaScroll());
			}
			_isMoving = false;
			_isScrollStart = false;
			Rect pixelRect = Camera.pixelRect;
			Vector3 mousePosition = Input.mousePosition;
			byte b = ((!(pixelRect.x <= mousePosition.x) || !(mousePosition.x < pixelRect.x + pixelRect.width) || !(pixelRect.y <= mousePosition.y) || !(mousePosition.y < pixelRect.y + pixelRect.height) || Raycast()) ? ((byte)1) : ((byte)0));
			float targetZoom = _targetZoom;
			IsPointerIgnored = (byte)(b & 1) != 0;
			if (Math.Abs(_maxZoom - _minZoom) * 0.001f < Math.Abs(targetZoom - GetZoom()))
			{
				float zoom = GetZoom();
				float targetZoom2 = _targetZoom;
				float zoomSmoothTime = _zoomSmoothTime;
				SetZoom(Mathf.SmoothDamp(zoom, targetZoom2, ref _zoomVel, zoomSmoothTime, 1f / 0f, Time.deltaTime));
				bool isZoomToCursor = _isZoomToCursor;
				_isZoomEnd = false;
				if (isZoomToCursor)
				{
					_isMoving = true;
				}
			}
			else if (!_isZoomEnd)
			{
				SetZoom(_targetZoom);
				_isZoomEnd = true;
			}
			if (_isZoomByMouseWheel && !IsPointerIgnored)
			{
				float amount;
				if (0f < Input.mouseScrollDelta.y)
				{
					amount = 0f - _mouseWheelZoomSpeed;
				}
				else
				{
					if (!(Input.mouseScrollDelta.y < 0f))
					{
						goto IL_01f0;
					}
					amount = _mouseWheelZoomSpeed;
				}
				Zoom(amount);
			}
			goto IL_01f0;
			IL_0282:
			float amount2;
			Zoom(amount2);
			goto IL_028a;
			IL_0555:
			if (_isScrollStart || !_isZoomEnd)
			{
				_isStartInZone = !IsPointerIgnored;
			}
			if (_isMoving && _isStartInZone)
			{
				Vector2 lastCursorPosition = _lastCursorPosition;
				Vector2 cursorPosition = _cursorPosition;
				Vector2 scrollShift = new Vector2(lastCursorPosition.x - cursorPosition.x, lastCursorPosition.y - cursorPosition.y);
				_scrollShift = scrollShift;
				UpdatePosition();
				Vector2 cursorPosition2 = _cursorPosition;
				Vector2 scrollShift2 = _scrollShift;
				Vector2 cursorPosition3 = new Vector2(cursorPosition2.x + scrollShift2.x, cursorPosition2.y + scrollShift2.y);
				_cursorPosition = cursorPosition3;
			}
			Vector2 cursorPosition4 = _cursorPosition;
			_lastCursorPosition2D = _cursorPosition2D;
			_lastCursorPosition = cursorPosition4;
			return;
			IL_01f0:
			if (_isKeysZoomStepped)
			{
				if (Input.GetKeyDown(_zoomInKey))
				{
					Zoom(0f - _keysZoomSpeed);
				}
				if (Input.GetKeyDown(_zoomOutKey))
				{
					amount2 = _keysZoomSpeed;
					goto IL_0282;
				}
			}
			else
			{
				if (Input.GetKey(_zoomInKey))
				{
					float keysZoomSpeed = _keysZoomSpeed;
					Zoom(0f - keysZoomSpeed * Time.deltaTime);
				}
				if (Input.GetKey(_zoomOutKey))
				{
					float keysZoomSpeed2 = _keysZoomSpeed;
					amount2 = keysZoomSpeed2 * Time.deltaTime;
					goto IL_0282;
				}
			}
			goto IL_028a;
			IL_028a:
			Vector3 mousePosition2 = Input.mousePosition;
			_cursorPosition2D = new Vector2(mousePosition2.x, mousePosition2.y);
			Camera camera = Camera;
			float x = _cursorPosition2D.x;
			float y = _cursorPosition2D.y;
			float scrollZ = _scrollZ;
			Vector3 position = new Vector3(x, y, scrollZ - transform.position.z);
			Vector3 vector = camera.ScreenToWorldPoint(position);
			int touches = _touches;
			_cursorPosition = new Vector2(vector.x, vector.y);
			if (touches != Input.touchCount)
			{
				Vector2 cursorPosition5 = _cursorPosition;
				_lastCursorPosition2D = _cursorPosition2D;
				_lastCursorPosition = cursorPosition5;
				_touches = Input.touchCount;
				if (Input.touchCount >= 2)
				{
					Touch touch = Input.GetTouch(0);
					Touch touch2 = touch;
					Vector2 position2 = touch2.position;
					Touch touch3 = Input.GetTouch(1);
					touch2 = touch3;
					Vector2 position3 = touch2.position;
					float num = position2.y - position3.y;
					float num2 = position2.x - position3.x;
					_lastPinch = (float)Math.Sqrt(num2 * num2 + num * num);
				}
			}
			if (Input.touchCount >= 2 && !IsPointerIgnored)
			{
				Touch touch = Input.GetTouch(0);
				Touch touch2 = touch;
				Vector2 position4 = touch2.position;
				Touch touch3 = Input.GetTouch(1);
				touch2 = touch3;
				Vector2 position5 = touch2.position;
				float num3 = position4.y - position5.y;
				float num4 = position4.x - position5.x;
				float lastPinch = _lastPinch;
				float touchesZoomSpeed = _touchesZoomSpeed;
				float num5 = (float)Math.Sqrt(num4 * num4 + num3 * num3);
				Zoom((lastPinch - num5) * touchesZoomSpeed * 20f / (float)Screen.height);
				_lastPinch = num5;
			}
			if (Input.GetMouseButtonDown(0))
			{
				Vector2 cursorPosition2D = _cursorPosition2D;
				Coroutine inertiaScrollCoroutine = _inertiaScrollCoroutine;
				_isScrollStart = true;
				Vector2 cursorPosition6 = _cursorPosition;
				_breakThreshold = false;
				_startCursorPosition2D = cursorPosition2D;
				_lastCursorPosition2D = cursorPosition2D;
				_lastCursorPosition = cursorPosition6;
				if (inertiaScrollCoroutine != null)
				{
					StopCoroutine(inertiaScrollCoroutine);
				}
			}
			if (Input.GetMouseButton(0) || Input.touchCount >= 1)
			{
				if (!_breakThreshold)
				{
					Vector2 startCursorPosition2D = _startCursorPosition2D;
					Vector2 cursorPosition2D2 = _cursorPosition2D;
					float num6 = startCursorPosition2D.x - cursorPosition2D2.x;
					float num7 = startCursorPosition2D.y - cursorPosition2D2.y;
					if (!(_scrollThreshold < (float)Math.Sqrt(num6 * num6 + num7 * num7)))
					{
						goto IL_0555;
					}
				}
				_breakThreshold = true;
				_isMoving = true;
			}
			else if (_isMoving)
			{
				Vector2 lastCursorPosition2 = _lastCursorPosition;
				Camera camera2 = Camera;
				float x2 = _lastCursorPosition2D.x;
				float y2 = _lastCursorPosition2D.y;
				float scrollZ2 = _scrollZ;
				Vector3 position6 = new Vector3(x2, y2, scrollZ2 - transform.position.z);
				Vector3 vector2 = camera2.ScreenToWorldPoint(position6);
				Vector2 cursorPosition7 = _cursorPosition;
				Vector2 lastCursorPosition3 = new Vector2(lastCursorPosition2.x - (vector2.x - cursorPosition7.x), lastCursorPosition2.y - (vector2.y - cursorPosition7.y));
				_lastCursorPosition = lastCursorPosition3;
			}
			goto IL_0555;
		}

		private void OnDrawGizmos()
		{
			Gizmos.color = new Color(1f, 235f / 255f, 4f / 255f);
			float width = _scrollArea.width;
			float height = _scrollArea.height;
			float x = _scrollArea.x;
			float y = _scrollArea.y;
			Gizmos.DrawWireCube(new Vector3(x + width * 0.5f, y + height * 0.5f), new Vector3(width, height));
		}

		public void Zoom(float amount)
		{
			Coroutine inertiaScrollCoroutine = _inertiaScrollCoroutine;
			if (inertiaScrollCoroutine != null)
			{
				StopCoroutine(inertiaScrollCoroutine);
			}
			float minZoom = _minZoom;
			float maxZoom = _maxZoom;
			float targetZoom = _targetZoom;
			float num4;
			if (!_isLinearZoomSpeed)
			{
				float num3;
				if (minZoom != maxZoom)
				{
					float num = (targetZoom + amount - minZoom) / (maxZoom - minZoom);
					float num2 = ((!(1f < num)) ? num : 1f);
					num3 = ((!(num < 0f)) ? (num2 + num2 + 1f) : 1f);
				}
				else
				{
					num3 = 1f;
				}
				num4 = num3 * amount;
			}
			else
			{
				num4 = amount;
			}
			float num5 = targetZoom + num4;
			ref float targetZoom2 = ref _targetZoom;
			float num6;
			if (num5 < minZoom)
			{
				num6 = minZoom;
			}
			else
			{
				num6 = ((!(maxZoom < num5)) ? num5 : maxZoom);
			}
			targetZoom2 = num6;
		}

		private unsafe void UpdatePosition()
		{
			Vector3 position = default;
			Vector3 position2 = transform.position;
			Vector2 scrollShift = _scrollShift;
			float x = scrollShift.x;
			float y = scrollShift.y;
			float num;
			float num2;
			if (_ignoreCameraEdges)
			{
				Vector2 zero = Vector2.zero;
				num = zero.x;
				num2 = zero.y;
			}
			else
			{
				Camera camera = Camera;
				float scrollZ = _scrollZ;
				Vector3 position3 = new Vector3(0f, 0f, scrollZ - transform.position.z);
				Vector3 vector = camera.ScreenToWorldPoint(position3);
				Vector3 position4 = transform.position;
				Vector3 position5 = transform.position;
				num = position4.x - vector.x;
				num2 = position5.y - vector.y;
			}
			float x2 = _scrollArea.x;
			float y2 = _scrollArea.y;
			float width = _scrollArea.width;
			float height = _scrollArea.height;
			float num3 = num + x2;
			float num4 = num2 + y2;
			float num5 = x2 + width - num;
			float num6 = y2 + height - num2;
			float num7 = position2.x + x;
			float num8 = position2.y + y;
			int num9 = ((num5 < num7) ? (-1) : 0);
			int num10 = ((num7 < num3) ? (-1) : 0);
			int num11 = (BitConverter.SingleToInt32Bits(num5) & num9) | (BitConverter.SingleToInt32Bits(num7) & ~num9);
			int num12 = (num11 & ~num10) | (BitConverter.SingleToInt32Bits(num3) & num10);
			position.x = *(float*)(&num12);
			int num13 = (int)(((((uint)num11 | ((ulong)(uint)(((((uint)BitConverter.SingleToInt32Bits(num5) | ((ulong)(uint)BitConverter.SingleToInt32Bits(num6) << 32)) & ((uint)num9 | ((ulong)(uint)((num6 < num8) ? (-1) : 0) << 32))) | (((uint)BitConverter.SingleToInt32Bits(num7) | ((ulong)(uint)BitConverter.SingleToInt32Bits(num8) << 32)) & ~((uint)num9 | ((ulong)(uint)((num6 < num8) ? (-1) : 0) << 32)))) >> 32) << 32)) & ~((uint)num10 | ((ulong)(uint)((num8 < num4) ? (-1) : 0) << 32))) | (((uint)BitConverter.SingleToInt32Bits(num3) | ((ulong)(uint)BitConverter.SingleToInt32Bits(num4) << 32)) & ((uint)num10 | ((ulong)(uint)((num8 < num4) ? (-1) : 0) << 32)))) >> 32);
			position.y = *(float*)(&num13);
			position.z = position2.z + 0f;
			transform.position = position;
		}

		private float GetZoom()
		{
			return _zoomType switch
			{
				CameraZoomType.Orthographic => Camera.orthographicSize, 
				CameraZoomType.PositionZ => Camera.transform.position.z, 
				CameraZoomType.FieldOfView => Camera.fieldOfView, 
				_ => 0f, 
			};
		}

		private void SetZoom(float zoom)
		{
			switch (_zoomType)
			{
			case CameraZoomType.Orthographic:
				Camera.orthographicSize = zoom;
				break;
			case CameraZoomType.PositionZ:
			{
				Transform transform = this.transform;
				Vector3 position = this.transform.position;
				Vector3 position2 = this.transform.position;
				Vector3 position3 = new Vector3(position.x, position2.y, zoom);
				transform.position = position3;
				break;
			}
			case CameraZoomType.FieldOfView:
				Camera.fieldOfView = zoom;
				break;
			}
		}

		private IEnumerator InertiaScroll()
		{
			if (!_inertia)
			{
				yield break;
			}
			while (true)
			{
				Vector2 scrollShift = _scrollShift;
				float x = scrollShift.x;
				float y = scrollShift.y;
				if (0.001f < x * x + y * y)
				{
					float inertiaRate = _inertiaRate;
					float deltaTime = Time.deltaTime;
					Vector2 scrollShift2 = new Vector2(x - x * inertiaRate * deltaTime, y - y * inertiaRate * deltaTime);
					_scrollShift = scrollShift2;
					UpdatePosition();
					yield return new WaitForEndOfFrame();
					continue;
				}
				break;
			}
		}

		private bool Raycast()
		{
			float x = _cursorPosition.x;
			float y = _cursorPosition.y;
			Vector3 position = transform.position;
			float x2 = Vector3.forward.x;
			float y2 = Vector3.forward.y;
			float z = Vector3.forward.z;
			float farClipPlane = Camera.farClipPlane;
			Vector3 origin = new Vector3(x, y, position.z);
			Vector3 direction = new Vector3(x2, y2, z);
			if (Physics.Raycast(origin, direction, farClipPlane, _ignoreMask))
			{
				return true;
			}
			List<RaycastResult> list = new List<RaycastResult>();
			EventSystem current = EventSystem.current;
			EventSystem current2 = EventSystem.current;
			PointerEventData pointerEventData = new PointerEventData(current2);
			pointerEventData.pointerId = -1;
			Vector3 mousePosition = Input.mousePosition;
			pointerEventData.position = new Vector2(mousePosition.x, mousePosition.y);
			current.RaycastAll(pointerEventData, list);
			Func<RaycastResult, bool> predicate = (RaycastResult r) =>
			{
				int layer = r.gameObject.layer;
				return (byte)((byte)((uint)(int)_ignoreMask >> layer) & 1) != 0;
			};
			return list.Any(predicate);
		}
	}
}
