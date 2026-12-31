using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace VG.Utilites
{
	[AddComponentMenu("TweensLibrary/TLComponent")]
	public class TLComponent : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerClickHandler
	{
		[SerializeField]
		private GameObject _tweenTarget;

		[SerializeField]
		private TLComponentTriggerType _triggerType;

		[SerializeField]
		private string _customTrigger;

		[SerializeField]
		private bool _destroyOnComplete;

		[SerializeField]
		private bool _fromLibrary;

		[SerializeField]
		private string _name;

		[SerializeField]
		private TLElementActionType _actionType;

		[SerializeField]
		private TLElementTweenType _tweenType = TLElementTweenType.To;

		[SerializeField]
		private float _fromFloat;

		[SerializeField]
		private Vector3 _fromVector;

		[SerializeField]
		private Color _fromColor = new Color(1f, 1f, 1f);

		[SerializeField]
		private float _toFloat;

		[SerializeField]
		private Vector3 _toVector;

		[SerializeField]
		private Color _toColor = new Color(1f, 1f, 1f);

		[SerializeField]
		private float _time = 0.5f;

		[SerializeField]
		private bool _useRandomTime;

		[SerializeField]
		private float _minTime = 0.5f;

		[SerializeField]
		private float _maxTime = 1f;

		[SerializeField]
		private Ease _ease = Ease.Linear;

		[SerializeField]
		private bool _isRelative;

		[SerializeField]
		private bool _resetOnComplete;

		[SerializeField]
		private float _delay;

		[SerializeField]
		private int _loops = 1;

		[SerializeField]
		private LoopType _loopType;

		[SerializeField]
		private bool _isTimeScaleIndependent;

		[SerializeField]
		private bool _useEvents;

		[SerializeField]
		private UnityEvent _onStartEvent;

		[SerializeField]
		private UnityEvent _onCompleteEvent;

		private Selectable _selectable;

		private void Awake()
		{
			if (_triggerType == TLComponentTriggerType.Awake)
			{
				PlayAndReturnTween();
			}
		}

		private void Start()
		{
			if (_triggerType == TLComponentTriggerType.Start)
			{
				PlayAndReturnTween();
			}
		}

		private void OnEnable()
		{
			if (_triggerType == TLComponentTriggerType.OnEnable)
			{
				PlayAndReturnTween();
			}
		}

		private void OnValidate()
		{
			if (_tweenTarget == null)
			{
				_tweenTarget = gameObject;
			}
		}

		private void OnMouseDown()
		{
			if (_triggerType == TLComponentTriggerType.OnDown)
			{
				PlayAndReturnTween();
			}
		}

		private void OnMouseUp()
		{
			if (_triggerType == TLComponentTriggerType.OnUp)
			{
				PlayAndReturnTween();
			}
		}

		private void OnMouseUpAsButton()
		{
			if (_triggerType == TLComponentTriggerType.OnClick)
			{
				PlayAndReturnTween();
			}
		}

		public void Play()
		{
			PlayAndReturnTween();
		}

		public Tweener PlayAndReturnTween()
		{
			GameObject target;
			if (_tweenTarget == null)
			{
				GameObject gameObject = this.gameObject;
				target = gameObject;
			}
			else
			{
				target = _tweenTarget;
			}
			Tweener t;
			if (_fromLibrary)
			{
				Tweener tweener = TL.Play(_name, target);
				t = tweener;
			}
			else
			{
				long num = (long)_actionType * 1374389535L;
				object obj;
				object to;
				switch ((int)(num >> 37) + (int)((ulong)num >> 63))
				{
				case 0:
				{
					Vector3 fromVector = _fromVector;
					object obj6 = fromVector;
					Vector3 toVector = _toVector;
					object obj7 = toVector;
					obj = obj6;
					to = obj7;
					break;
				}
				case 1:
				{
					float fromFloat = _fromFloat;
					object obj4 = fromFloat;
					float toFloat = _toFloat;
					object obj5 = toFloat;
					obj = obj4;
					to = obj5;
					break;
				}
				case 2:
				{
					Color fromColor = _fromColor;
					object obj2 = fromColor;
					Color toColor = _toColor;
					object obj3 = toColor;
					obj = obj2;
					to = obj3;
					break;
				}
				default:
					obj = null;
					to = null;
					break;
				}
				float time;
				if (_useRandomTime)
				{
					float num2 = UnityEngine.Random.Range(_minTime, _maxTime);
					time = num2;
				}
				else
				{
					time = _time;
				}
				Ease ease = _ease;
				bool isRelative = _isRelative;
				TLElementActionType actionType = _actionType;
				TLElementTweenType tweenType = _tweenType;
				bool resetOnComplete = _resetOnComplete;
				TLElement element = new TLElement(actionType, tweenType, obj, to, time, ease, isRelative, resetOnComplete);
				Tweener tweener2 = TL.Play(element, target);
				t = tweener2;
			}
			Action onComplete = null;
			if (_useEvents)
			{
				if (_onStartEvent != null)
				{
					TweenCallback action = () =>
					{
						_onStartEvent.Invoke();
					};
					t.OnStart(action);
				}
				if (_onCompleteEvent != null)
				{
					Action a = onComplete;
					Action b = () =>
					{
						_onCompleteEvent.Invoke();
					};
					Delegate obj8 = Delegate.Combine(a, b);
					if ((object)obj8 != null)
					{
						onComplete = (Action)obj8;
					}
					else
					{
						onComplete = null;
					}
				}
			}
			if (_destroyOnComplete)
			{
				Action a2 = onComplete;
				Action b2 = () =>
				{
					UnityEngine.Object.Destroy(this.gameObject);
				};
				Delegate obj9 = Delegate.Combine(a2, b2);
				if ((object)obj9 != null)
				{
					onComplete = (Action)obj9;
				}
				else
				{
					onComplete = null;
				}
			}
			if (onComplete != null)
			{
				TweenCallback action2 = () =>
				{
					Action action3 = onComplete;
					action3();
				};
				t.OnComplete(action2);
			}
			return t.SetDelay(_delay).SetLoops(_loops, _loopType).SetUpdate(_isTimeScaleIndependent);
		}

		public void Trigger(string trigger)
		{
			if (_customTrigger == trigger)
			{
				PlayAndReturnTween();
			}
		}

		public Tweener TriggerAndReturnTween(string trigger)
		{
			if (_customTrigger == trigger)
			{
				return PlayAndReturnTween();
			}
			return null;
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			if (_triggerType == TLComponentTriggerType.OnDown && CheckInteractable())
			{
				PlayAndReturnTween();
			}
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			if (_triggerType == TLComponentTriggerType.OnUp && CheckInteractable())
			{
				PlayAndReturnTween();
			}
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			if (_triggerType == TLComponentTriggerType.OnClick && CheckInteractable())
			{
				PlayAndReturnTween();
			}
		}

		private bool CheckInteractable()
		{
			if (_selectable == null)
			{
				_selectable = GetComponent<Selectable>();
			}
			byte b;
			if (_selectable != null)
			{
				Selectable selectable = _selectable;
				b = (selectable.IsInteractable() ? ((byte)1) : ((byte)0));
			}
			else
			{
				b = 1;
			}
			return (byte)(b & 1) != 0;
		}
	}
}
