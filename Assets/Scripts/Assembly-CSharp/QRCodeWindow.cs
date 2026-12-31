using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using VG.Utilites;

public class QRCodeWindow : MonoBehaviour
{
	private static QRCodeWindow _instance;

	[SerializeField]
	private GameObject _root;

	[SerializeField]
	private CanvasGroup _mboxCanvasGroup;

	[SerializeField]
	private Text _text;

	[SerializeField]
	private Button _okButton;

	[SerializeField]
	private Button _dontShowButton;

	private bool _isHiding;

	private bool _dontShow;

	private bool _isShowing;

	public static bool IsShowing
	{
		get
		{
			return _instance._isShowing;
		}
		set
		{
			_instance._isShowing = value;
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
		Button.ButtonClickedEvent onClick = _okButton.onClick;
		UnityAction call = Hide;
		onClick.AddListener(call);
		Button.ButtonClickedEvent onClick2 = _dontShowButton.onClick;
		UnityAction call2 = () =>
		{
			_dontShow = true;
			Hide();
		};
		onClick2.AddListener(call2);
		_root.gameObject.SetActive(value: false);
	}

	public static void Show(bool isCheckForDontShow = false)
	{
		_instance._dontShowButton.gameObject.SetActive(isCheckForDontShow);
		QRCodeWindow instance = _instance;
		if (!isCheckForDontShow || !instance._dontShow)
		{
			if (instance == null)
			{
				Type typeFromHandle = typeof(QRCodeWindow);
				Debug.LogWarning(typeFromHandle.Name + " is not existing!");
			}
			else if (!_instance._root.activeSelf)
			{
				Text text = _instance._text;
				string value = Sl.GetValue("QRCode");
				text.text = value;
				_instance._root.SetActive(value: true);
				IsShowing = true;
				TL.Play("WindowShowFade", _instance._mboxCanvasGroup.gameObject);
				TL.Play("WindowShowScale", _instance._mboxCanvasGroup.gameObject);
			}
		}
	}

	private static void Hide()
	{
		if (!(_instance == null) && _instance._root.activeSelf)
		{
			QRCodeWindow instance = _instance;
			if (!instance._isHiding)
			{
				CanvasGroup mboxCanvasGroup = instance._mboxCanvasGroup;
				instance._isHiding = true;
				TL.Play("WindowHideFade", mboxCanvasGroup.gameObject);
				Tweener t = TL.Play("WindowHideScale", _instance._mboxCanvasGroup.gameObject);
				QRCodeWindow instance2 = _instance;
				TweenCallback action = instance2.Complete;
				t.OnComplete(action);
				IsShowing = false;
			}
		}
	}

	private void Complete()
	{
		_root.SetActive(value: false);
		_isHiding = false;
	}
}
