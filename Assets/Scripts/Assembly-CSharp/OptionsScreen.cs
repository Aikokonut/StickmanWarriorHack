using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using VG.Utilites;

public class OptionsScreen : MyScreen
{
	[SerializeField]
	private ValueField _gravity;

	[SerializeField]
	private ValueField _blowForce;

	[SerializeField]
	private ValueField _slowMo;

	[SerializeField]
	private ValueField _flexibility;

	[SerializeField]
	private ValueField _particles;

	[SerializeField]
	private ValueField _sounds;

	[SerializeField]
	private ValueField _music;

	[SerializeField]
	private ValueField _physics;

	[SerializeField]
	private ValueField _joyPosition;

	[SerializeField]
	private Button _resetButton;

	protected override void Awake()
	{
		base.Awake();
		ValueField gravity = _gravity;
		PlayerPrefInt gravity2 = DeviceData.Gravity;
		int value = gravity2.Value;
		ValueField blowForce = _blowForce;
		gravity.DefaultValue = value;
		PlayerPrefInt blowForce2 = DeviceData.BlowForce;
		int value2 = blowForce2.Value;
		ValueField slowMo = _slowMo;
		blowForce.DefaultValue = value2;
		PlayerPrefInt slowMo2 = DeviceData.SlowMo;
		int value3 = slowMo2.Value;
		ValueField flexibility = _flexibility;
		slowMo.DefaultValue = value3;
		PlayerPrefInt flexibility2 = DeviceData.Flexibility;
		int value4 = flexibility2.Value;
		ValueField physics = _physics;
		flexibility.DefaultValue = value4;
		PlayerPrefInt precisePhysics = DeviceData.PrecisePhysics;
		int value5 = precisePhysics.Value;
		ValueField particles = _particles;
		physics.DefaultValue = value5;
		PlayerPrefInt particles2 = DeviceData.Particles;
		int value6 = particles2.Value;
		ValueField sounds = _sounds;
		particles.DefaultValue = value6;
		PlayerPrefInt sounds2 = DeviceData.Sounds;
		int value7 = sounds2.Value;
		ValueField music = _music;
		sounds.DefaultValue = value7;
		PlayerPrefInt music2 = DeviceData.Music;
		int value8 = music2.Value;
		ValueField joyPosition = _joyPosition;
		music.DefaultValue = value8;
		PlayerPrefInt joystickPosition = DeviceData.JoystickPosition;
		int value9 = joystickPosition.Value;
		Button resetButton = _resetButton;
		joyPosition.DefaultValue = value9;
		Button.ButtonClickedEvent onClick = resetButton.onClick;
		UnityAction call = ResetButtonOnClicked;
		onClick.AddListener(call);
		Button.ButtonClickedEvent onClick2 = _showScreenButton.onClick;
		UnityAction call2 = BackButtonOnClicked;
		onClick2.AddListener(call2);
		ValueField music3 = _music;
		Action<int> value10 = (int v) =>
		{
			App.SetMenuMusic(0 < v);
		};
		music3.ValueChanged += value10;
	}

	private void OnDestroy()
	{
		_resetButton.onClick.RemoveAllListeners();
		_showScreenButton.onClick.RemoveAllListeners();
	}

	public override void Show(object data)
	{
		Tween();
		base.Show(null);
	}

	private void Tween()
	{
		Tweener t = TL.Play("ScaleComponent", _gravity.gameObject);
		t.SetDelay(UnityEngine.Random.Range(0f, 0.15f) + 0.1f);
		Tweener t2 = TL.Play("ScaleComponent", _blowForce.gameObject);
		t2.SetDelay(UnityEngine.Random.Range(0f, 0.15f) + 0.1f);
		Tweener t3 = TL.Play("ScaleComponent", _slowMo.gameObject);
		t3.SetDelay(UnityEngine.Random.Range(0f, 0.15f) + 0.1f);
		Tweener t4 = TL.Play("ScaleComponent", _flexibility.gameObject);
		t4.SetDelay(UnityEngine.Random.Range(0f, 0.15f) + 0.1f);
		Tweener t5 = TL.Play("ScaleComponent", _particles.gameObject);
		t5.SetDelay(UnityEngine.Random.Range(0f, 0.15f) + 0.1f);
		Tweener t6 = TL.Play("ScaleComponent", _sounds.gameObject);
		t6.SetDelay(UnityEngine.Random.Range(0f, 0.15f) + 0.1f);
		Tweener t7 = TL.Play("ScaleComponent", _music.gameObject);
		t7.SetDelay(UnityEngine.Random.Range(0f, 0.15f) + 0.1f);
		Tweener t8 = TL.Play("ScaleComponent", _physics.gameObject);
		t8.SetDelay(UnityEngine.Random.Range(0f, 0.15f) + 0.1f);
		Tweener t9 = TL.Play("ScaleComponent", _joyPosition.gameObject);
		t9.SetDelay(UnityEngine.Random.Range(0f, 0.15f) + 0.1f);
	}

	private void ResetButtonOnClicked()
	{
		string value = Sl.GetValue("Reset Options");
		string value2 = Sl.GetValue("ResetDesc");
		Action onOkAction = () =>
		{
			__Rewind.Note("18 part(s) of this method were not recovered: runtime helper Memcpy not translated; Frame value used as data (%966 Add); Frame value used as data (%1736 Add); Frame value used as data (%2504 Add)");
			int value3 = 0;
			ValueField gravity = _gravity;
			__Rewind.Effect("__Memcpy(__frame(), &DeviceData.get_Gravity().<Default>k__BackingField, sizeof(int))");
			gravity.Value = value3;
			ValueField blowForce = _blowForce;
			__Rewind.Effect("__Memcpy(__frame(), &DeviceData.get_BlowForce().<Default>k__BackingField, sizeof(int))");
			blowForce.Value = value3;
			ValueField slowMo = _slowMo;
			__Rewind.Effect("__Memcpy(__frame(), &DeviceData.get_SlowMo().<Default>k__BackingField, sizeof(int))");
			slowMo.Value = value3;
			ValueField flexibility = _flexibility;
			__Rewind.Effect("__Memcpy(__frame(), &DeviceData.get_Flexibility().<Default>k__BackingField, sizeof(int))");
			flexibility.Value = value3;
			ValueField physics = _physics;
			__Rewind.Effect("__Memcpy(__frame(), &DeviceData.get_PrecisePhysics().<Default>k__BackingField, sizeof(int))");
			physics.Value = value3;
			ValueField particles = _particles;
			__Rewind.Effect("__Memcpy(__frame(), &DeviceData.get_Particles().<Default>k__BackingField, sizeof(int))");
			particles.Value = value3;
			ValueField sounds = _sounds;
			__Rewind.Effect("__Memcpy(__frame(), &DeviceData.get_Sounds().<Default>k__BackingField, sizeof(int))");
			sounds.Value = value3;
			ValueField music = _music;
			__Rewind.Effect("__Memcpy(__frame(), &DeviceData.get_Music().<Default>k__BackingField, sizeof(int))");
			music.Value = value3;
			ValueField joyPosition = _joyPosition;
			__Rewind.Effect("__Memcpy(__frame(), &DeviceData.get_JoystickPosition().<Default>k__BackingField, sizeof(int))");
			joyPosition.Value = value3;
			Tween();
		};
		MessageBox.Show(value, value2, hasCancel: true, onOkAction);
	}

	private void BackButtonOnClicked()
	{
		PlayerPrefInt gravity = DeviceData.Gravity;
		gravity.Value = _gravity.Value;
		PlayerPrefInt blowForce = DeviceData.BlowForce;
		blowForce.Value = _blowForce.Value;
		PlayerPrefInt slowMo = DeviceData.SlowMo;
		slowMo.Value = _slowMo.Value;
		PlayerPrefInt flexibility = DeviceData.Flexibility;
		flexibility.Value = _flexibility.Value;
		PlayerPrefInt precisePhysics = DeviceData.PrecisePhysics;
		precisePhysics.Value = _physics.Value;
		PlayerPrefInt particles = DeviceData.Particles;
		particles.Value = _particles.Value;
		PlayerPrefInt sounds = DeviceData.Sounds;
		sounds.Value = _sounds.Value;
		PlayerPrefInt music = DeviceData.Music;
		music.Value = _music.Value;
		ValueField joyPosition = _joyPosition;
		PlayerPrefInt joystickPosition = DeviceData.JoystickPosition;
		joystickPosition.Value = joyPosition.Value;
	}
}
