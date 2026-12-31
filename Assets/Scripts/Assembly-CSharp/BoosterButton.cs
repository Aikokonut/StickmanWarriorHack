using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using VG.Utilites;

public class BoosterButton : MonoBehaviour
{
	[SerializeField]
	public Button _boosterButton;

	[SerializeField]
	public Text _countText;

	[SerializeField]
	public BoosterType _type;

	[CompilerGenerated]
	public Action<BoosterType> m_OnClick;

	public bool _shadow;

	public bool IsEnabled
	{
		get
		{
			return _boosterButton.interactable;
		}
		set
		{
			_boosterButton.interactable = value;
		}
	}

	public int Count => BaseGameData<PlayerData>.Cached.GetBoosters(_type);

	public event Action<BoosterType> OnClick
	{
		[CompilerGenerated]
		add
		{
			Action<BoosterType> action = this.m_OnClick;
			while (true)
			{
				Delegate obj = Delegate.Combine(action, value);
				Action<BoosterType> value2;
				if ((object)obj != null)
				{
					Action<BoosterType> action2 = obj as Action<BoosterType>;
					value2 = action2;
				}
				else
				{
					value2 = null;
				}
				Action<BoosterType> action3 = Interlocked.CompareExchange(ref this.m_OnClick, value2, action);
				if ((object)action3 == action)
				{
					break;
				}
				action = action3;
			}
		}
		[CompilerGenerated]
		remove
		{
			Action<BoosterType> action = this.m_OnClick;
			while (true)
			{
				Delegate obj = Delegate.Remove(action, value);
				Action<BoosterType> value2;
				if ((object)obj != null)
				{
					Action<BoosterType> action2 = obj as Action<BoosterType>;
					value2 = action2;
				}
				else
				{
					value2 = null;
				}
				Action<BoosterType> action3 = Interlocked.CompareExchange(ref this.m_OnClick, value2, action);
				if ((object)action3 == action)
				{
					break;
				}
				action = action3;
			}
		}
	}

	private void Awake()
	{
		Button.ButtonClickedEvent onClick = _boosterButton.onClick;
		UnityAction call = () =>
		{
			Action<BoosterType> action = this.m_OnClick;
			if (action != null)
			{
				action(_type);
			}
			UpdateCount();
		};
		onClick.AddListener(call);
		UpdateCount();
	}

	private void UpdateCount()
	{
		Text countText = _countText;
		string text = "x" + Count;
		countText.text = text;
	}
}
