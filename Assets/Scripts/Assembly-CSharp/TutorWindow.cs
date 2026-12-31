using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using VG.Utilites;

public class TutorWindow : MonoBehaviour
{
	[SerializeField]
	private Button _okButton;

	[SerializeField]
	private Button _dontShowButton;

	private void Awake()
	{
		Button.ButtonClickedEvent onClick = _okButton.onClick;
		UnityAction call = OkButtonOnClicked;
		onClick.AddListener(call);
		Button.ButtonClickedEvent onClick2 = _dontShowButton.onClick;
		UnityAction call2 = DontShowButtonOnClicked;
		onClick2.AddListener(call2);
	}

	public void Show()
	{
		gameObject.SetActive(value: true);
	}

	public void Hide()
	{
		gameObject.SetActive(value: false);
	}

	private void OkButtonOnClicked()
	{
		Hide();
	}

	private void DontShowButtonOnClicked()
	{
		Hide();
		Action<PlayerData> dataAction = (PlayerData data) =>
		{
			data.DontShowTutorial = true;
		};
		BaseGameData<PlayerData>.Save(dataAction);
	}
}
