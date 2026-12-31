using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VG.Utilites;

public class LevelWindow : MonoBehaviour
{
	[SerializeField]
	private Text _campaignName;

	[SerializeField]
	private Text _levelName;

	[SerializeField]
	private StarDesc _star1Desc;

	[SerializeField]
	private StarDesc _star2Desc;

	[SerializeField]
	private StarDesc _star3Desc;

	[SerializeField]
	private Button _startButton;

	[SerializeField]
	private Button _mainMenuButton;

	[SerializeField]
	private Button _restartButton;

	[SerializeField]
	private Button _nextButton;

	private int _campaignIndex;

	private int _levelIndex;

	private Campaign _campaign;

	private Level _level;

	public bool IsShown { get; private set; }

	private void Awake()
	{
		Button.ButtonClickedEvent onClick = _startButton.onClick;
		UnityAction call = StartButtonOnClicked;
		onClick.AddListener(call);
		Button.ButtonClickedEvent onClick2 = _mainMenuButton.onClick;
		UnityAction call2 = MainMenuButtonOnClicked;
		onClick2.AddListener(call2);
		Button.ButtonClickedEvent onClick3 = _restartButton.onClick;
		UnityAction call3 = RestartButtonOnClicked;
		onClick3.AddListener(call3);
		Button.ButtonClickedEvent onClick4 = _nextButton.onClick;
		UnityAction call4 = NextButtonOnClicked;
		onClick4.AddListener(call4);
	}

	private void OnDestroy()
	{
		_startButton.onClick.RemoveAllListeners();
		_mainMenuButton.onClick.RemoveAllListeners();
		_restartButton.onClick.RemoveAllListeners();
		_nextButton.onClick.RemoveAllListeners();
	}

	public void Init(int campaignIndex, int levelIndex)
	{
		__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%3713 Add)");
		long bits = 0L;
		_campaignIndex = campaignIndex;
		_levelIndex = levelIndex;
		SortedList<int, Campaign> sortedList;
		if (App.IsCooperative)
		{
			SortedList<int, Campaign> coopCampaigns = App.CoopCampaigns;
			if (coopCampaigns == null)
			{
				goto IL_04b3;
			}
			sortedList = coopCampaigns;
		}
		else
		{
			sortedList = App.Campaigns;
		}
		_campaign = sortedList[_campaignIndex];
		_level = _campaign.Levels[_levelIndex];
		Text campaignName = _campaignName;
		campaignName.text = Sl.GetValue(_campaign.Name);
		Text levelName = _levelName;
		string value = Sl.GetValue("level");
		string text = value + " " + (_levelIndex + 1);
		levelName.text = text;
		LevelType type = _level.Type;
		Text text2;
		string text3;
		StarDesc star1Desc2;
		Level level;
		string[] array2;
		string key;
		if (type != LevelType.SurviveTime)
		{
			if (type != LevelType.KillCountOfEnemies)
			{
				if (type != LevelType.KillThemAll)
				{
					goto IL_0254;
				}
				StarDesc star1Desc = _star1Desc;
				string value2 = Sl.GetValue("KillThemAll");
				Text desc = star1Desc._desc;
				if ((object)desc == null)
				{
					goto IL_04b3;
				}
				text2 = desc;
				text3 = value2;
				goto IL_024a;
			}
			star1Desc2 = _star1Desc;
			string[] array = new string[5]
			{
				Sl.GetValue("Kill"),
				" ",
				_level.TypeValue.ToString(),
				" ",
				null
			};
			level = _level;
			array2 = array;
			key = "NEnemies";
		}
		else
		{
			star1Desc2 = _star1Desc;
			string[] array3 = new string[5]
			{
				Sl.GetValue("Hold on"),
				" ",
				_level.TypeValue.ToString(),
				" ",
				null
			};
			level = _level;
			array2 = array3;
			key = "NSeconds";
		}
		array2[4] = Sl.GetValue(key, level.TypeValue);
		string text4 = string.Concat(array2);
		text2 = star1Desc2._desc;
		text3 = text4;
		goto IL_024a;
		IL_04a7:
		Text text5;
		string text6;
		text5.text = text6;
		return;
		IL_0479:
		string[] array4;
		string key2;
		Level level2;
		array4[4] = Sl.GetValue(key2, level2.Star3Value);
		string text7 = string.Concat(array4);
		StarDesc starDesc;
		text5 = starDesc._desc;
		text6 = text7;
		goto IL_04a7;
		IL_0254:
		if (_campaignIndex != -1)
		{
			StarDesc star2Desc = _star2Desc;
			string value3 = Sl.GetValue("NoBoosters");
			star2Desc.Desc = value3;
			Level level3 = _level;
			Star3Type star3Type = level3.Star3Type;
			StarDesc star3Desc2;
			string[] array6;
			string key3;
			if (Star3Type.MoreThanTime >= star3Type)
			{
				if (star3Type == Star3Type.Health)
				{
					StarDesc star3Desc = _star3Desc;
					string text8 = level3.Star3Value.ToString();
					string text9 = "> " + text8 + Sl.GetValue("HealthLeft");
					Text desc2 = star3Desc._desc;
					if ((object)desc2 == null)
					{
						goto IL_04b3;
					}
					text5 = desc2;
					text6 = text9;
					goto IL_04a7;
				}
				if (star3Type != Star3Type.MoreThanTime)
				{
					return;
				}
				star3Desc2 = _star3Desc;
				string[] array5 = new string[5];
				array6 = array5;
				key3 = "Hold on";
			}
			else
			{
				if (star3Type != Star3Type.LessThanTime)
				{
					if (star3Type == Star3Type.EnemiesCount)
					{
						starDesc = _star3Desc;
						string[] array7 = new string[5]
						{
							Sl.GetValue("Kill"),
							" ",
							_level.Star3Value.ToString(),
							" ",
							null
						};
						level2 = _level;
						array4 = array7;
						key2 = "NEnemies";
						goto IL_0479;
					}
					return;
				}
				star3Desc2 = _star3Desc;
				string[] array8 = new string[5];
				array6 = array8;
				key3 = "Complete in";
			}
			array6[0] = Sl.GetValue(key3);
			array6[1] = " ";
			array6[2] = _level.Star3Value.ToString();
			array6[3] = " ";
			level2 = _level;
			array4 = array6;
			starDesc = star3Desc2;
			key2 = "NSeconds";
			goto IL_0479;
		}
		Transform transform = _star1Desc.transform;
		Vector3 position = _star2Desc.transform.position;
		transform.position = position;
		_star2Desc.gameObject.SetActive(value: false);
		_star3Desc.gameObject.SetActive(value: false);
		return;
		IL_04b3:
		throw new NullReferenceException();
		IL_024a:
		text2.text = text3;
		goto IL_0254;
	}

	public void Show(bool onEnd = false, bool completed = false)
	{
		IsShown = true;
		this.gameObject.SetActive(value: true);
		StarDesc starDesc;
		byte isCompleted;
		if (_campaignIndex != -1)
		{
			bool[] array;
			if (App.IsCooperative)
			{
				bool[] coopLevelStars = BaseGameData<PlayerData>.Cached.GetCoopLevelStars(_campaignIndex, _levelIndex);
				array = coopLevelStars;
			}
			else
			{
				bool[] levelStars = BaseGameData<PlayerData>.Cached.GetLevelStars(_campaignIndex, _levelIndex);
				array = levelStars;
			}
			_star1Desc.IsCompleted = array[0];
			_star2Desc.IsCompleted = array[1];
			starDesc = _star3Desc;
			isCompleted = (array[2] ? ((byte)1) : ((byte)0));
		}
		else
		{
			starDesc = _star1Desc;
			isCompleted = (completed ? ((byte)1) : ((byte)0));
		}
		starDesc.IsCompleted = isCompleted != 0;
		_startButton.gameObject.SetActive((byte)(~(onEnd ? 1u : 0u) & 1) != 0);
		_restartButton.gameObject.SetActive(onEnd);
		byte active;
		GameObject gameObject2;
		if (_campaignIndex != -1)
		{
			byte b = ((BaseGameData<PlayerData>.Cached.OpenedCampaign != _campaignIndex || BaseGameData<PlayerData>.Cached.OpenedLevel != _levelIndex) ? ((byte)1) : ((byte)0));
			byte b2 = ((!App.IsCooperative) ? b : ((BaseGameData<PlayerData>.Cached.OpenedCoopCampaign != _campaignIndex || BaseGameData<PlayerData>.Cached.OpenedCoopLevel != _levelIndex) ? ((byte)1) : ((byte)0)));
			int count = _campaign.Levels.Count;
			int levelIndex = _levelIndex;
			GameObject gameObject = _nextButton.gameObject;
			active = (byte)((uint)((count + -1 > levelIndex) ? b2 : 0) & (onEnd ? 1u : 0u));
			gameObject2 = gameObject;
		}
		else
		{
			GameObject gameObject3 = _nextButton.gameObject;
			byte b3 = ((onEnd && completed && _levelIndex < _campaign.Levels.Count + -1) ? ((byte)1) : ((byte)0));
			gameObject2 = gameObject3;
			active = b3;
		}
		gameObject2.SetActive(active != 0);
		Text campaignName = _campaignName;
		string key;
		if (onEnd)
		{
			key = ((!completed) ? "GameNotCompleted!" : "GameCompleted!");
		}
		else
		{
			key = _campaign.Name;
		}
		string value = Sl.GetValue(key);
		campaignName.text = value;
		TL.Play("WindowShowFade", this.gameObject).SetUpdate(isIndependentUpdate: true);
		TL.Play("WindowShowScale", this.gameObject).SetUpdate(isIndependentUpdate: true);
	}

	public void Close()
	{
		IsShown = false;
		TL.Play("WindowHideFade", gameObject).SetUpdate(isIndependentUpdate: true);
		Tweener t = TL.Play("WindowHideScale", gameObject).SetUpdate(isIndependentUpdate: true);
		TweenCallback action = () =>
		{
			gameObject.SetActive(value: false);
		};
		if (t != null)
		{
			t.OnComplete(action);
		}
		else
		{
			gameObject.SetActive(value: false);
		}
	}

	private void StartButtonOnClicked()
	{
		Close();
	}

	private void MainMenuButtonOnClicked()
	{
		SceneManager.LoadScene(1);
	}

	private void RestartButtonOnClicked()
	{
		App.CurrentLevel = _levelIndex;
		App.WasRestart = true;
		SceneManager.LoadScene(2);
	}

	private void NextButtonOnClicked()
	{
		App.CurrentLevel = _levelIndex + 1;
		SceneManager.LoadScene(2);
	}
}
