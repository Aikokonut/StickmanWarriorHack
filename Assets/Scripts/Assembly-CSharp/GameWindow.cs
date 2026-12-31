using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VG.Utilites;

public class GameWindow : MonoBehaviour
{
	[SerializeField]
	private BoosterButton _healthBooster;

	[SerializeField]
	private BoosterButton _strengthBooster;

	[SerializeField]
	private BoosterButton _killBooster;

	[SerializeField]
	private Button _mainMenuButton;

	[SerializeField]
	private Button _restartButton;

	[SerializeField]
	private Button _continueButton;

	[SerializeField]
	private GameObject _lock;

	[SerializeField]
	private Text _lockText;

	private Game _game;

	private float _timeScale;

	private void Awake()
	{
		BoosterButton healthBooster = _healthBooster;
		Action<BoosterType> value = BoosterOnClicked;
		healthBooster.OnClick += value;
		BoosterButton strengthBooster = _strengthBooster;
		Action<BoosterType> value2 = BoosterOnClicked;
		strengthBooster.OnClick += value2;
		BoosterButton killBooster = _killBooster;
		Action<BoosterType> value3 = BoosterOnClicked;
		killBooster.OnClick += value3;
		Button.ButtonClickedEvent onClick = _mainMenuButton.onClick;
		UnityAction call = () =>
		{
			SceneManager.LoadScene(1);
		};
		onClick.AddListener(call);
		Button.ButtonClickedEvent onClick2 = _restartButton.onClick;
		UnityAction call2 = () =>
		{
			SceneManager.LoadScene(2);
		};
		onClick2.AddListener(call2);
		Button.ButtonClickedEvent onClick3 = _continueButton.onClick;
		UnityAction call3 = Hide;
		onClick3.AddListener(call3);
		_lock.SetActive(App.GameType != GameType.Single);
	}

	private void OnDestroy()
	{
		_mainMenuButton.onClick.RemoveAllListeners();
		_restartButton.onClick.RemoveAllListeners();
		_continueButton.onClick.RemoveAllListeners();
	}

	private void BoosterOnClicked(BoosterType boosterType)
	{
		Game game = _game;
		BoosterType boosterType2 = boosterType;
		game.ActivateBooster(boosterType);
		Action<PlayerData> dataAction = (PlayerData data) =>
		{
			data.AddBooster(boosterType2, -1);
		};
		BaseGameData<PlayerData>.Save(dataAction);
		Hide();
	}

	public void Init(Game game)
	{
		_game = game;
		BoosterButton healthBooster = _healthBooster;
		healthBooster._boosterButton.interactable = 0 < BaseGameData<PlayerData>.Cached.GetBoosters(BoosterType.Health);
		BoosterButton strengthBooster = _strengthBooster;
		strengthBooster._boosterButton.interactable = 0 < BaseGameData<PlayerData>.Cached.GetBoosters(BoosterType.Strength);
		BoosterButton killBooster = _killBooster;
		killBooster._boosterButton.interactable = 0 < BaseGameData<PlayerData>.Cached.GetBoosters(BoosterType.Kill);
		SlText slText = _mainMenuButton.GetComponentInChildren<SlText>();
		if (slText != null)
		{
			slText.SetValue((App.GameType != GameType.Single) ? "MAIN MENU" : "TO LEVELS");
		}
	}

	public void Show(bool isLocked, string lockText = null)
	{
		_lock.SetActive(isLocked);
		Text lockText2 = _lockText;
		lockText2.text = lockText;
		Vector3 localScale = _game.transform.localScale;
		Game game = _game;
		_timeScale = localScale.x;
		Tweener t = TL.Play("PauseButtonHide", game.Pause.gameObject).SetUpdate(isIndependentUpdate: true);
		TweenCallback action = () =>
		{
			_game.Pause.SetActive(isActive: false);
		};
		t.OnComplete(action);
		Transform transform = _game.transform;
		transform.localScale = Vector3.zero;
		_game.IsControlsAvailable = false;
		gameObject.SetActive(value: true);
		TL.Play("WindowShowFade", gameObject).SetUpdate(isIndependentUpdate: true);
		TL.Play("WindowShowScale", gameObject).SetUpdate(isIndependentUpdate: true);
	}

	public void Hide()
	{
		TL.Play("WindowHideFade", gameObject).SetUpdate(isIndependentUpdate: true);
		Tweener t = TL.Play("WindowHideScale", gameObject).SetUpdate(isIndependentUpdate: true);
		TweenCallback action = () =>
		{
			gameObject.SetActive(value: false);
			Transform transform = _game.transform;
			float timeScale = _timeScale;
			Vector3 localScale = new Vector3(timeScale * Vector3.one.x, timeScale * Vector3.one.y, Vector3.one.z * timeScale);
			transform.localScale = localScale;
		};
		t.OnComplete(action);
		_game.Pause.SetActive(isActive: true);
		TL.Play("GameButtonShow", _game.Pause.gameObject).SetUpdate(isIndependentUpdate: true);
		_game.IsControlsAvailable = true;
	}
}
