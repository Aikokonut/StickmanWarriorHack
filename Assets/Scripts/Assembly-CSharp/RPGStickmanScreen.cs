using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VG.Utilites;

public class RPGStickmanScreen : MyScreen
{
	[Serializable]
	private class ColorPallete
	{
		[SerializeField]
		public Color _color1 = new Color(1f, 1f, 1f);

		[SerializeField]
		public Color _color2 = new Color(1f, 1f, 1f);

		public Color Color1 => _color1;

		public Color Color2 => _color2;

		public ColorPallete(Color color1, Color color2)
		{
			_color1 = color1;
			_color2 = color2;
		}
	}

	[SerializeField]
	private ValueField _head;

	[SerializeField]
	private ValueField _headColor;

	[SerializeField]
	private ValueField _bodyColor;

	[SerializeField]
	private ValueField _legsColor;

	[SerializeField]
	private ValueField _height;

	[SerializeField]
	private ValueField _thickness;

	[SerializeField]
	private Button _startButton;

	[SerializeField]
	private Stickman _stickman;

	[SerializeField]
	private Color[] _headColors;

	[SerializeField]
	private ColorPallete[] _colorsPalletes;

	protected override void Awake()
	{
		base.Awake();
		List<ColorPallete> palletes = new List<ColorPallete>();
		for (int i = 0; i < _headColors.Length; i++)
		{
			for (int j = 0; j < _headColors.Length; j++)
			{
				palletes.Add(new ColorPallete(_headColors[i], _headColors[j]));
			}
		}
		_colorsPalletes = palletes.ToArray();
		Button.ButtonClickedEvent onClick = _startButton.onClick;
		UnityAction call = () =>
		{
			Action<PlayerData> dataAction = (PlayerData data) =>
			{
				ColorPallete[] colorsPalletes = _colorsPalletes;
				ColorPallete colorPallete = colorsPalletes[_bodyColor.Value + -1];
				ColorPallete colorPallete2 = colorsPalletes[_legsColor.Value + -1];
				data.SaveStickmanSettings(_head.Value + -1, _headColors[_headColor.Value + -1], colorPallete.Color1, colorPallete.Color2, colorPallete2.Color1, colorPallete2.Color2, _stickman.Height, _stickman.Thickness);
			};
			BaseGameData<PlayerData>.Save(dataAction);
			if (BaseGameData<PlayerData>.Cached.WasStarted)
			{
				string value7 = Sl.GetValue("Start new game");
				string value8 = Sl.GetValue("New game dialog");
				Action onOkAction = () =>
				{
					Action<PlayerData> dataAction3 = (PlayerData data) =>
					{
						data.ClearRpg();
					};
					BaseGameData<PlayerData>.Save(dataAction3);
					App.CurrentLevel = 0;
					SceneManager.LoadScene(2);
				};
				MessageBox.Show(value7, value8, hasCancel: true, onOkAction);
			}
			else
			{
				Action<PlayerData> dataAction2 = (PlayerData data) =>
				{
					data.WasStarted = true;
					data.ClearRpg();
				};
				BaseGameData<PlayerData>.Save(dataAction2);
				App.CurrentLevel = 0;
				SceneManager.LoadScene(2);
			}
		};
		onClick.AddListener(call);
		ValueField head = _head;
		int headSpritesCount = _stickman.HeadSpritesCount;
		head.MaxValue = headSpritesCount;
		Action<int> value = (int num2) =>
		{
			_stickman.SetHead(num2 + -1);
		};
		head.ValueChanged += value;
		ValueField headColor = _headColor;
		headColor.MaxValue = _headColors.Length;
		Action<int> value2 = (int num2) =>
		{
			Color headColor2 = new Color
			{
				r = _headColors[num2 + -1].r,
				g = _headColors[num2 + -1].g,
				b = _headColors[num2 + -1].b,
				a = _headColors[num2 + -1].a
			};
			_stickman.SetHeadColor(headColor2);
		};
		headColor.ValueChanged += value2;
		ValueField bodyColor = _bodyColor;
		bodyColor.MaxValue = _colorsPalletes.Length;
		Action<int> value3 = (int num2) =>
		{
			ColorPallete colorPallete = _colorsPalletes[num2 + -1];
			_stickman.SetBodyColor(colorPallete.Color1, colorPallete.Color2);
		};
		bodyColor.ValueChanged += value3;
		ValueField legsColor = _legsColor;
		legsColor.MaxValue = _colorsPalletes.Length;
		Action<int> value4 = (int num2) =>
		{
			ColorPallete colorPallete = _colorsPalletes[num2 + -1];
			_stickman.SetLegsColor(colorPallete.Color1, colorPallete.Color2);
		};
		legsColor.ValueChanged += value4;
		ValueField height = _height;
		Action<int> value5 = (int num2) =>
		{
			Stickman stickman = _stickman;
			stickman.Height = (float)(num2 + -1) * 0.5f + 13f;
		};
		height.ValueChanged += value5;
		ValueField thickness = _thickness;
		Action<int> value6 = (int num2) =>
		{
			Stickman stickman = _stickman;
			stickman.Thickness = (float)(num2 + -1) * 0.125f + 1f;
		};
		thickness.ValueChanged += value6;
	}
}
