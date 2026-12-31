using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VG.Utilites;

public class VersusScreen : MyScreen
{
	[SerializeField]
	private ValueField _p1Stickman;

	[SerializeField]
	private ValueField _p1Left;

	[SerializeField]
	private ValueField _p1Right;

	[SerializeField]
	private ValueField _p2Stickman;

	[SerializeField]
	private ValueField _p2Left;

	[SerializeField]
	private ValueField _p2Right;

	[SerializeField]
	private ValueField _arena;

	[SerializeField]
	private Button _start;

	protected override void Awake()
	{
		base.Awake();
		Button.ButtonClickedEvent onClick = _start.onClick;
		UnityAction call = StartOnClicked;
		onClick.AddListener(call);
	}

	public override void Show(object data)
	{
		Tweener t = TL.Play("ScaleComponent", _p1Stickman.gameObject);
		t.SetDelay(Random.Range(0f, 0.15f) + 0.1f);
		Tweener t2 = TL.Play("ScaleComponent", _p1Left.gameObject);
		t2.SetDelay(Random.Range(0f, 0.15f) + 0.1f);
		Tweener t3 = TL.Play("ScaleComponent", _p1Right.gameObject);
		t3.SetDelay(Random.Range(0f, 0.15f) + 0.1f);
		Tweener t4 = TL.Play("ScaleComponent", _p2Stickman.gameObject);
		t4.SetDelay(Random.Range(0f, 0.15f) + 0.1f);
		Tweener t5 = TL.Play("ScaleComponent", _p2Left.gameObject);
		t5.SetDelay(Random.Range(0f, 0.15f) + 0.1f);
		Tweener t6 = TL.Play("ScaleComponent", _p2Right.gameObject);
		t6.SetDelay(Random.Range(0f, 0.15f) + 0.1f);
		Tweener t7 = TL.Play("ScaleComponent", _start.gameObject);
		t7.SetDelay(Random.Range(0f, 0.15f) + 0.1f);
		Tweener t8 = TL.Play("ScaleComponent", _arena.gameObject);
		t8.SetDelay(Random.Range(0f, 0.15f) + 0.1f);
		base.Show(null);
	}

	private void StartOnClicked()
	{
		VersusSettings versusSettings = App.VersusSettings;
		versusSettings.P1Stickman = ValueField.ParseStickmanType("Player1", _p1Stickman.ValueName);
		App.VersusSettings.P1LeftWeapon = (WeaponType)(_p1Left.Value + -1);
		App.VersusSettings.P1RigthtWeapon = (WeaponType)(_p1Right.Value + -1);
		VersusSettings versusSettings2 = App.VersusSettings;
		versusSettings2.P2Stickman = ValueField.ParseStickmanType("Player2", _p2Stickman.ValueName);
		App.VersusSettings.P2LeftWeapon = (WeaponType)(_p2Left.Value + -1);
		App.VersusSettings.P2RigthtWeapon = (WeaponType)(_p2Right.Value + -1);
		App.VersusSettings.Arena = (ArenaType)_arena.Value;
		App.GameType = GameType.Versus;
		SceneManager.LoadScene(2);
	}
}
