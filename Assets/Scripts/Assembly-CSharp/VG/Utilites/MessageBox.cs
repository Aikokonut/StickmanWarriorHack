using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace VG.Utilites
{
	public class MessageBox : MonoBehaviour
	{
		private static MessageBox _instance;

		private static readonly List<MessageBoxConfig> _nestedConfigs;

		private static Action<Image> _showBackTween;

		private static Action<CanvasGroup> _showPanelTween;

		private static Action<Image> _hideBackTween;

		private static Action<CanvasGroup> _hidePanelTween;

		[SerializeField]
		private GameObject _root;

		[SerializeField]
		[Optional]
		private Image _backImage;

		[SerializeField]
		private CanvasGroup _panel;

		[SerializeField]
		[Optional]
		private Text _headerText;

		[SerializeField]
		private Text _contentText;

		[SerializeField]
		[Optional]
		private Image _image;

		[SerializeField]
		private Button _okButton;

		[SerializeField]
		private Button _cancelButton;

		[SerializeField]
		[Optional]
		private Button _additionalButton;

		[SerializeField]
		[Optional]
		private InputField _inputField;

		[SerializeField]
		private float _showTime = 0.35f;

		[SerializeField]
		private float _hideTime = 0.35f;

		private float _backAlpha;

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

		public static string OkDefaultText { get; set; }

		public static string CancelDefaultText { get; set; }

		public static string InputFieldDefaultText { get; set; }

		public static Action<Image> ShowBackTween
		{
			get
			{
				return _showBackTween;
			}
			set
			{
				_showBackTween = value;
			}
		}

		public static Action<CanvasGroup> ShowPanelTween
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

		public static Action<Image> HideBackTween
		{
			get
			{
				return _hideBackTween;
			}
			set
			{
				_hideBackTween = value;
			}
		}

		public static Action<CanvasGroup> HidePanelTween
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
			if (_backImage != null)
			{
				Image backImage = _backImage;
				_backAlpha = backImage.color.a;
			}
		}

		public static void Show(MessageBoxConfig config)
		{
			if (_instance == null)
			{
				Debug.LogWarning("MessageBox is not existing!");
				return;
			}
			if (_instance._root.activeSelf)
			{
				_nestedConfigs.Add(config);
				return;
			}
			if (config == null)
			{
				MessageBoxConfig messageBoxConfig = new MessageBoxConfig();
				config = messageBoxConfig;
			}
			_instance._root.SetActive(value: true);
			if (string.IsNullOrEmpty(OkDefaultText))
			{
				OkDefaultText = _instance._okButton.GetComponentInChildren<Text>().text;
			}
			if (string.IsNullOrEmpty(CancelDefaultText))
			{
				CancelDefaultText = _instance._cancelButton.GetComponentInChildren<Text>().text;
			}
			if (_instance._inputField != null && string.IsNullOrEmpty(InputFieldDefaultText))
			{
				InputFieldDefaultText = _instance._inputField.placeholder.GetComponent<Text>().text;
			}
			if (_instance._headerText != null)
			{
				Text headerText = _instance._headerText;
				headerText.text = config.Header;
			}
			Text contentText = _instance._contentText;
			contentText.text = config.Text;
			if (_instance._image != null)
			{
				GameObject gameObject = _instance._image.gameObject;
				gameObject.SetActive(config.Image != null);
				_instance._image.sprite = config.Image;
			}
			_instance._cancelButton.gameObject.SetActive(config.HasCancel);
			_instance._okButton.GetComponentInChildren<Text>().text = string.IsNullOrEmpty(config.OkName) ? OkDefaultText : config.OkName;
			_instance._cancelButton.GetComponentInChildren<Text>().text = string.IsNullOrEmpty(config.CancelName) ? CancelDefaultText : config.CancelName;
			Button.ButtonClickedEvent onClick = _instance._okButton.onClick;
			UnityAction call = () =>
			{
				DoHide();
				MessageBoxConfig messageBoxConfig3 = config;
				Action onOkAction = messageBoxConfig3.OnOkAction;
				MessageBoxConfig messageBoxConfig4;
				if (onOkAction != null)
				{
					onOkAction();
					messageBoxConfig4 = config;
				}
				else
				{
					messageBoxConfig4 = messageBoxConfig3;
				}
				Action onHideAction = messageBoxConfig4.OnHideAction;
				MessageBoxConfig messageBoxConfig5;
				if (onHideAction != null)
				{
					onHideAction();
					messageBoxConfig5 = config;
				}
				else
				{
					messageBoxConfig5 = messageBoxConfig4;
				}
				if (messageBoxConfig5.OnOkInputAction != null)
				{
					if (_instance._inputField != null)
					{
						Action<string> onOkInputAction = config.OnOkInputAction;
						onOkInputAction(_instance._inputField.text);
					}
					else
					{
						Debug.LogWarning("MessageBox input field is null");
					}
				}
				if (config.OnHideInputAction != null)
				{
					if (_instance._inputField != null)
					{
						Action<string> onHideInputAction = config.OnHideInputAction;
						InputField inputField = _instance._inputField;
						onHideInputAction(inputField.text);
					}
					else
					{
						Debug.LogWarning("MessageBox input field is null");
					}
				}
			};
			onClick.AddListener(call);
			Button.ButtonClickedEvent onClick2 = _instance._cancelButton.onClick;
			UnityAction call2 = () =>
			{
				DoHide();
				MessageBoxConfig messageBoxConfig3 = config;
				Action onCancelAction = messageBoxConfig3.OnCancelAction;
				MessageBoxConfig messageBoxConfig4;
				if (onCancelAction != null)
				{
					onCancelAction();
					messageBoxConfig4 = config;
				}
				else
				{
					messageBoxConfig4 = messageBoxConfig3;
				}
				Action onHideAction = messageBoxConfig4.OnHideAction;
				MessageBoxConfig messageBoxConfig5;
				if (onHideAction != null)
				{
					onHideAction();
					messageBoxConfig5 = config;
				}
				else
				{
					messageBoxConfig5 = messageBoxConfig4;
				}
				if (messageBoxConfig5.OnCancelInputAction != null)
				{
					if (_instance._inputField != null)
					{
						Action<string> onCancelInputAction = config.OnCancelInputAction;
						onCancelInputAction(_instance._inputField.text);
					}
					else
					{
						Debug.LogWarning("MessageBox input field is null");
					}
				}
				if (config.OnHideInputAction != null)
				{
					if (_instance._inputField != null)
					{
						Action<string> onHideInputAction = config.OnHideInputAction;
						InputField inputField = _instance._inputField;
						onHideInputAction(inputField.text);
					}
					else
					{
						Debug.LogWarning("MessageBox input field is null");
					}
				}
			};
			onClick2.AddListener(call2);
			if (_instance._additionalButton != null)
			{
				_instance._additionalButton.gameObject.SetActive(config.HasAdditional);
				if (config.HasAdditional)
				{
					_instance._additionalButton.GetComponentInChildren<Text>().text = config.AdditionalName;
					Button.ButtonClickedEvent onClick3 = _instance._additionalButton.onClick;
					UnityAction call3 = () =>
					{
						DoHide();
						MessageBoxConfig messageBoxConfig3 = config;
						Action onAdditionalAction = messageBoxConfig3.OnAdditionalAction;
						MessageBoxConfig messageBoxConfig4;
						if (onAdditionalAction != null)
						{
							onAdditionalAction();
							messageBoxConfig4 = config;
						}
						else
						{
							messageBoxConfig4 = messageBoxConfig3;
						}
						Action onHideAction = messageBoxConfig4.OnHideAction;
						MessageBoxConfig messageBoxConfig5;
						if (onHideAction != null)
						{
							onHideAction();
							messageBoxConfig5 = config;
						}
						else
						{
							messageBoxConfig5 = messageBoxConfig4;
						}
						if (messageBoxConfig5.OnAdditionalInputAction != null)
						{
							if (_instance._inputField != null)
							{
								Action<string> onAdditionalInputAction = config.OnAdditionalInputAction;
								onAdditionalInputAction(_instance._inputField.text);
							}
							else
							{
								Debug.LogWarning("MessageBox input field is null");
							}
						}
						if (config.OnHideInputAction != null)
						{
							if (_instance._inputField != null)
							{
								Action<string> onHideInputAction = config.OnHideInputAction;
								InputField inputField = _instance._inputField;
								onHideInputAction(inputField.text);
							}
							else
							{
								Debug.LogWarning("MessageBox input field is null");
							}
						}
					};
					onClick3.AddListener(call3);
				}
			}
			else if (config.HasAdditional)
			{
				Debug.LogWarning("MessageBox additional button is null");
			}
			if (_instance._inputField != null)
			{
				_instance._inputField.text = string.Empty;
				_instance._inputField.gameObject.SetActive(config.HasInput);
				if (config.HasInput)
				{
					_instance._inputField.placeholder.GetComponent<Text>().text = string.IsNullOrEmpty(config.DefaultInputText) ? InputFieldDefaultText : config.DefaultInputText;
				}
			}
			else if (config.HasInput)
			{
				Debug.LogWarning("MessageBox input field is null");
			}
			if (_instance._backImage != null)
			{
				_showBackTween?.Invoke(_instance._backImage);
			}
			_showPanelTween?.Invoke(_instance._panel);
		}

		public static void Show(string header, string text, bool hasCancel = false, Action onOkAction = null)
		{
			MessageBoxConfig messageBoxConfig = new MessageBoxConfig();
			messageBoxConfig.SetHeader(header).SetText(text);
			if (hasCancel)
			{
				messageBoxConfig.SetCancel();
			}
			Show(messageBoxConfig.SetOk(onOkAction));
		}

		public static void Show(string text, bool hasCancel = false, Action onOkAction = null)
		{
			Show(string.Empty, text, hasCancel, onOkAction);
		}

		public static void Hide()
		{
			_nestedConfigs.Clear();
			DoHide();
		}

		private static void DoHide()
		{
			if (_instance == null || !_instance._root.activeSelf)
			{
				return;
			}
			MessageBox instance = _instance;
			if (!instance._isHiding)
			{
				Button okButton = instance._okButton;
				instance._isHiding = true;
				okButton.onClick.RemoveAllListeners();
				_instance._cancelButton.onClick.RemoveAllListeners();
				if (_instance._additionalButton != null)
				{
					_instance._additionalButton.onClick.RemoveAllListeners();
				}
				if (_instance._backImage != null)
				{
					_hideBackTween?.Invoke(_instance._backImage);
				}
				_hidePanelTween?.Invoke(_instance._panel);
				if (_hideBackTween != null || _hidePanelTween != null)
				{
					MessageBox instance2 = _instance;
					float hideTime = HideTime;
					Action action = Action;
					instance2.DelayRealtime(hideTime, action);
				}
				else
				{
					Action();
				}
			}
			static void Action()
			{
				_instance._root.SetActive(value: false);
				List<MessageBoxConfig> nestedConfigs = _nestedConfigs;
				_instance._isHiding = false;
				if (nestedConfigs.Count != 0)
				{
					MessageBoxConfig nested = nestedConfigs[0];
					_nestedConfigs.RemoveAt(0);
					Show(nested);
				}
			}
		}

		static MessageBox()
		{
			List<MessageBoxConfig> nestedConfigs = new List<MessageBoxConfig>();
			_nestedConfigs = nestedConfigs;
			Action<Image> showBackTween = (Image image) =>
			{
				image.SetColorA(0f);
				MessageBox instance = _instance;
				Func<float> getter = () =>
				{
					Image image3 = image;
					return image3.color.a;
				};
				Image image2 = image;
				Action<float> setter = image2.SetColorA;
				float backAlpha = _instance._backAlpha;
				instance.Tween(getter, setter, backAlpha, ShowTime);
			};
			_showBackTween = showBackTween;
			Action<CanvasGroup> showPanelTween = (CanvasGroup group) =>
			{
				group.alpha = 0f;
				MessageBox instance = _instance;
				Func<float> getter = () => group.alpha;
				Action<float> setter = (float a) =>
				{
					group.alpha = a;
				};
				instance.Tween(getter, setter, 1f, ShowTime);
			};
			_showPanelTween = showPanelTween;
			Action<Image> hideBackTween = (Image image) =>
			{
				MessageBox instance = _instance;
				Func<float> getter = () =>
				{
					Image image3 = image;
					return image3.color.a;
				};
				Image image2 = image;
				Action<float> setter = image2.SetColorA;
				instance.Tween(getter, setter, 0f, HideTime);
			};
			_hideBackTween = hideBackTween;
			Action<CanvasGroup> hidePanelTween = (CanvasGroup group) =>
			{
				MessageBox instance = _instance;
				Func<float> getter = () => group.alpha;
				Action<float> setter = (float a) =>
				{
					group.alpha = a;
				};
				instance.Tween(getter, setter, 0f, HideTime);
			};
			_hidePanelTween = hidePanelTween;
		}
	}
}
