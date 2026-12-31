using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;

namespace VG.Utilites
{
	[Serializable]
	public class TLElement
	{
		[SerializeField]
		public bool _foldout = true;

		[SerializeField]
		public string _name = "New element";

		[SerializeField]
		public bool _isGeneric = true;

		[SerializeField]
		public TLElementActionType _actionType;

		[SerializeField]
		public TLElementTweenType _tweenType = TLElementTweenType.To;

		[SerializeField]
		public float _fromFloat;

		[SerializeField]
		public Vector3 _fromVector;

		[SerializeField]
		public Color _fromColor = new Color(1f, 1f, 1f);

		[SerializeField]
		public float _toFloat;

		[SerializeField]
		public Vector3 _toVector;

		[SerializeField]
		public Color _toColor = new Color(1f, 1f, 1f);

		[SerializeField]
		public float _time = 0.5f;

		[SerializeField]
		public bool _useRandomTime;

		[SerializeField]
		public float _minTime = 0.5f;

		[SerializeField]
		public float _maxTime = 1f;

		[SerializeField]
		public Ease _ease = Ease.Linear;

		[SerializeField]
		public bool _isRelative;

		[SerializeField]
		private bool _resetOnComplete;

		public string Name => _name;

		public bool IsGeneric => _isGeneric;

		public TLElementActionType ActionType => _actionType;

		public TLElementTweenType TweenType => _tweenType;

		public object From
		{
			get
			{
				long num = (long)_actionType * 1374389535L;
				switch ((int)(num >> 37) + (int)((ulong)num >> 63))
				{
					case 0:
						{
							Vector3 fromVector = _fromVector;
							return fromVector;
						}
					case 1:
						{
							float fromFloat = _fromFloat;
							return fromFloat;
						}
					case 2:
						{
							Color fromColor = _fromColor;
							return fromColor;
						}
					default:
						return null;
				}
			}
		}

		public object To
		{
			get
			{
				long num = (long)_actionType * 1374389535L;
				switch ((int)(num >> 37) + (int)((ulong)num >> 63))
				{
					case 0:
						{
							Vector3 toVector = _toVector;
							return toVector;
						}
					case 1:
						{
							float toFloat = _toFloat;
							return toFloat;
						}
					case 2:
						{
							Color toColor = _toColor;
							return toColor;
						}
					default:
						return null;
				}
			}
		}

		public Ease Ease => _ease;

		public bool IsRelative => _isRelative;

		public bool ResetOnComplete => _resetOnComplete;

		public TLElement()
		{
		}

		public TLElement(TLElementActionType actionType, TLElementTweenType tweenType, object from, object to, float time, Ease ease, bool isRelative, bool resetOnComplete)
		{
			_isGeneric = false;
			_actionType = actionType;
			_tweenType = tweenType;
			switch ((int)actionType / 100)
			{
				case 0:
					_fromVector = from is Vector3 fromVector ? fromVector : Vector3.zero;
					_toVector = to is Vector3 toVector ? toVector : Vector3.zero;
					break;
				case 1:
					_fromFloat = from is float fromFloat ? fromFloat : 0f;
					_toFloat = to is float toFloat ? toFloat : 0f;
					break;
				case 2:
					_fromColor = from is Color fromColor ? fromColor : Color.white;
					_toColor = to is Color toColor ? toColor : Color.white;
					break;
			}
			_time = time;
			_ease = ease;
			_isRelative = isRelative;
			_resetOnComplete = resetOnComplete;
		}

		public float GetTime()
		{
			if (_useRandomTime)
			{
				return UnityEngine.Random.Range(_minTime, _maxTime);
			}
			return _time;
		}
	}
}
