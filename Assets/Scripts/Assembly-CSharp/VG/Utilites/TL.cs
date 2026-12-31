using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

namespace VG.Utilites
{
	public static class TL
	{
		private interface ITLTweenDesc
		{
			bool IsRelative { get; }

			void Reset();
		}

		private class TLTweenDesc<T> : ITLTweenDesc where T : struct
		{
			private readonly DOSetter<T> _setter;

			private readonly T _initValue;

			public T Value { get; private set; }

			public bool IsRelative { get; private set; }

			public TLTweenDesc(TLElementTweenType tweenType, DOGetter<T> getter, DOSetter<T> setter, DOSetter<T> relativeSetter, object from, object to, bool isRelative)
			{
				_initValue = getter();
				DOSetter<T> apply = isRelative ? relativeSetter : setter;
				if (tweenType == TLElementTweenType.From)
				{
					Value = _initValue;
					apply((T)from);
					IsRelative = false;
				}
				else if (tweenType == TLElementTweenType.To)
				{
					Value = (T)to;
					IsRelative = isRelative;
				}
				else
				{
					Value = (T)to;
					apply((T)from);
					IsRelative = isRelative;
				}
				_setter = setter;
			}

			public void Reset()
			{
				_setter(_initValue);
			}
		}

		private static TLResource _resource;

		public static float TweensTimeScale
		{
			get
			{
				if (Check())
				{
					return DOTween.timeScale;
				}
				return 1f;
			}
			set
			{
				if (Check())
				{
					_resource.TweensTimeScale = value;
				}
			}
		}

		public static TLElement Get(string name)
		{
			if (Check())
			{
				TLElement element = _resource.GetElement(name);
				if (element != null)
				{
					return element;
				}
			}
			string message = "TweensLibrary: element " + name + " is not found";
			Exception exception = new Exception(message);
			Debug.LogException(exception);
			return null;
		}

		public static TLElement[] GetAll()
		{
			if (Check())
			{
				return _resource.GetElements();
			}
			return null;
		}

		public static Tweener Play(string name, GameObject target)
		{
			TLElement tLElement = Get(name);
			if (tLElement != null)
			{
				TLElementTweenType tweenType = tLElement.TweenType;
				object obj = tLElement.From;
				return PlayTween(tLElement, target, tweenType, obj, tLElement.To, tLElement.IsRelative, tLElement.ResetOnComplete);
			}
			return null;
		}

		public static Tweener Play(TLElement element, GameObject target)
		{
			if (Check())
			{
				TLElementTweenType tweenType = element.TweenType;
				object obj = element.From;
				return PlayTween(element, target, tweenType, obj, element.To, element.IsRelative, element.ResetOnComplete);
			}
			return null;
		}

		public static Tweener PlayTo(string name, GameObject target, object to, bool isRelative = false, bool resetOnComplete = false)
		{
			TLElement tLElement = Get(name);
			if (tLElement != null)
			{
				return PlayTween(tLElement, target, TLElementTweenType.To, tLElement.From, to, isRelative, resetOnComplete);
			}
			return null;
		}

		public static Tweener PlayFrom(string name, GameObject target, object from, bool isRelative = false, bool resetOnComplete = false)
		{
			TLElement tLElement = Get(name);
			if (tLElement != null)
			{
				return PlayTween(tLElement, target, TLElementTweenType.From, from, tLElement.To, isRelative, resetOnComplete);
			}
			return null;
		}

		public static Tweener PlayFromTo(string name, GameObject target, object from, object to, bool isRelative = false, bool resetOnComplete = false)
		{
			TLElement tLElement = Get(name);
			if (tLElement != null)
			{
				return PlayTween(tLElement, target, TLElementTweenType.FromTo, from, to, isRelative, resetOnComplete);
			}
			return null;
		}

		public static List<Tweener> Trigger(GameObject gameObject, string trigger, bool includeChildren = false, TweenCallback onCompleteAction = null)
		{
			TLComponent[] source;
			if (includeChildren)
			{
				TLComponent[] componentsInChildren = gameObject.GetComponentsInChildren<TLComponent>();
				source = componentsInChildren;
			}
			else
			{
				TLComponent[] components = gameObject.GetComponents<TLComponent>();
				source = components;
			}
			Func<TLComponent, Tweener> selector = (TLComponent c) => c.TriggerAndReturnTween(trigger);
			IEnumerable<Tweener> source2 = source.Select(selector);
			Func<Tweener, bool> predicate = (Tweener t) => t != null;
			List<Tweener> list = source2.Where(predicate).ToList();
			if (onCompleteAction != null)
			{
				Tweener longest = list.GetLongest();
				if (longest != null)
				{
					longest.OnComplete(onCompleteAction);
				}
				else
				{
					onCompleteAction();
				}
			}
			return list;
		}

		public static TLElementValueType GetValueType(this TLElementActionType actionType)
		{
			return (TLElementValueType)((int)actionType / 100);
		}

		public static Tweener GetLongest(this IEnumerable<Tweener> tweens)
		{
			Tweener longest = null;
			float longestTime = -1f;
			foreach (Tweener t in tweens)
			{
				if (t == null)
				{
					continue;
				}
				float time = t.Delay() + t.Duration() * (float)t.Loops();
				if (time > longestTime)
				{
					longestTime = time;
					longest = t;
				}
			}
			return longest;
		}

		public static T OnComplete<T>(this T t, TweenCallback action, bool removeOtherActions = false) where T : Tween
		{
			if (t != null && t.IsActive())
			{
				TweenCallback onComplete;
				if (removeOtherActions)
				{
					onComplete = action;
				}
				else
				{
					Delegate obj = Delegate.Combine(t.onComplete, action);
					if ((object)obj != null)
					{
						t.onComplete = (TweenCallback)obj;
						goto IL_0067;
					}
					onComplete = null;
				}
				t.onComplete = onComplete;
			}
			goto IL_0067;
			IL_0067:
			return t;
		}

		private static bool Check()
		{
			if (_resource == null)
			{
				_resource = Resources.Load<TLResource>("TL/TLResource");
			}
			bool flag = _resource != null;
			if (!flag)
			{
				Debug.LogError("TweensLibrary: resource file is not found!");
			}
			return flag;
		}

		private static Tweener PlayTween(TLElement element, GameObject target, TLElementTweenType tweenType, object from, object to, bool isRelative, bool resetOnComplete)
		{
			if (element.IsGeneric)
			{
				Debug.LogError("TweensLibrary: can't play generic element " + target.name);
				return null;
			}
			float duration;
			if (element._useRandomTime)
			{
				duration = UnityEngine.Random.Range(element._minTime, element._maxTime);
			}
			else
			{
				duration = element._time;
			}
			ITLTweenDesc description = null;
			Tweener t = null;
			Transform transform = target.transform;
			switch (element.ActionType)
			{
			case TLElementActionType.Position:
			{
				TLTweenDesc<Vector3> desc = new TLTweenDesc<Vector3>(tweenType, () => transform.position, v => transform.position = v, v => transform.position = transform.position + v, from, to, isRelative);
				description = desc;
				t = transform.DOMove(desc.Value, duration);
				break;
			}
			case TLElementActionType.Rotation:
			{
				TLTweenDesc<Vector3> desc = new TLTweenDesc<Vector3>(tweenType, () => transform.eulerAngles, v => transform.eulerAngles = v, v => transform.eulerAngles = transform.eulerAngles + v, from, to, isRelative);
				description = desc;
				t = transform.DORotate(desc.Value, duration);
				break;
			}
			case TLElementActionType.Scale:
			{
				TLTweenDesc<Vector3> desc = new TLTweenDesc<Vector3>(tweenType, () => transform.localScale, v => transform.localScale = v, v => transform.localScale = transform.localScale + v, from, to, isRelative);
				description = desc;
				t = transform.DOScale(desc.Value, duration);
				break;
			}
			case TLElementActionType.LocalPosition:
			{
				TLTweenDesc<Vector3> desc = new TLTweenDesc<Vector3>(tweenType, () => transform.localPosition, v => transform.localPosition = v, v => transform.localPosition = transform.localPosition + v, from, to, isRelative);
				description = desc;
				t = transform.DOLocalMove(desc.Value, duration);
				break;
			}
			case TLElementActionType.LocalRotation:
			{
				TLTweenDesc<Vector3> desc = new TLTweenDesc<Vector3>(tweenType, () => transform.localEulerAngles, v => transform.localEulerAngles = v, v => transform.localEulerAngles = transform.localEulerAngles + v, from, to, isRelative);
				description = desc;
				t = transform.DOLocalRotate(desc.Value, duration, RotateMode.FastBeyond360);
				break;
			}
			case TLElementActionType.Fade:
			{
				CanvasGroup canvasGroup = target.GetComponentInChildren<CanvasGroup>();
				if (canvasGroup != null)
				{
					TLTweenDesc<float> desc = new TLTweenDesc<float>(tweenType, () => canvasGroup.alpha, v => canvasGroup.alpha = v, v => canvasGroup.alpha += v, from, to, isRelative);
					description = desc;
					t = canvasGroup.DOFade(desc.Value, duration);
				}
				else
				{
					Graphic graphics = target.GetComponentInChildren<Graphic>();
					if (graphics != null)
					{
						TLTweenDesc<float> desc = new TLTweenDesc<float>(tweenType, () => graphics.color.a, v => graphics.color = graphics.color.SetAlpha(v), v => graphics.color = graphics.color.SetAlpha(graphics.color.a + v), from, to, isRelative);
						description = desc;
						t = graphics.DOFade(desc.Value, duration);
					}
					else
					{
						SpriteRenderer sprite = target.GetComponentInChildren<SpriteRenderer>();
						if (sprite == null)
						{
							Debug.LogError("TweensLibrary: can't fade " + target.name);
							return null;
						}
						TLTweenDesc<float> desc = new TLTweenDesc<float>(tweenType, () => sprite.color.a, v => sprite.color = sprite.color.SetAlpha(v), v => sprite.color = sprite.color.SetAlpha(sprite.color.a + v), from, to, isRelative);
						description = desc;
						t = sprite.DOFade(desc.Value, duration);
					}
				}
				break;
			}
			case TLElementActionType.Color:
			{
				Graphic graphics = target.GetComponentInChildren<Graphic>();
				if (graphics != null)
				{
					TLTweenDesc<Color> desc = new TLTweenDesc<Color>(tweenType, () => graphics.color, v => graphics.color = v, v => graphics.color = graphics.color + v, from, to, isRelative);
					description = desc;
					t = graphics.DOColor(desc.Value, duration);
				}
				else
				{
					SpriteRenderer sprite = target.GetComponentInChildren<SpriteRenderer>();
					if (sprite == null)
					{
						Debug.LogError("TweensLibrary: can't color " + target.name);
						return null;
					}
					TLTweenDesc<Color> desc = new TLTweenDesc<Color>(tweenType, () => sprite.color, v => sprite.color = v, v => sprite.color = sprite.color + v, from, to, isRelative);
					description = desc;
					t = sprite.DOColor(desc.Value, duration);
				}
				break;
			}
			case TLElementActionType.PositionX:
			{
				TLTweenDesc<float> desc = CreateFloatDesc(tweenType, () => transform.position.x, v => transform.position = transform.position.SetX(v), v => transform.position = transform.position.SetX(transform.position.x + v), from, to, isRelative);
				description = desc;
				t = transform.DOMoveX(desc.Value, duration);
				break;
			}
			case TLElementActionType.PositionY:
			{
				TLTweenDesc<float> desc = CreateFloatDesc(tweenType, () => transform.position.y, v => transform.position = transform.position.SetY(v), v => transform.position = transform.position.SetY(transform.position.y + v), from, to, isRelative);
				description = desc;
				t = transform.DOMoveY(desc.Value, duration);
				break;
			}
			case TLElementActionType.PositionZ:
			{
				TLTweenDesc<float> desc = CreateFloatDesc(tweenType, () => transform.position.z, v => transform.position = transform.position.SetZ(v), v => transform.position = transform.position.SetZ(transform.position.z + v), from, to, isRelative);
				description = desc;
				t = transform.DOMoveZ(desc.Value, duration);
				break;
			}
			case TLElementActionType.RotationX:
			{
				TLTweenDesc<float> desc = CreateFloatDesc(tweenType, () => transform.eulerAngles.x, v => transform.eulerAngles = transform.eulerAngles.SetX(v), v => transform.eulerAngles = transform.eulerAngles.SetX(transform.eulerAngles.x + v), from, to, isRelative);
				description = desc;
				t = transform.DORotate(transform.eulerAngles.SetX(desc.Value), duration);
				break;
			}
			case TLElementActionType.RotationY:
			{
				TLTweenDesc<float> desc = CreateFloatDesc(tweenType, () => transform.eulerAngles.y, v => transform.eulerAngles = transform.eulerAngles.SetY(v), v => transform.eulerAngles = transform.eulerAngles.SetY(transform.eulerAngles.y + v), from, to, isRelative);
				description = desc;
				t = transform.DORotate(transform.eulerAngles.SetY(desc.Value), duration);
				break;
			}
			case TLElementActionType.RotationZ:
			{
				TLTweenDesc<float> desc = CreateFloatDesc(tweenType, () => transform.eulerAngles.z, v => transform.eulerAngles = transform.eulerAngles.SetZ(v), v => transform.eulerAngles = transform.eulerAngles.SetZ(transform.eulerAngles.z + v), from, to, isRelative);
				description = desc;
				t = transform.DORotate(transform.eulerAngles.SetZ(desc.Value), duration);
				break;
			}
			case TLElementActionType.ScaleX:
			{
				TLTweenDesc<float> desc = CreateFloatDesc(tweenType, () => transform.localScale.x, v => transform.localScale = transform.localScale.SetX(v), v => transform.localScale = transform.localScale.SetX(transform.localScale.x + v), from, to, isRelative);
				description = desc;
				t = transform.DOScaleX(desc.Value, duration);
				break;
			}
			case TLElementActionType.ScaleY:
			{
				TLTweenDesc<float> desc = CreateFloatDesc(tweenType, () => transform.localScale.y, v => transform.localScale = transform.localScale.SetY(v), v => transform.localScale = transform.localScale.SetY(transform.localScale.y + v), from, to, isRelative);
				description = desc;
				t = transform.DOScaleY(desc.Value, duration);
				break;
			}
			case TLElementActionType.ScaleZ:
			{
				TLTweenDesc<float> desc = CreateFloatDesc(tweenType, () => transform.localScale.z, v => transform.localScale = transform.localScale.SetZ(v), v => transform.localScale = transform.localScale.SetZ(transform.localScale.z + v), from, to, isRelative);
				description = desc;
				t = transform.DOScaleZ(desc.Value, duration);
				break;
			}
			case TLElementActionType.LocalPositionX:
			{
				TLTweenDesc<float> desc = CreateFloatDesc(tweenType, () => transform.localPosition.x, v => transform.localPosition = transform.localPosition.SetX(v), v => transform.localPosition = transform.localPosition.SetX(transform.localPosition.x + v), from, to, isRelative);
				description = desc;
				t = transform.DOLocalMoveX(desc.Value, duration);
				break;
			}
			case TLElementActionType.LocalPositionY:
			{
				TLTweenDesc<float> desc = CreateFloatDesc(tweenType, () => transform.localPosition.y, v => transform.localPosition = transform.localPosition.SetY(v), v => transform.localPosition = transform.localPosition.SetY(transform.localPosition.y + v), from, to, isRelative);
				description = desc;
				t = transform.DOLocalMoveY(desc.Value, duration);
				break;
			}
			case TLElementActionType.LocalPositionZ:
			{
				TLTweenDesc<float> desc = CreateFloatDesc(tweenType, () => transform.localPosition.z, v => transform.localPosition = transform.localPosition.SetZ(v), v => transform.localPosition = transform.localPosition.SetZ(transform.localPosition.z + v), from, to, isRelative);
				description = desc;
				t = transform.DOLocalMoveZ(desc.Value, duration);
				break;
			}
			case TLElementActionType.LocalRotationX:
			{
				TLTweenDesc<float> desc = CreateFloatDesc(tweenType, () => transform.localEulerAngles.x, v => transform.localEulerAngles = transform.localEulerAngles.SetX(v), v => transform.localEulerAngles = transform.localEulerAngles.SetX(transform.localEulerAngles.x + v), from, to, isRelative);
				description = desc;
				t = transform.DOLocalRotate(transform.localEulerAngles.SetX(desc.Value), duration);
				break;
			}
			case TLElementActionType.LocalRotationY:
			{
				TLTweenDesc<float> desc = CreateFloatDesc(tweenType, () => transform.localEulerAngles.y, v => transform.localEulerAngles = transform.localEulerAngles.SetY(v), v => transform.localEulerAngles = transform.localEulerAngles.SetY(transform.localEulerAngles.y + v), from, to, isRelative);
				description = desc;
				t = transform.DOLocalRotate(transform.localEulerAngles.SetY(desc.Value), duration);
				break;
			}
			case TLElementActionType.LocalRotationZ:
			{
				TLTweenDesc<float> desc = CreateFloatDesc(tweenType, () => transform.localEulerAngles.z, v => transform.localEulerAngles = transform.localEulerAngles.SetZ(v), v => transform.localEulerAngles = transform.localEulerAngles.SetZ(transform.localEulerAngles.z + v), from, to, isRelative);
				description = desc;
				t = transform.DOLocalRotate(transform.localEulerAngles.SetZ(desc.Value), duration);
				break;
			}
			}
			if (description != null && t != null)
			{
				Tweener tweener = t.SetTarget(target).SetEase(element.Ease).SetRelative(description.IsRelative);
				if (resetOnComplete)
				{
					tweener.OnComplete(() => description.Reset());
				}
				return tweener;
			}
			return null;
		}

		private static TLTweenDesc<float> CreateFloatDesc(TLElementTweenType tweenType, DOGetter<float> getter, DOSetter<float> setter, DOSetter<float> relativeSetter, object from, object to, bool isRelative)
		{
			return new TLTweenDesc<float>(tweenType, getter, setter, relativeSetter, from, to, isRelative);
		}

		private static Color SetAlpha(this Color color, float alpha)
		{
			return new Color(color.r, color.g, color.b, alpha);
		}

		private static Vector3 SetX(this Vector3 vector, float x)
		{
			return new Vector3(x, vector.y, vector.z);
		}

		private static Vector3 SetY(this Vector3 vector, float y)
		{
			return new Vector3(vector.x, y, vector.z);
		}

		private static Vector3 SetZ(this Vector3 vector, float z)
		{
			return new Vector3(vector.x, vector.y, z);
		}
	}
}
