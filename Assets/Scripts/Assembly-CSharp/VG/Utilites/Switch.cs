using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace VG.Utilites
{
	[RequireComponent(typeof(RectTransform))]
	public class Switch : Selectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler
	{
		[SerializeField]
		private bool _isOn;

		[SerializeField]
		private RectTransform _knob;

		[SerializeField]
		private Vector2 _offPosition = new Vector2(-50f, 0f);

		[SerializeField]
		private Vector2 _onPosition = new Vector2(50f, 0f);

		[SerializeField]
		private Graphic _target;

		[SerializeField]
		private Color _targetOffColor = new Color(1f, 1f, 1f);

		[SerializeField]
		private Color _targetOnColor = new Color(1f, 1f, 1f);

		[SerializeField]
		private Graphic _onGraphic;

		[SerializeField]
		private Graphic _offGraphic;

		[SerializeField]
		private float _duration = 0.1f;

		public UnityEvent<bool> onValueChanged = new UnityEvent<bool>();

		public bool IsOn
		{
			get
			{
				return _isOn;
			}
			set
			{
				if (_isOn != value)
				{
					Set(value);
				}
			}
		}

		public Color TargetOffColor
		{
			get
			{
				return _targetOffColor;
			}
			set
			{
				Color color = default;
				Graphic target = _target;
				_targetOffColor = value;
				if (target != null)
				{
					Graphic target2 = _target;
					ref float a = ref __Rewind.Unset<float>.Value;
					ref float g = ref __Rewind.Unset<float>.Value;
					float b;
					if (_isOn)
					{
						a = ref _targetOnColor.a;
						g = ref _targetOnColor.g;
						b = _targetOnColor.b;
						color.r = _targetOnColor.r;
					}
					else
					{
						a = ref _targetOffColor.a;
						g = ref _targetOffColor.g;
						b = _targetOffColor.b;
						color.r = _targetOffColor.r;
					}
					color.g = g;
					color.b = b;
					color.a = a;
					target2.color = color;
				}
			}
		}

		public Color TargetOnColor
		{
			get
			{
				return _targetOnColor;
			}
			set
			{
				Color color = default;
				Graphic target = _target;
				_targetOnColor = value;
				if (target != null)
				{
					Graphic target2 = _target;
					ref float a = ref __Rewind.Unset<float>.Value;
					ref float g = ref __Rewind.Unset<float>.Value;
					float b;
					if (_isOn)
					{
						a = ref _targetOnColor.a;
						g = ref _targetOnColor.g;
						b = _targetOnColor.b;
						color.r = _targetOnColor.r;
					}
					else
					{
						a = ref _targetOffColor.a;
						g = ref _targetOffColor.g;
						b = _targetOffColor.b;
						color.r = _targetOffColor.r;
					}
					color.g = g;
					color.b = b;
					color.a = a;
					target2.color = color;
				}
			}
		}

		public float Duration
		{
			get
			{
				return _duration;
			}
			set
			{
				_duration = value;
			}
		}

		protected override void Start()
		{
			PlayEffect(instant: true);
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			PlayEffect(instant: true);
		}

		public void SetIsOnWithoutNotify(bool value)
		{
			if (_isOn != value)
			{
				Set(value, notify: false);
			}
		}

		public virtual void OnPointerClick(PointerEventData eventData)
		{
			if (eventData.button == PointerEventData.InputButton.Left)
			{
				DoSwitch();
			}
		}

		public virtual void OnSubmit(BaseEventData eventData)
		{
			DoSwitch();
		}

		private void Set(bool isOn, bool notify = true)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%642 Add)");
			_isOn = isOn;
			PlayEffect(instant: false);
			if (notify)
			{
				UISystemProfilerApi.AddMarker("Switch.value", this);
				UnityEvent<bool> unityEvent = onValueChanged;
				unityEvent.Invoke((byte)__Rewind.Opaque<long>("__frame()") != 0);
			}
		}

		private void PlayEffect(bool instant)
		{
			Color color = default;
			Color toValue = default;
			if (!IsActive())
			{
				return;
			}
			float duration = (instant ? 0f : _duration);
			if (_knob != null)
			{
				if (instant)
				{
					bool isOn = _isOn;
					Vector3 localPosition = new Vector3(isOn ? _onPosition.x : _offPosition.x, isOn ? _onPosition.y : _offPosition.y);
					_knob.localPosition = localPosition;
				}
				else
				{
					Func<Vector2> getter = () =>
					{
						__Rewind.Note("1 part(s) of this method were not recovered: could not rebuild UnityEngine.Vector2 from a UnityEngine.Vector3");
						return __Rewind.Opaque<Vector2>("__struct_from_value(this._knob.get_localPosition())");
					};
					Action<Vector2> setter = (Vector2 p) =>
					{
						_knob.localPosition = new Vector3(p.x, p.y);
					};
					bool isOn2 = _isOn;
					Vector2 toValue2 = new Vector2(isOn2 ? _onPosition.x : _offPosition.x, isOn2 ? _onPosition.y : _offPosition.y);
					this.Tween(getter, setter, toValue2, duration);
				}
			}
			if (_target != null)
			{
				if (instant)
				{
					Graphic target = _target;
					ref float a = ref __Rewind.Unset<float>.Value;
					ref float b = ref __Rewind.Unset<float>.Value;
					ref float g = ref __Rewind.Unset<float>.Value;
					Color color2;
					if (_isOn)
					{
						a = ref _targetOnColor.a;
						b = ref _targetOnColor.b;
						g = ref _targetOnColor.g;
						color2 = _targetOnColor;
					}
					else
					{
						a = ref _targetOffColor.a;
						b = ref _targetOffColor.b;
						g = ref _targetOffColor.g;
						color2 = _targetOffColor;
					}
					color.r = color2.r;
					color.g = g;
					color.b = b;
					color.a = a;
					target.color = color;
				}
				else
				{
					Func<Color> getter2 = () =>
					{
						Graphic target2 = _target;
						return target2.color;
					};
					Action<Color> setter2 = (Color c) =>
					{
						Graphic target2 = _target;
						target2.color = c;
					};
					ref Color reference = ref __Rewind.Unset<Color>.Value;
					ref float g2 = ref __Rewind.Unset<float>.Value;
					ref float b2 = ref __Rewind.Unset<float>.Value;
					float a2;
					if (_isOn)
					{
						reference = ref _targetOnColor;
						g2 = ref _targetOnColor.g;
						b2 = ref _targetOnColor.b;
						a2 = _targetOnColor.a;
					}
					else
					{
						reference = ref _targetOffColor;
						g2 = ref _targetOffColor.g;
						b2 = ref _targetOffColor.b;
						a2 = _targetOffColor.a;
					}
					toValue.r = reference.r;
					toValue.g = g2;
					toValue.b = b2;
					toValue.a = a2;
					this.Tween(getter2, setter2, toValue, duration);
				}
			}
			if (_onGraphic != null)
			{
				Graphic onGraphic = _onGraphic;
				onGraphic.CrossFadeAlpha(_isOn ? 1f : 0f, duration, ignoreTimeScale: true);
			}
			if (_offGraphic != null)
			{
				Graphic offGraphic = _offGraphic;
				offGraphic.CrossFadeAlpha(_isOn ? 0f : 1f, duration, ignoreTimeScale: true);
			}
		}

		private void DoSwitch()
		{
			if (IsActive() && IsInteractable())
			{
				Set(!_isOn);
			}
		}
	}
}
