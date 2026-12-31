using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using VG.Utilites;

public class RPGSelectScreen : MyScreen
{
	[SerializeField]
	private Button _selectLevelButton;

	[SerializeField]
	private Button _upgradeButton;

	[SerializeField]
	private Button _weaponButton;

	[SerializeField]
	private Text _currentWeapon;

	[SerializeField]
	private Text _exp;

	protected override void Awake()
	{
		base.Awake();
		Button.ButtonClickedEvent onClick = _selectLevelButton.onClick;
		UnityAction call = ScreenManager.Show<RPGLevelSelectScreen>;
		onClick.AddListener(call);
		Button.ButtonClickedEvent onClick2 = _upgradeButton.onClick;
		UnityAction call2 = ScreenManager.Show<RPGUpgradeScreen>;
		onClick2.AddListener(call2);
		Button.ButtonClickedEvent onClick3 = _weaponButton.onClick;
		UnityAction call3 = ScreenManager.Show<RPGWeaponsScreen>;
		onClick3.AddListener(call3);
	}

	public override void Show(object data)
	{
		Text currentWeapon = _currentWeapon;
		string value = Sl.GetValue(BaseGameData<PlayerData>.Cached.RPGCurrentWeapon);
		currentWeapon.text = value;
		Text exp = _exp;
		string text = BaseGameData<PlayerData>.Cached.Exp.ToString();
		exp.text = text;
		base.Show(null);
	}
}
