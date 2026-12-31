using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using VG.Utilites;

public abstract class MyScreen : MonoBehaviour, IScreen
{
	private static bool _isMoveBack;

	[SerializeField]
	protected Button _showScreenButton;

	[SerializeField]
	protected MyScreen _screenToShow;

	[SerializeField]
	private Direction _direction;

	public float ShowTime { get; private set; }

	public float HideTime => 0f;

	protected virtual void Awake()
	{
		if (_showScreenButton == null)
		{
			return;
		}
		Button.ButtonClickedEvent onClick = _showScreenButton.onClick;
		UnityAction call = () =>
		{
			MyScreen screenToShow = _screenToShow;
			_isMoveBack = true;
			if (screenToShow != null)
			{
				ScreenManager.Show(_screenToShow);
			}
		};
		onClick.AddListener(call);
	}

	protected virtual void OnDrawGizmos()
	{
		Gizmos.color = new Color(1f, 0f, 0f);
		Vector3 position = transform.position;
		float orthographicSize = Camera.main.orthographicSize;
		float orthographicSize2 = Camera.main.orthographicSize;
		Gizmos.DrawWireCube(position, new Vector3((orthographicSize + orthographicSize) * 4f / 3f, orthographicSize2 + orthographicSize2));
	}

	public virtual void Show(object data)
	{
		gameObject.SetActive(value: true);
		Direction direction = _direction;
		IScreen last = ScreenManager.Last;
		MyScreen lastScreen;
		if (last != null)
		{
			lastScreen = (MyScreen)last;
		}
		else
		{
			lastScreen = null;
		}
		bool flag = lastScreen != null;
		bool isMoveBack = _isMoveBack;
		Direction direction2;
		float num;
		if (flag)
		{
			if (isMoveBack)
			{
				direction2 = lastScreen._direction;
				num = -1f;
			}
			else
			{
				num = 1f;
				direction2 = direction;
			}
		}
		else
		{
			num = (isMoveBack ? (-1f) : 1f);
			direction2 = direction;
		}
		Vector3 offset = Vector3.zero;
		if (direction2 == Direction.Left)
		{
			offset = Vector3.left * 1600f * num;
		}
		else if (direction2 == Direction.Right)
		{
			offset = Vector3.right * 1600f * num;
		}
		else if (direction2 == Direction.Bottom)
		{
			offset = Vector3.down * 1600f * num;
		}
		else if (direction2 == Direction.Top)
		{
			offset = Vector3.up * 1000f * num;
		}
		float showTime;
		if (lastScreen != null)
		{
			GameObject target = gameObject;
			Tweener tweener = TL.PlayFromTo("ShowScreen", target, offset, Vector3.zero);
			GameObject target2 = lastScreen.gameObject;
			Tweener t = TL.PlayTo("HideScreen", target2, -offset);
			TweenCallback action = () =>
			{
				lastScreen.SetActive(isActive: false);
			};
			t.OnComplete(action);
			_isMoveBack = false;
			showTime = ((tweener == null) ? 0f : (tweener.Duration() * 0.5f));
		}
		else
		{
			_isMoveBack = false;
			showTime = 0f;
		}
		ShowTime = showTime;
	}

	public virtual void Hide()
	{
	}
}
