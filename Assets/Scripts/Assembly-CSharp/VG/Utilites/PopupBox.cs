using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace VG.Utilites
{
	public class PopupBox : MonoBehaviour
	{
		private static PopupBox _instance;

		private static readonly List<PopupBoxConfig> _nestedConfigs;

		private static Func<CanvasGroup, Tweener> _showPanelTween;

		private static Func<CanvasGroup, Tweener> _hidePanelTween;

		[SerializeField]
		private GameObject _root;

		[SerializeField]
		private CanvasGroup _panel;

		[SerializeField]
		private Text _text;

		[SerializeField]
		[Optional]
		private Image _image;

		[SerializeField]
		private Button _okButton;

		[SerializeField]
		private Button _cancelButton;

		[SerializeField]
		private float _duration = 3f;

		[SerializeField]
		private float _showTime = 0.35f;

		[SerializeField]
		private float _hideTime = 0.35f;

		private float? _posY;

		private bool _isHiding;

		public static float ShowTime
		{
			get
			{
				if (_instance != null)
				{
					return _instance._showTime;
				}
				return 0f;
			}
			set
			{
				if (_instance != null)
				{
					_instance._showTime = value;
				}
			}
		}

		public static float HideTime
		{
			get
			{
				if (_instance != null)
				{
					return _instance._hideTime;
				}
				return 0f;
			}
			set
			{
				if (_instance != null)
				{
					_instance._hideTime = value;
				}
			}
		}

		public static bool IsVisible
		{
			get
			{
				if (_instance != null)
				{
					return _instance._root.activeSelf;
				}
				return false;
			}
		}

		public static Func<CanvasGroup, Tweener> ShowPanelTween
		{
			get
			{
				return _showPanelTween;
			}
			set
			{
				_showPanelTween = value;
			}
		}

		public static Func<CanvasGroup, Tweener> HidePanelTween
		{
			get
			{
				return _hidePanelTween;
			}
			set
			{
				_hidePanelTween = value;
			}
		}

		private void Awake()
		{
			if (_instance != null)
			{
				UnityEngine.Object.Destroy(gameObject);
				return;
			}
			_instance = this;
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			_root.SetActive(value: false);
		}

		public static void Show(PopupBoxConfig config)
		{
			if (_instance == null)
			{
				Type typeFromHandle = typeof(PopupBox);
				Debug.LogWarning(typeFromHandle.Name + " is not existing!");
				return;
			}
			if (_instance._root.activeSelf)
			{
				_nestedConfigs.Add(config);
				return;
			}
			PopupBoxConfig popupBoxConfig = config;
			PopupBoxConfig popupBoxConfig3;
			if (popupBoxConfig == null)
			{
				PopupBoxConfig popupBoxConfig2 = new PopupBoxConfig();
				popupBoxConfig3 = popupBoxConfig2;
			}
			else
			{
				popupBoxConfig3 = popupBoxConfig;
			}
			config = popupBoxConfig3;
			_instance._root.SetActive(value: true);
			Text text = _instance._text;
			text.text = config.Text;
			if (_instance._image != null)
			{
				GameObject gameObject = _instance._image.gameObject;
				gameObject.SetActive(config.Image != null);
				_instance._image.sprite = config.Image;
			}
			_instance._okButton.gameObject.SetActive(config.OnOkAction != null);
			_instance._cancelButton.gameObject.SetActive(config.OnCancelAction != null);
			Button.ButtonClickedEvent onClick = _instance._okButton.onClick;
			UnityAction call = () =>
			{
				Hide();
				PopupBoxConfig popupBoxConfig4 = config;
				Action onOkAction = popupBoxConfig4.OnOkAction;
				PopupBoxConfig popupBoxConfig5;
				if (onOkAction != null)
				{
					onOkAction();
					popupBoxConfig5 = config;
				}
				else
				{
					popupBoxConfig5 = popupBoxConfig4;
				}
				popupBoxConfig5.OnHideAction?.Invoke();
			};
			onClick.AddListener(call);
			Button.ButtonClickedEvent onClick2 = _instance._cancelButton.onClick;
			UnityAction call2 = () =>
			{
				Hide();
				PopupBoxConfig popupBoxConfig4 = config;
				Action onCancelAction = popupBoxConfig4.OnCancelAction;
				PopupBoxConfig popupBoxConfig5;
				if (onCancelAction != null)
				{
					onCancelAction();
					popupBoxConfig5 = config;
				}
				else
				{
					popupBoxConfig5 = popupBoxConfig4;
				}
				popupBoxConfig5.OnHideAction?.Invoke();
			};
			onClick2.AddListener(call2);
			_showPanelTween?.Invoke(_instance._panel);
			PopupBox instance = _instance;
			float duration = instance._duration;
			Action action = Hide;
			instance.DelayRealtime(duration, action);
		}

		public static void Show(string text, Action onOkAction = null, Action onCancelAction = null)
		{
			PopupBoxConfig popupBoxConfig = new PopupBoxConfig();
			popupBoxConfig.SetText(text);
			if (onOkAction != null)
			{
				popupBoxConfig.SetOk(onOkAction);
			}
			if (onCancelAction != null)
			{
				popupBoxConfig.SetCancel(onCancelAction);
			}
			Show(popupBoxConfig);
		}

		private static void Hide()
		{
			if (_instance == null || !_instance._root.activeSelf)
			{
				return;
			}
			PopupBox instance = _instance;
			if (instance._isHiding)
			{
				return;
			}
			instance._isHiding = true;
			instance.StopAllCoroutines();
			_instance._okButton.onClick.RemoveAllListeners();
			_instance._cancelButton.onClick.RemoveAllListeners();
			TweenCallback tweenCallback = () =>
			{
				_instance._root.SetActive(value: false);
				List<PopupBoxConfig> nestedConfigs = _nestedConfigs;
				_instance._isHiding = false;
				if (nestedConfigs.Count != 0)
				{
					PopupBoxConfig nested = nestedConfigs[0];
					_nestedConfigs.RemoveAt(0);
					Show(nested);
				}
			};
			Func<CanvasGroup, Tweener> hidePanelTween = _hidePanelTween;
			if (hidePanelTween != null)
			{
				hidePanelTween(_instance._panel).OnComplete(tweenCallback);
			}
			else
			{
				tweenCallback();
			}
		}

		static PopupBox()
		{
			List<PopupBoxConfig> nestedConfigs = new List<PopupBoxConfig>();
			_nestedConfigs = nestedConfigs;
			Func<CanvasGroup, Tweener> showPanelTween = (CanvasGroup group) =>
			{
				Vector3 localPosition2 = group.transform.localPosition;
				if (!_instance._posY.HasValue)
				{
					_instance._posY = localPosition2.y;
				}
				Vector3 localPosition = localPosition2;
				localPosition.y = _instance._posY.Value + 256f;
				group.transform.localPosition = localPosition;
				return group.transform.DOLocalMoveY(_instance._posY.Value, ShowTime).SetEase(Ease.OutCubic).SetUpdate(isIndependentUpdate: true);
			};
			_showPanelTween = showPanelTween;
			Func<CanvasGroup, Tweener> hidePanelTween = (CanvasGroup group) =>
			{
				float posY = _instance._posY.HasValue ? _instance._posY.Value : group.transform.localPosition.y;
				return group.transform.DOLocalMoveY(posY + 256f, HideTime).SetEase(Ease.InCubic).SetUpdate(isIndependentUpdate: true);
			};
			_hidePanelTween = hidePanelTween;
		}
	}
}
