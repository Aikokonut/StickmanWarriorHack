using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace VG.Utilites
{
	[AddComponentMenu("")]
	public class Console : MonoBehaviour
	{
		public enum Corner
		{
			UpperLeft,
			UpperRight,
			LowerLeft,
			LowerRight
		}

		private struct LogItem
		{
			private readonly string _time;

			public Text Text { get; private set; }

			public LogType Type { get; private set; }

			public string Message { get; private set; }

			public string StackTrace { get; private set; }

			public LogItem(Text text, LogType type, string message, string stack)
			{
				_time = null;
				Text = null;
				Type = LogType.Error;
				Message = null;
				StackTrace = null;
				Text = text;
				Type = type;
				Message = message;
				StackTrace = stack.TrimEnd('\n');
				_time = DateTime.Now.ToString("HH:mm:ss ");
			}

			public void Update(bool isActive)
			{
				if (isActive)
				{
					if (!Text.gameObject.activeSelf)
					{
						Text.gameObject.SetActive(true);
					}
				}
				else if (Text.gameObject.activeSelf)
				{
					Text.gameObject.SetActive(false);
				}
				if (!Text.gameObject.activeSelf)
				{
					return;
				}
				string text5 = IsShowTime ? _time + ": " + Message : Message;
				string text3;
				if (IsShowStackTrace)
				{
					int size = Mathf.RoundToInt((float)FontSize * 0.75f);
					text3 = text5 + "\n<size=" + size + ">" + StackTrace + "</size>";
				}
				else
				{
					text3 = text5;
				}
				string text6;
				switch (Type)
				{
					default:
						return;
					case LogType.Assert:
						text6 = "<color=orange>";
						break;
					case LogType.Error:
					case LogType.Exception:
						text6 = "<color=red>";
						break;
					case LogType.Warning:
						text6 = "<color=yellow>";
						break;
					case LogType.Log:
						text6 = "<color=white>";
						break;
				}
				Text.text = text6 + text3 + "</color>";
			}
		}

		private struct ActionGroup
		{
			public Text Text { get; private set; }

			public Dictionary<string, ActionItem> Items { get; private set; }

			public Color Color { get; private set; }

			public ActionGroup(string name, Text text)
			{
				Text = null;
				Items = null;
				Color = default;
				Text = text;
				Text.text = name.ToUpper();
				Items = new Dictionary<string, ActionItem>();
				UnityEngine.Random.State state = UnityEngine.Random.state;
				UnityEngine.Random.InitState(name.GetHashCode());
				int num = UnityEngine.Random.Range(0, 6);
				int num2 = UnityEngine.Random.Range(0, 6);
				int num3 = UnityEngine.Random.Range(0, 6);
				Color = new Color((float)num * 0.04f + 0.7f, (float)num2 * 0.04f + 0.7f, (float)num3 * 0.04f + 0.7f, 2f);
				UnityEngine.Random.state = state;
			}
		}

		private struct ActionItem
		{
			public readonly Toggle _toggle;

			public GameObject GameObject { get; private set; }

			public bool IsOn
			{
				get
				{
					if (_toggle != null)
					{
						return !_toggle.isOn;
					}
					return false;
				}
			}

			public ActionItem(Button button)
			{
				GameObject = null;
				_toggle = null;
				GameObject = button.gameObject;
			}

			public ActionItem(Toggle toggle)
			{
				GameObject = null;
				_toggle = toggle;
				GameObject = _toggle.gameObject;
			}

			public void SetOn(bool isOn)
			{
				_toggle.isOn = !isOn;
			}
		}

		[SerializeField]
		private bool _dontDestroyOnLoad = true;

		[SerializeField]
		private KeyCode _activate = KeyCode.Menu;

		[SerializeField]
		private KeyCode _clear = KeyCode.Escape;

		[HideInInspector]
		[SerializeField]
		private Button _label;

		[HideInInspector]
		[SerializeField]
		private Text _labelText;

		[HideInInspector]
		[SerializeField]
		private GameObject _panel;

		[HideInInspector]
		[SerializeField]
		private GameObject _logsPanel;

		[HideInInspector]
		[SerializeField]
		private Text _logElement;

		[HideInInspector]
		[SerializeField]
		private GameObject _actionsPanel;

		[HideInInspector]
		[SerializeField]
		private Text _actionGroupElement;

		[HideInInspector]
		[SerializeField]
		private Button _actionElement;

		[HideInInspector]
		[SerializeField]
		private Toggle _actionToggleElement;

		[HideInInspector]
		[SerializeField]
		private Button _hideButton;

		[HideInInspector]
		[SerializeField]
		private Button _clearButton;

		[HideInInspector]
		[SerializeField]
		private Toggle _fpsToggle;

		[HideInInspector]
		[SerializeField]
		private Button _decreaseSizeButton;

		[HideInInspector]
		[SerializeField]
		private Button _increaseSizeButton;

		[HideInInspector]
		[SerializeField]
		private Button _labelCornerButton;

		[HideInInspector]
		[SerializeField]
		private Toggle _timeToggle;

		[HideInInspector]
		[SerializeField]
		private Toggle _stackTraceToggle;

		[HideInInspector]
		[SerializeField]
		private Toggle _errorsToggle;

		[HideInInspector]
		[SerializeField]
		private Toggle _assertsToggle;

		[HideInInspector]
		[SerializeField]
		private Toggle _warningsToggle;

		[HideInInspector]
		[SerializeField]
		private Toggle _logsToggle;

		[HideInInspector]
		[SerializeField]
		private Toggle _actionsToggle;

		private static Console _instance;

		private bool _showFps;

		private int _fontSize;

		private Corner _labelCorner;

		private bool _showTime;

		private bool _showStackTrace;

		private bool _showErrors;

		private bool _showAsserts;

		private bool _showWarnings;

		private bool _showLogs;

		private readonly List<LogItem> _logs = new List<LogItem>();

		private readonly List<LogItem> _tempLogs = new List<LogItem>();

		private readonly Dictionary<LogType, int> _counts = new Dictionary<LogType, int>();

		private readonly Dictionary<string, ActionGroup> _actions = new Dictionary<string, ActionGroup>();

		private int _sizeStep = 6;

		private int _fps;

		private int _fpsFrames;

		private float _fpsTime;

		private Coroutine _fpsCoroutine;

		private readonly Color _colorRed = new Color(1f, 0f, 0f);

		private readonly Color _colorOrange = new Color(1f, 0.6f, 0f);

		private readonly Color _colorGreen = new Color(0f, 1f, 0f);

		public static bool IsExisting => _instance != null;

		public static bool IsActive
		{
			get
			{
				if (IsExisting)
				{
					return _instance._panel.gameObject.activeSelf;
				}
				return false;
			}
		}

		public static bool IsShowFps
		{
			get
			{
				if (IsExisting)
				{
					return _instance._showFps;
				}
				return false;
			}
			set
			{
				if (IsExisting)
				{
					Console instance = _instance;
					if (instance._showFps != value)
					{
						instance._showFps = value;
						instance.UpdateFps();
					}
				}
			}
		}

		public static int FontSize
		{
			get
			{
				if (IsExisting)
				{
					return _instance._fontSize;
				}
				return 0;
			}
			set
			{
				if (IsExisting)
				{
					Console instance = _instance;
					if (instance._fontSize != value)
					{
						instance._fontSize = value;
						instance.UpdateFontSize();
					}
				}
			}
		}

		public static Corner LabelCorner
		{
			get
			{
				if (IsExisting)
				{
					return _instance._labelCorner;
				}
				return Corner.UpperLeft;
			}
			set
			{
				if (IsExisting)
				{
					Console instance = _instance;
					if (instance._labelCorner != value)
					{
						instance._labelCorner = value;
						instance.UpdateLabelCorner();
					}
				}
			}
		}

		public static bool IsShowTime
		{
			get
			{
				if (IsExisting)
				{
					return _instance._showTime;
				}
				return false;
			}
			set
			{
				if (IsExisting)
				{
					Console instance = _instance;
					if (instance._showTime != value)
					{
						instance._showTime = value;
						instance.UpdateLogOptions();
					}
				}
			}
		}

		public static bool IsShowStackTrace
		{
			get
			{
				if (IsExisting)
				{
					return _instance._showStackTrace;
				}
				return false;
			}
			set
			{
				if (IsExisting)
				{
					Console instance = _instance;
					if (instance._showStackTrace != value)
					{
						instance._showStackTrace = value;
						instance.UpdateLogOptions();
					}
				}
			}
		}

		public static bool IsShowErrors
		{
			get
			{
				if (IsExisting)
				{
					return _instance._showErrors;
				}
				return false;
			}
			set
			{
				if (IsExisting)
				{
					Console instance = _instance;
					if (instance._showErrors != value)
					{
						instance._showErrors = value;
						instance.UpdateLogOptions();
					}
				}
			}
		}

		public static bool IsShowAsserts
		{
			get
			{
				if (IsExisting)
				{
					return _instance._showAsserts;
				}
				return false;
			}
			set
			{
				if (IsExisting)
				{
					Console instance = _instance;
					if (instance._showAsserts != value)
					{
						instance._showAsserts = value;
						instance.UpdateLogOptions();
					}
				}
			}
		}

		public static bool IsShowWarnings
		{
			get
			{
				if (IsExisting)
				{
					return _instance._showWarnings;
				}
				return false;
			}
			set
			{
				if (IsExisting)
				{
					Console instance = _instance;
					if (instance._showWarnings != value)
					{
						instance._showWarnings = value;
						instance.UpdateLogOptions();
					}
				}
			}
		}

		public static bool IsShowLogs
		{
			get
			{
				if (IsExisting)
				{
					return _instance._showLogs;
				}
				return false;
			}
			set
			{
				if (IsExisting)
				{
					Console instance = _instance;
					if (instance._showLogs != value)
					{
						instance._showLogs = value;
						instance.UpdateLogOptions();
					}
				}
			}
		}

		public static void SetVisible(bool isVisible)
		{
			if (IsExisting)
			{
				_instance._label.gameObject.SetActive(!isVisible);
				_instance._panel.gameObject.SetActive(isVisible);
			}
			else
			{
				Type typeFromHandle = typeof(Console);
				Debug.LogWarning(typeFromHandle.Name + ": is not existing!");
			}
		}

		public static void ClearLogs()
		{
			if (IsExisting)
			{
				_instance.Clear();
				return;
			}
			Type typeFromHandle = typeof(Console);
			Debug.LogWarning(typeFromHandle.Name + ": is not existing!");
		}

		public static void SetActionsVisible(bool isVisible)
		{
			if (IsExisting)
			{
				_instance._actionsToggle.isOn = isVisible;
				return;
			}
			Type typeFromHandle = typeof(Console);
			Debug.LogWarning(typeFromHandle.Name + ": is not existing!");
		}

		public static void AddAction(string name, Action action)
		{
			if (IsExisting)
			{
				_instance.DoAddAction(null, name, action, null);
				return;
			}
			Type typeFromHandle = typeof(Console);
			Debug.LogWarning(typeFromHandle.Name + ": is not existing!");
		}

		public static void AddAction(string groupName, string name, Action action)
		{
			if (IsExisting)
			{
				_instance.DoAddAction(groupName, name, action, null);
				return;
			}
			Type typeFromHandle = typeof(Console);
			Debug.LogWarning(typeFromHandle.Name + ": is not existing!");
		}

		public static void AddAction(string name, Action<bool> action)
		{
			if (IsExisting)
			{
				_instance.DoAddAction(null, name, null, action);
				return;
			}
			Type typeFromHandle = typeof(Console);
			Debug.LogWarning(typeFromHandle.Name + ": is not existing!");
		}

		public static void AddAction(string groupName, string name, Action<bool> action)
		{
			if (IsExisting)
			{
				_instance.DoAddAction(groupName, name, null, action);
				return;
			}
			Type typeFromHandle = typeof(Console);
			Debug.LogWarning(typeFromHandle.Name + ": is not existing!");
		}

		public static void RemoveAction(string name)
		{
			if (IsExisting)
			{
				_instance.DoRemoveAction(null, name);
			}
		}

		public static void RemoveAction(string groupName, string name)
		{
			if (IsExisting)
			{
				_instance.DoRemoveAction(groupName, name);
			}
		}

		public static void RemoveAllActions(string groupName = null)
		{
			if (IsExisting)
			{
				_instance.DoRemoveAllActions(groupName);
			}
		}

		public static bool IsActionOn(string name)
		{
			if (IsExisting)
			{
				return _instance.DoGetActionOn(null, name);
			}
			Type typeFromHandle = typeof(Console);
			Debug.LogWarning(typeFromHandle.Name + ": is not existing!");
			return false;
		}

		public static bool IsActionOn(string groupName, string name)
		{
			if (IsExisting)
			{
				return _instance.DoGetActionOn(groupName, name);
			}
			Type typeFromHandle = typeof(Console);
			Debug.LogWarning(typeFromHandle.Name + ": is not existing!");
			return false;
		}

		public static void SetActionOn(string name, bool isOn)
		{
			if (IsExisting)
			{
				_instance.DoSetActionOn(null, name, isOn);
				return;
			}
			Type typeFromHandle = typeof(Console);
			Debug.LogWarning(typeFromHandle.Name + ": is not existing!");
		}

		public static void SetActionOn(string groupName, string name, bool isOn)
		{
			if (IsExisting)
			{
				_instance.DoSetActionOn(groupName, name, isOn);
				return;
			}
			Type typeFromHandle = typeof(Console);
			Debug.LogWarning(typeFromHandle.Name + ": is not existing!");
		}

		private void Awake()
		{
			if (_instance != null)
			{
				UnityEngine.Object.Destroy(gameObject);
				return;
			}
			_instance = this;
			if (_dontDestroyOnLoad)
			{
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
			_label.gameObject.SetActive(value: true);
			_panel.gameObject.SetActive(value: false);
			_logElement.gameObject.SetActive(value: false);
			_actionGroupElement.gameObject.SetActive(value: false);
			_actionElement.gameObject.SetActive(value: false);
			_actionToggleElement.gameObject.SetActive(value: false);
			_label.onClick.AddListener(() =>
			{
				SetVisible(isVisible: true);
			});
			_hideButton.onClick.AddListener(() =>
			{
				SetVisible(isVisible: false);
			});
			_clearButton.onClick.AddListener(Clear);
			_fpsToggle.onValueChanged.AddListener((bool isOn) =>
			{
				IsShowFps = !isOn;
			});
			_decreaseSizeButton.onClick.AddListener(() =>
			{
				_fontSize -= _sizeStep;
				UpdateFontSize();
			});
			_increaseSizeButton.onClick.AddListener(() =>
			{
				_fontSize = _sizeStep + _fontSize;
				UpdateFontSize();
			});
			_labelCornerButton.onClick.AddListener(() =>
			{
				Corner labelCorner = _labelCorner;
				_labelCorner = ((Enum.GetValues(typeof(Corner)).Length > (int)(labelCorner + 1)) ? (labelCorner + 1) : Corner.UpperLeft);
				UpdateLabelCorner();
			});
			_timeToggle.onValueChanged.AddListener((bool isOn) =>
			{
				IsShowTime = !isOn;
			});
			_stackTraceToggle.onValueChanged.AddListener((bool isOn) =>
			{
				IsShowStackTrace = !isOn;
			});
			_errorsToggle.onValueChanged.AddListener((bool isOn) =>
			{
				IsShowErrors = !isOn;
			});
			_assertsToggle.onValueChanged.AddListener((bool isOn) =>
			{
				IsShowAsserts = !isOn;
			});
			_warningsToggle.onValueChanged.AddListener((bool isOn) =>
			{
				IsShowWarnings = !isOn;
			});
			_logsToggle.onValueChanged.AddListener((bool isOn) =>
			{
				IsShowLogs = !isOn;
			});
			_actionsToggle.onValueChanged.AddListener((bool isOn) =>
			{
				_logsPanel.gameObject.SetActive(!isOn);
				_actionsPanel.gameObject.SetActive(isOn);
			});
			SetActionsVisible(isVisible: false);
			LogType[] array = Enum.GetValues(typeof(LogType)) as LogType[];
			for (int i = 0; i < array.Length; i++)
			{
				_counts.Add(array[i], 0);
			}
			_showFps = PlayerPrefs.GetInt("Console: ShowFps", 1) == 1;
			_fontSize = PlayerPrefs.GetInt("Console: FontSize", 36);
			_labelCorner = (Corner)PlayerPrefs.GetInt("Console: LabelCorner", 0);
			_showTime = PlayerPrefs.GetInt("Console: ShowTime", 0) == 1;
			_showStackTrace = PlayerPrefs.GetInt("Console: ShowStackTrace", 0) == 1;
			_showErrors = PlayerPrefs.GetInt("Console: Errors", 1) == 1;
			_showAsserts = PlayerPrefs.GetInt("Console: ShowAsserts", 1) == 1;
			_showWarnings = PlayerPrefs.GetInt("Console: ShowWarnings", 1) == 1;
			_showLogs = PlayerPrefs.GetInt("Console: ShowLogs", 1) == 1;
			UpdateFps();
			UpdateFontSize();
			UpdateLabelCorner();
			UpdateLogOptions();
		}

		private void OnEnable()
		{
			Application.LogCallback value = HandleLog;
			Application.logMessageReceivedThreaded += value;
		}

		private void OnDisable()
		{
			Application.LogCallback value = HandleLog;
			Application.logMessageReceivedThreaded -= value;
		}

		private void Update()
		{
			if (Input.GetKeyDown(_activate))
			{
				SetVisible(!IsActive);
			}
			if (IsActive && Input.GetKeyDown(_clear))
			{
				Clear();
			}
			lock (_tempLogs)
			{
				if (_tempLogs.Count != 0)
				{
					foreach (LogItem tempLog in _tempLogs)
					{
						Text text2 = UnityEngine.Object.Instantiate(_logElement, _logElement.transform.parent);
						text2.transform.SetAsFirstSibling();
						LogItem log = new LogItem(text2, tempLog.Type, tempLog.Message, tempLog.StackTrace);
						UpdateLog(log);
						_logs.Add(log);
						_counts[log.Type]++;
						UpdateLabelText();
					}
					_tempLogs.Clear();
				}
			}
		}

		private void HandleLog(string message, string stackTrace, LogType type)
		{
			List<LogItem> tempLogs = _tempLogs;
			bool lockTaken = false;
			List<LogItem> obj = tempLogs;
			try
			{
				Monitor.Enter(tempLogs, ref lockTaken);
				List<LogItem> tempLogs2 = _tempLogs;
				LogItem item = new LogItem(null, type, message, stackTrace);
				tempLogs2.Add(item);
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(obj);
				}
			}
		}

		private void Clear()
		{
			foreach (LogItem log in _logs)
			{
				UnityEngine.Object.Destroy(log.Text.gameObject);
			}
			_logs.Clear();
			LogType[] array = Enum.GetValues(typeof(LogType)) as LogType[];
			for (int i = 0; i < array.Length; i++)
			{
				_counts[array[i]] = 0;
			}
			UpdateLabelText();
		}

		private void UpdateFps()
		{
			_fpsToggle.isOn = !_showFps;
			Coroutine fpsCoroutine = _fpsCoroutine;
			Coroutine fpsCoroutine2;
			if (_showFps)
			{
				if (fpsCoroutine == null)
				{
					Coroutine coroutine = StartCoroutine(CalculateFps());
					fpsCoroutine2 = coroutine;
					goto IL_0054;
				}
			}
			else if (fpsCoroutine != null)
			{
				StopCoroutine(fpsCoroutine);
				fpsCoroutine2 = null;
				goto IL_0054;
			}
			goto IL_005c;
		IL_0054:
			_fpsCoroutine = fpsCoroutine2;
			goto IL_005c;
		IL_005c:
			UpdateLabelText();
			PlayerPrefs.SetInt("Console: ShowFps", _showFps ? 1 : 0);
			PlayerPrefs.Save();
		}

		private void UpdateLabelText()
		{
			string text2;
			if (_showFps)
			{
				float t = Mathf.Clamp01(((_fps > 30) ? (_fps - 30) : _fps) / 30f);
				Color color = (_fps > 30) ? Color.Lerp(_colorOrange, _colorGreen, t) : Color.Lerp(_colorRed, _colorOrange, t);
				text2 = "<color=#" + ColorUtility.ToHtmlStringRGB(color) + ">" + _fps + "</color> ";
			}
			else
			{
				text2 = "";
			}
			string text12;
			if (_counts.Count >= 1)
			{
				string text4 = _showLogs ? text2 + " <color=white>L:" + _counts[LogType.Log] + "</color>" : text2;
				string text6 = text4;
				if (_showWarnings && _counts[LogType.Warning] >= 1)
				{
					text6 = text4 + " <color=yellow>W:" + _counts[LogType.Warning] + "</color>";
				}
				string text8 = text6;
				if (_showAsserts && _counts[LogType.Assert] >= 1)
				{
					text8 = text6 + " <color=orange>A:" + _counts[LogType.Assert] + "</color>";
				}
				string text10 = text8;
				int errors = _counts[LogType.Error] + _counts[LogType.Exception];
				if (_showErrors && errors >= 1)
				{
					text10 = text8 + " <color=red>E:" + errors + "</color>";
				}
				text12 = text10.TrimStart(' ');
			}
			else
			{
				text12 = text2;
			}
			_labelText.text = (text12 != "") ? text12 : "     ";
		}

		private void UpdateFontSize()
		{
			int sizeStep = _sizeStep;
			int fontSize = _fontSize;
			int num;
			if (fontSize < sizeStep << 2)
			{
				num = sizeStep << 2;
			}
			else
			{
				num = ((fontSize >= sizeStep << 3) ? (sizeStep << 3) : fontSize);
			}
			_fontSize = num;
			PlayerPrefs.SetInt("Console: FontSize", num);
			PlayerPrefs.Save();
			Text[] componentsInChildren = GetComponentsInChildren<Text>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].fontSize = _fontSize;
			}
			foreach (LogItem log in _logs)
			{
				UpdateLog(log);
			}
		}

		private void UpdateLabelCorner()
		{
			PlayerPrefs.SetInt("Console: LabelCorner", (int)_labelCorner);
			PlayerPrefs.Save();
			Text cornerText = _labelCornerButton.GetComponentInChildren<Text>();
			RectTransform labelRect = _label.GetComponent<RectTransform>();
			switch (_labelCorner)
			{
				case Corner.UpperLeft:
					labelRect.anchorMin = new Vector2(0f, 1f);
					labelRect.anchorMax = new Vector2(0f, 1f);
					labelRect.pivot = new Vector2(0f, 1f);
					cornerText.text = "UL";
					break;
				case Corner.UpperRight:
					labelRect.anchorMin = new Vector2(1f, 1f);
					labelRect.anchorMax = new Vector2(1f, 1f);
					labelRect.pivot = new Vector2(1f, 1f);
					cornerText.text = "UR";
					break;
				case Corner.LowerLeft:
					labelRect.anchorMin = Vector2.zero;
					labelRect.anchorMax = Vector2.zero;
					labelRect.pivot = Vector2.zero;
					cornerText.text = "LL";
					break;
				case Corner.LowerRight:
					labelRect.anchorMin = new Vector2(1f, 0f);
					labelRect.anchorMax = new Vector2(1f, 0f);
					labelRect.pivot = new Vector2(1f, 0f);
					cornerText.text = "LR";
					break;
			}
			labelRect.anchoredPosition = Vector2.zero;
		}

		private void UpdateLogOptions()
		{
			_timeToggle.isOn = !_showTime;
			_stackTraceToggle.isOn = !_showStackTrace;
			_errorsToggle.isOn = !_showErrors;
			_assertsToggle.isOn = !_showAsserts;
			_warningsToggle.isOn = !_showWarnings;
			_logsToggle.isOn = !_showLogs;
			PlayerPrefs.SetInt("Console: ShowTime", _showTime ? 1 : 0);
			PlayerPrefs.SetInt("Console: ShowStackTrace", _showStackTrace ? 1 : 0);
			PlayerPrefs.SetInt("Console: ShowErrors", _showErrors ? 1 : 0);
			PlayerPrefs.SetInt("Console: ShowAsserts", _showAsserts ? 1 : 0);
			PlayerPrefs.SetInt("Console: ShowWarnings", _showWarnings ? 1 : 0);
			PlayerPrefs.SetInt("Console: ShowLogs", _showLogs ? 1 : 0);
			PlayerPrefs.Save();
			foreach (LogItem log in _logs)
			{
				UpdateLog(log);
			}
			UpdateLabelText();
		}

		private void UpdateLog(LogItem log)
		{
			bool isActive;
			switch (log.Type)
			{
				default:
					return;
				case LogType.Assert:
					isActive = _showAsserts;
					break;
				case LogType.Error:
				case LogType.Exception:
					isActive = _showErrors;
					break;
				case LogType.Warning:
					isActive = _showWarnings;
					break;
				case LogType.Log:
					isActive = _showLogs;
					break;
			}
			log.Update(isActive);
		}

		private void DoAddAction(string groupName, string actionName, Action action, Action<bool> toggleAction)
		{
			if (!_actions.ContainsKey("Base"))
			{
				Text text = UnityEngine.Object.Instantiate(_actionGroupElement, _actionGroupElement.transform.parent);
				text.gameObject.SetActive(value: true);
				_actions.Add("Base", new ActionGroup("Base", text));
			}
			string key = ((groupName != null) ? groupName : "Base");
			if (!_actions.ContainsKey(key))
			{
				Text text2 = UnityEngine.Object.Instantiate(_actionGroupElement, _actionGroupElement.transform.parent);
				text2.gameObject.SetActive(value: true);
				_actions.Add(key, new ActionGroup(key, text2));
			}
			ActionGroup actionGroup = _actions[key];
			Dictionary<string, ActionItem> items = actionGroup.Items;
			if (items.ContainsKey(actionName))
			{
				Type typeFromHandle = typeof(Console);
				Debug.LogWarning(typeFromHandle.Name + ": action " + actionName + " is already added!");
				return;
			}
			ActionItem value;
			if (action != null)
			{
				Button button = UnityEngine.Object.Instantiate(_actionElement, _actionElement.transform.parent);
				button.gameObject.SetActive(value: true);
				button.GetComponent<Image>().color = actionGroup.Color;
				actionGroup.Text.color = actionGroup.Color;
				button.GetComponentInChildren<Text>().text = actionName;
				button.onClick.AddListener(() =>
				{
					action();
				});
				value = new ActionItem(button);
			}
			else
			{
				if (toggleAction == null)
				{
					UpdateActions();
					return;
				}
				Toggle toggle = UnityEngine.Object.Instantiate(_actionToggleElement, _actionToggleElement.transform.parent);
				toggle.isOn = true;
				toggle.gameObject.SetActive(value: true);
				toggle.GetComponent<Image>().color = actionGroup.Color;
				actionGroup.Text.color = actionGroup.Color;
				toggle.GetComponentInChildren<Text>().text = actionName;
				toggle.onValueChanged.AddListener((bool isOn) =>
				{
					toggleAction(!isOn);
				});
				value = new ActionItem(toggle);
			}
			items.Add(actionName, value);
			UpdateActions();
		}

		private void DoRemoveAction(string groupName, string actionName)
		{
			string key = ((groupName != null) ? groupName : "Base");
			if (_actions.ContainsKey(key))
			{
				ActionGroup actionGroup = _actions[key];
				if (actionGroup.Items.ContainsKey(actionName))
				{
					ActionItem actionItem = actionGroup.Items[actionName];
					UnityEngine.Object.Destroy(actionItem.GameObject);
					actionGroup.Items.Remove(actionName);
					actionGroup.Text.gameObject.SetActive(actionGroup.Items.Count > 0);
				}
			}
		}

		private void DoRemoveAllActions(string groupName)
		{
			string key = ((groupName != null) ? groupName : "Base");
			if (!_actions.ContainsKey(key))
			{
				return;
			}
			ActionGroup actionGroup = _actions[key];
			foreach (ActionItem item in actionGroup.Items.Values)
			{
				UnityEngine.Object.Destroy(item.GameObject);
			}
			actionGroup.Items.Clear();
			actionGroup.Text.gameObject.SetActive(value: false);
		}

		private bool DoGetActionOn(string groupName, string actionName)
		{
			string key = ((groupName != null) ? groupName : "Base");
			if (_actions.ContainsKey(key))
			{
				ActionGroup actionGroup = _actions[key];
				if (actionGroup.Items.ContainsKey(actionName))
				{
					return actionGroup.Items[actionName].IsOn;
				}
				Debug.LogWarning(typeof(Console).Name + ": action " + actionName + " is not added!");
				return false;
			}
			Debug.LogWarning(typeof(Console).Name + ": group " + groupName + " is not added!");
			return false;
		}

		private void DoSetActionOn(string groupName, string actionName, bool isOn)
		{
			string key = ((groupName != null) ? groupName : "Base");
			if (_actions.ContainsKey(key))
			{
				ActionGroup actionGroup = _actions[key];
				if (actionGroup.Items.ContainsKey(actionName))
				{
					actionGroup.Items[actionName].SetOn(isOn);
				}
				else
				{
					Debug.LogWarning(typeof(Console).Name + ": action " + actionName + " is not added!");
				}
			}
			else
			{
				Debug.LogWarning(typeof(Console).Name + ": group " + groupName + " is not added!");
			}
		}

		private void UpdateActions()
		{
			int num = 0;
			foreach (ActionGroup actionGroup in _actions.Values)
			{
				actionGroup.Text.transform.SetSiblingIndex(num);
				actionGroup.Text.gameObject.SetActive(actionGroup.Items.Count > 0);
				int num2 = num + 1;
				if (actionGroup.Text.gameObject.activeSelf)
				{
					int num3 = num2;
					foreach (ActionItem item in actionGroup.Items.Values)
					{
						item.GameObject.transform.SetSiblingIndex(num3);
						num3++;
					}
					num = num3;
				}
				else
				{
					num = num2;
				}
			}
		}

		private IEnumerator CalculateFps()
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			float fpsTime = realtimeSinceStartup;
			while (true)
			{
				_fpsTime = fpsTime;
				_fpsFrames = Time.frameCount;
				yield return new WaitForSecondsRealtime(0.25f);
				_fpsTime = Time.realtimeSinceStartup - _fpsTime;
				int frameCount = Time.frameCount;
				float fpsTime2 = _fpsTime;
				_fps = (int)((float)(_fpsFrames = frameCount - _fpsFrames) / fpsTime2);
				UpdateLabelText();
				float realtimeSinceStartup2 = Time.realtimeSinceStartup;
				fpsTime = realtimeSinceStartup2;
			}
		}
	}
}
