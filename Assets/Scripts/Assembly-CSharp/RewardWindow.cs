using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using VG.Utilites;

public class RewardWindow : MonoBehaviour
{
	private Action _onCloseAction;

	[SerializeField]
	private Button _collectButton;

	[SerializeField]
	private Reward[] _rewards;

	private CanvasGroup _canvasGroup;

	private void Awake()
	{
		long bits = 0L;
		_canvasGroup = GetComponent<CanvasGroup>();
		Button.ButtonClickedEvent onClick = _collectButton.onClick;
		UnityAction call = CollectButtonOnClicked;
		onClick.AddListener(call);
		Reward[] rewards = _rewards;
		Comparison<Reward> comparison = (Reward x, Reward y) => x.Day.CompareTo(y.Day);
		Array.Sort(rewards, comparison);
		int num = 0;
		while (App.DailyRewards.Count > num)
		{
			int num2 = num + 1;
			_rewards[num].IsEnabled = num == BaseGameData<PlayerData>.Cached.RewardDay;
			num = num2;
		}
	}

	private void OnDestroy()
	{
		_collectButton.onClick.RemoveAllListeners();
	}

	public void Show(Action onCloseAction)
	{
		_onCloseAction = onCloseAction;
		gameObject.SetActive(value: true);
		TL.Play("WindowShowFade", gameObject);
		TL.Play("WindowShowScale", gameObject);
	}

	private void CollectButtonOnClicked()
	{
		_onCloseAction?.Invoke();
		TL.Play("WindowHideFade", gameObject);
		Tweener t = TL.Play("WindowHideScale", gameObject);
		TweenCallback action = () =>
		{
			UnityEngine.Object.Destroy(gameObject);
		};
		t.OnComplete(action);
	}
}
