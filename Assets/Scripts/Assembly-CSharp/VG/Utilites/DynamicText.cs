using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

namespace VG.Utilites
{
	[RequireComponent(typeof(Text))]
	public class DynamicText : MonoBehaviour
	{
		private int _value;

		private Text _text;

		private Vector3 _originScale;

		private Tweener _texTweener;

		private Tweener _transformTweener;

		private string _prefix;

		private string _postfix;

		public float ChangeTime = 1f;

		public Ease EaseType = Ease.OutExpo;

		public bool IsScaleChange = true;

		public float ScaleChangeTime = 0.5f;

		public float ScaleChangeValue = 1.25f;

		public int Value
		{
			get
			{
				return _value;
			}
			set
			{
				Tweener texTweener = _texTweener;
				_value = value;
				texTweener.Complete();
				DOGetter<int> getter = () => CurrentValue;
				DOSetter<int> setter = (int v) =>
				{
					CurrentValue = v;
				};
				TweenerCore<int, int, NoOptions> t = DOTween.To(getter, setter, _value, ChangeTime).SetEase(EaseType).SetUpdate(isIndependentUpdate: true);
				TweenCallback action = UpdateText;
				_texTweener = t.OnUpdate(action);
				if (IsScaleChange)
				{
					_transformTweener.Complete();
					Transform target = transform;
					float scaleChangeValue = ScaleChangeValue;
					Vector3 endValue = new Vector3(_originScale.x * scaleChangeValue, _originScale.y * scaleChangeValue, _originScale.z * scaleChangeValue);
					_transformTweener = target.DOScale(endValue, ScaleChangeTime).SetLoops(2, LoopType.Yoyo);
				}
			}
		}

		public string Prefix
		{
			get
			{
				return _prefix;
			}
			set
			{
				_prefix = value;
				UpdateText();
			}
		}

		public string Postfix
		{
			get
			{
				return _postfix;
			}
			set
			{
				_postfix = value;
				UpdateText();
			}
		}

		private Text Text
		{
			get
			{
				long bits = 0L;
				if (_text == null)
				{
					GetComponent<Text>();
					_text = __Rewind.Reference<Text>(bits);
				}
				return _text;
			}
		}

		private int CurrentValue { get; set; }

		protected void Awake()
		{
			Vector3 localScale = transform.localScale;
			int value = _value;
			_originScale = localScale;
			CurrentValue = value;
			UpdateText();
		}

		protected void OnDestroy()
		{
			_texTweener?.Kill();
			_transformTweener?.Kill();
		}

		public void Clear(int value = 0)
		{
			_value = value;
			CurrentValue = value;
			UpdateText();
		}

		private void UpdateText()
		{
			Text text = Text;
			string prefix = _prefix;
			string text2 = prefix + CurrentValue + _postfix;
			text.text = text2;
		}
	}
}
