using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using VG.Utilites;

public class RPGMainScreen : MyScreen
{
	[SerializeField]
	private Button _newGameButton;

	[SerializeField]
	private Button _continueButton;

	[SerializeField]
	private Text _currentLevel;

	protected override void Awake()
	{
		base.Awake();
		Button.ButtonClickedEvent onClick = _newGameButton.onClick;
		UnityAction call = ScreenManager.Show<RPGStickmanScreen>;
		onClick.AddListener(call);
		Button.ButtonClickedEvent onClick2 = _continueButton.onClick;
		UnityAction call2 = ScreenManager.Show<RPGSelectScreen>;
		onClick2.AddListener(call2);
		_continueButton.interactable = BaseGameData<PlayerData>.Cached.WasStarted;
		_currentLevel.gameObject.SetActive(BaseGameData<PlayerData>.Cached.WasStarted);
		Text currentLevel = _currentLevel;
		if (App.RPGLevels.Count > BaseGameData<PlayerData>.Cached.RPGOpenedLevel)
		{
			string value = Sl.GetValue("level");
			string text = value + " " + (BaseGameData<PlayerData>.Cached.RPGOpenedLevel + 1);
			currentLevel.text = text;
		}
		else
		{
			string value2 = Sl.GetValue("GameCompleted!");
			currentLevel.text = value2;
		}
	}

	public override void Show(object data)
	{
		App.GameType = GameType.RPGMode;
		base.Show(data);
	}
}
