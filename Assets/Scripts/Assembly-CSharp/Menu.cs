using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VG.Utilites;

public class Menu : MonoBehaviour
{
	private static bool _firstTime = true;

	[SerializeField]
	private Image _blackImage;

	private void Awake()
	{
		App.Init();
		Time.timeScale = 1f;
		Time.fixedDeltaTime = 0.02f;
		_blackImage.SetActive(isActive: true);
		Tweener t = TL.Play("BlackImageFade", _blackImage.gameObject);
		TweenCallback action = () =>
		{
			_blackImage.SetActive(isActive: false);
		};
		TL.OnComplete(t, action);
		switch (App.GameType)
		{
			case GameType.Single:
			case GameType.SingleEndless:
				ScreenManager.Show<SinglePlayerScreen>();
				break;
			case GameType.Versus:
			case GameType.MultiEndless:
				ScreenManager.Show<MultiPlayerScreen>();
				break;
			case GameType.RPGMode:
				ScreenManager.Show<RPGMainScreen>();
				break;
			default:
				ScreenManager.Show<MainScreen>();
				break;
		}
		PlayerPrefInt music = DeviceData.Music;
		App.SetMenuMusic(0 < music.Value);
	}

	private void Start()
	{
		if (_firstTime)
		{
			_firstTime = false;
			Action action = () =>
			{
				BaseGameData<PlayerData>.Clear();
				VG.Utilites.Console.ClearLogs();
				VG.Utilites.Console.SetActionsVisible(isVisible: false);
				Debug.Log("DATA WAS CLEARED!!!");
				SceneManager.LoadScene("Menu");
			};
			VG.Utilites.Console.AddAction("Clear Data", action);
		}
	}

	private void Update()
	{
		App.CheckCloudSave();
	}

	private void OnDestroy()
	{
		App.GPGSSaveToCloud();
	}
}

