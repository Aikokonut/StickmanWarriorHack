using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

[AddComponentMenu("")]
[ExecuteInEditMode]
public class vJoystick : MonoBehaviour
{
	[SerializeField]
	private Sprite _baseSpritePrefab;

	[SerializeField]
	private Sprite _thumbSpritePrefab;

	[SerializeField]
	private Camera _camera;

	[SerializeField]
	private float _size = 1f;

	[SerializeField]
	private bool _isStatic = true;

	[SerializeField]
	private Rect _touchArea;

	[SerializeField]
	private float _thumbRadius = 1f;

	[SerializeField]
	private bool _hideBase;

	[SerializeField]
	private float _thumbScaleOnTouch = 1.25f;

	[SerializeField]
	private float _deadZone = 0.1f;

	private SpriteRenderer _baseSprite;

	private SpriteRenderer _thumbSprite;

	private bool _isHold;

	private Vector3 _thumbOriginScale;

	private int _fingerId;

	[CompilerGenerated]
	private Action m_OnTouchBegin;

	[CompilerGenerated]
	private Action m_OnTouchEnd;

	public Sprite ThumbSprite
	{
		get
		{
			return _thumbSpritePrefab;
		}
		set
		{
			long bits = 0L;
			if (_thumbSprite != null)
			{
				bool isPlaying = Application.isPlaying;
				SpriteRenderer thumbSprite = _thumbSprite;
				if (isPlaying)
				{
					UnityEngine.Object.Destroy(thumbSprite.gameObject);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(thumbSprite.gameObject);
				}
			}
			GameObject gameObject = new GameObject("thumb", typeof(SpriteRenderer));
			_thumbSprite = gameObject.GetComponent<SpriteRenderer>();
			_thumbSprite.sprite = value;
			Transform transform = _thumbSprite.transform;
			transform.parent = this.transform;
			Transform transform2 = _thumbSprite.transform;
			transform2.localPosition = Vector3.zero;
			GameObject gameObject2 = _thumbSprite.gameObject;
			gameObject2.layer = this.gameObject.layer;
			_thumbSpritePrefab = value;
		}
	}

	public Sprite BaseSprite
	{
		get
		{
			return _baseSpritePrefab;
		}
		set
		{
			long bits = 0L;
			if (_baseSprite != null)
			{
				bool isPlaying = Application.isPlaying;
				SpriteRenderer baseSprite = _baseSprite;
				if (isPlaying)
				{
					UnityEngine.Object.Destroy(baseSprite.gameObject);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(baseSprite.gameObject);
				}
			}
			GameObject gameObject = new GameObject("base", typeof(SpriteRenderer));
			_baseSprite = gameObject.GetComponent<SpriteRenderer>();
			_baseSprite.sprite = value;
			Transform transform = _baseSprite.transform;
			transform.parent = this.transform;
			_baseSprite.transform.localPosition = new Vector3(0f, 0f, 0.1f);
			GameObject gameObject2 = _baseSprite.gameObject;
			gameObject2.layer = this.gameObject.layer;
			_baseSpritePrefab = value;
		}
	}

	public Camera Camera
	{
		get
		{
			return _camera;
		}
		set
		{
			if (value.orthographic)
			{
				_camera = value;
			}
		}
	}

	public Rect TouchArea
	{
		get
		{
			return _touchArea;
		}
		set
		{
			_touchArea = value;
		}
	}

	public float ThumbAreaRadius
	{
		get
		{
			return _thumbRadius;
		}
		set
		{
			_thumbRadius = value;
		}
	}

	public Vector2 Value { get; private set; }

	public float ThumbTouchScale
	{
		get
		{
			return _thumbScaleOnTouch;
		}
		set
		{
			_thumbScaleOnTouch = value;
		}
	}

	public bool HideBase
	{
		get
		{
			return _hideBase;
		}
		set
		{
			_hideBase = value;
		}
	}

	public float DeadZone
	{
		get
		{
			return _deadZone;
		}
		set
		{
			ref float deadZone = ref _deadZone;
			float num;
			if (value < 0f)
			{
				num = 0f;
			}
			else
			{
				num = ((!(1f < value)) ? value : 1f);
			}
			deadZone = num;
		}
	}

	public bool IsStatic
	{
		get
		{
			return _isStatic;
		}
		set
		{
			_isStatic = value;
			if (Application.isPlaying)
			{
				if (_baseSprite != null)
				{
					_baseSprite.gameObject.SetActive(_isStatic);
				}
				if (_thumbSprite != null)
				{
					_thumbSprite.gameObject.SetActive(_isStatic);
				}
			}
		}
	}

	public bool IsTouched => _isHold;

	public float Size
	{
		get
		{
			return _size;
		}
		set
		{
			_size = value;
			Transform transform = this.transform;
			float size = _size;
			Vector3 localScale = new Vector3(size * Vector3.one.x, size * Vector3.one.y, Vector3.one.z * size);
			transform.localScale = localScale;
		}
	}

	public event Action OnTouchBegin
	{
		[CompilerGenerated]
		add
		{
			Action action = this.m_OnTouchBegin;
			while (true)
			{
				Action action2 = Interlocked.CompareExchange(ref this.m_OnTouchBegin, (Action)Delegate.Combine(action, value), action);
				if ((object)action2 == action)
				{
					break;
				}
				action = action2;
			}
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.m_OnTouchBegin;
			while (true)
			{
				Action action2 = Interlocked.CompareExchange(ref this.m_OnTouchBegin, (Action)Delegate.Remove(action, value), action);
				if ((object)action2 == action)
				{
					break;
				}
				action = action2;
			}
		}
	}

	public event Action OnTouchEnd
	{
		[CompilerGenerated]
		add
		{
			Action action = this.m_OnTouchEnd;
			while (true)
			{
				Action action2 = Interlocked.CompareExchange(ref this.m_OnTouchEnd, (Action)Delegate.Combine(action, value), action);
				if ((object)action2 == action)
				{
					break;
				}
				action = action2;
			}
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.m_OnTouchEnd;
			while (true)
			{
				Action action2 = Interlocked.CompareExchange(ref this.m_OnTouchEnd, (Action)Delegate.Remove(action, value), action);
				if ((object)action2 == action)
				{
					break;
				}
				action = action2;
			}
		}
	}

	private void Awake()
	{
		Transform transform = this.transform.Find("base");
		if (transform != null)
		{
			_baseSprite = transform.GetComponent<SpriteRenderer>();
		}
		Transform transform2 = this.transform.Find("thumb");
		if (transform2 != null)
		{
			_thumbSprite = transform2.GetComponent<SpriteRenderer>();
			Vector3 localScale = _thumbSprite.transform.localScale;
			_thumbOriginScale = localScale;
		}
		IsStatic = _isStatic;
	}

	private void Update()
	{
		SpriteRenderer thumbSprite = _thumbSprite;
		if (thumbSprite == null || _baseSprite == null || _camera == null)
		{
			return;
		}
		float width = _touchArea.width;
		float height = _touchArea.height;
		float num = ((!(width < 0f)) ? -0f : width);
		float num2 = ((!(width < 0f)) ? width : (0f - width));
		float num3 = ((!(height < 0f)) ? height : (0f - height));
		float num4 = ((!(height < 0f)) ? -0f : height);
		float x = _touchArea.x;
		float y = _touchArea.y;
		Vector3 position = _camera.transform.position;
		Vector3 position2 = _camera.transform.position;
		Vector3 vector;
		float num11;
		float num12;
		Action action2;
		float num13;
		float num14;
		bool mousePressed = Input.touchCount < 1 && Input.GetMouseButton(0);
		int pointerCount = (Input.touchCount >= 1) ? Input.touchCount : (mousePressed ? 1 : 0);
		if (pointerCount >= 1)
		{
			float num5 = x + num + position.x;
			float num6 = y + num4 + position2.y;
			float num7 = num2 + num5;
			float num8 = num3 + num6;
			int num9 = 0;
			int fingerId;
			while (true)
			{
				Vector2 position3;
				if (Input.touchCount >= 1)
				{
					fingerId = Input.GetTouch(num9).fingerId;
					position3 = Input.GetTouch(num9).position;
				}
				else
				{
					fingerId = 0;
					position3 = Input.mousePosition;
				}
				Camera camera = _camera;
				Vector3 position4 = new Vector3(position3.x, position3.y);
				vector = camera.ScreenToWorldPoint(position4);
				if (num5 <= vector.x && vector.x < num7 && num6 <= vector.y && vector.y < num8)
				{
					break;
				}
				int num10 = num9 + 1;
				if (num10 < pointerCount)
				{
					num9 = num10;
					continue;
				}
				goto IL_01d3;
			}
			if (_isHold)
			{
				if (_fingerId != fingerId)
				{
					bool isStatic = _isStatic;
					_fingerId = fingerId;
					if (!isStatic)
					{
						Transform transform = this.transform;
						Vector3 position5 = this.transform.position;
						Vector3 position6 = new Vector3(vector.x, vector.y, position5.z);
						transform.position = position6;
					}
					num11 = vector.x;
					num12 = vector.y;
				}
				else
				{
					num11 = vector.x;
					num12 = vector.y;
				}
			}
			else
			{
				bool isStatic2 = _isStatic;
				_isHold = true;
				if (!isStatic2)
				{
					Transform transform2 = this.transform;
					Vector3 position7 = this.transform.position;
					Vector3 position8 = new Vector3(vector.x, vector.y, position7.z);
					transform2.position = position8;
				}
				_baseSprite.gameObject.SetActive(value: true);
				_thumbSprite.gameObject.SetActive(value: true);
				Transform transform3 = _thumbSprite.transform;
				Vector3 localScale = transform3.localScale;
				float thumbScaleOnTouch = _thumbScaleOnTouch;
				Vector3 localScale2 = new Vector3(localScale.x * thumbScaleOnTouch, localScale.y * thumbScaleOnTouch, localScale.z * thumbScaleOnTouch);
				transform3.localScale = localScale2;
				Action action = this.m_OnTouchBegin;
				_fingerId = fingerId;
				if (action != null)
				{
					action2 = action;
					num13 = vector.x;
					num14 = vector.y;
					goto IL_0337;
				}
				num11 = vector.x;
				num12 = vector.y;
			}
			goto IL_0347;
		}
		float num15 = 0f;
		float num16 = 0f;
		goto IL_01f3;
		IL_0337:
		action2();
		num11 = num13;
		num12 = num14;
		goto IL_0347;
		IL_0347:
		if (_isHold)
		{
			Vector3 position9 = this.transform.position;
			Vector3 position10 = _thumbSprite.transform.position;
			float num17 = num11 - position9.x;
			float num18 = num12 - position9.y;
			float num19 = _thumbRadius * _size;
			float num20 = num17 * num17 + num18 * num18;
			float num22;
			float num23;
			if (num19 * num19 < num20)
			{
				float num21 = (float)Math.Sqrt(num20);
				num22 = num17 / num21 * num19;
				num23 = num18 / num21 * num19;
			}
			else
			{
				num22 = num17;
				num23 = num18;
			}
			Vector3 position11 = new Vector3(position9.x + num22, position9.y + num23, position10.z);
			_thumbSprite.transform.position = position11;
			Vector3 localPosition = _thumbSprite.transform.localPosition;
			float thumbRadius = _thumbRadius;
			float num24 = localPosition.x / thumbRadius;
			float num25 = localPosition.y / thumbRadius;
			float deadZone = _deadZone;
			Value = new Vector2(num24, num25);
			float num27;
			float num28;
			if (0f < num24)
			{
				float num26 = (num24 - deadZone) / (1f - deadZone);
				num27 = ((!(1f < num26)) ? num26 : 1f) + 0f;
				num28 = num26;
			}
			else
			{
				float num29 = (0f - num24 - deadZone) / (1f - deadZone);
				num27 = 0f - ((!(1f < num29)) ? num29 : 1f);
				num28 = num29;
			}
			float num30 = 1f - deadZone;
			float num31 = (num25 - deadZone) / num30;
			float num32 = (0f - num25 - deadZone) / num30;
			vJoystick vJoystick2 = this;
			float x2 = ((!(num28 < 0f)) ? num27 : 0f);
			float y2;
			if (0f < num25)
			{
				y2 = ((!(num31 < 0f)) ? (((!(1f < num31)) ? num31 : 1f) + 0f) : 0f);
			}
			else
			{
				y2 = ((!(num32 < 0f)) ? (0f - ((!(1f < num32)) ? num32 : 1f)) : 0f);
			}
			vJoystick2.Value = new Vector2(x2, y2);
		}
		return;
		IL_01f3:
		if (_isHold)
		{
			SpriteRenderer thumbSprite2 = _thumbSprite;
			_isHold = false;
			Transform transform4 = thumbSprite2.transform;
			transform4.localPosition = Vector3.zero;
			_thumbSprite.transform.localScale = _thumbOriginScale;
			SpriteRenderer baseSprite = _baseSprite;
			bool isStatic3 = _isStatic;
			Value = Vector2.zero;
			byte active;
			GameObject gameObject2;
			if (isStatic3)
			{
				GameObject gameObject = baseSprite.gameObject;
				active = ((!_hideBase) ? ((byte)1) : ((byte)0));
				gameObject2 = gameObject;
			}
			else
			{
				baseSprite.gameObject.SetActive(value: false);
				GameObject gameObject3 = _thumbSprite.gameObject;
				gameObject2 = gameObject3;
				active = 0;
			}
			gameObject2.SetActive(active != 0);
			Action action3 = this.m_OnTouchEnd;
			if (action3 != null)
			{
				action2 = action3;
				num13 = num15;
				num14 = num16;
				goto IL_0337;
			}
			num11 = num15;
			num12 = num16;
		}
		else
		{
			num11 = num15;
			num12 = num16;
		}
		goto IL_0347;
		IL_01d3:
		num15 = vector.x;
		num16 = vector.y;
		goto IL_01f3;
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = new Color(0f, 1f, 0f);
		if (_camera != null)
		{
			Vector3 position = _camera.transform.position;
			float x = _touchArea.x;
			float width = _touchArea.width;
			Vector3 position2 = _camera.transform.position;
			float y = _touchArea.y;
			float height = _touchArea.height;
			Vector3 position3 = transform.position;
			Vector3 center = new Vector3(position.x + x + width * 0.5f, position2.y + y + height * 0.5f, position3.z);
			Vector3 size = new Vector3(_touchArea.width, _touchArea.height);
			Gizmos.DrawWireCube(center, size);
		}
		Gizmos.color = new Color(1f, 235f / 255f, 4f / 255f);
		Vector3 position4 = transform.position;
		Gizmos.DrawWireSphere(position4, _thumbRadius * _size);
		Gizmos.color = new Color(1f, 0f, 0f);
		Vector3 position5 = transform.position;
		float num = _thumbRadius * _size;
		float num2 = num * _deadZone;
		Gizmos.DrawWireCube(position5, new Vector3(num2 + num2, num + num));
		Vector3 position6 = transform.position;
		float num3 = _thumbRadius * _size;
		float num4 = num3 * _deadZone;
		Gizmos.DrawWireCube(position6, new Vector3(num3 + num3, num4 + num4));
	}
}
