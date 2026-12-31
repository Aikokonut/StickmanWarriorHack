using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using VG.Utilites;

public class RPGLevelSelectScreen : MyScreen
{
	[SerializeField]
	private RPGLevelIcon _levelIconPrefab;

	[SerializeField]
	private Transform _parent;

	[SerializeField]
	private Vector2 _scrollZone;

	[SerializeField]
	private ScrollRect _scroll;

	private readonly List<RPGLevelIcon> _levelsIcons = new List<RPGLevelIcon>();

	private RPGLevelIcon _selected;

	private bool _isDragged;

	protected override void Awake()
	{
		base.Awake();
		ScrollRect.ScrollRectEvent onValueChanged = _scroll.onValueChanged;
		UnityAction<Vector2> call = (Vector2 pos) =>
		{
			foreach (RPGLevelIcon icon in _levelsIcons)
			{
				Transform transform = icon.transform;
				float num4 = 1f - Math.Abs(transform.position.x / 100f);
				float num5 = ((!(num4 < 0.5f)) ? ((!(1f < num4)) ? num4 : 1f) : 0.5f);
				transform.localScale = new Vector3(num5, num5, num5);
			}
			if (!Input.GetMouseButton(0))
			{
				ScrollRect scroll = _scroll;
				if (!(200f < Math.Abs(scroll.velocity.x)) && _isDragged)
				{
					_isDragged = false;
					scroll.velocity = Vector2.zero;
					Func<RPGLevelIcon, float> keySelector = (RPGLevelIcon c) =>
					{
						Vector3 localPosition = _parent.transform.localPosition;
						Vector3 localPosition2 = c.transform.localPosition;
						return Math.Abs(localPosition.x + localPosition2.x);
					};
					_selected = _levelsIcons.OrderBy(keySelector).First();
					GameObject target = _parent.gameObject;
					float num6 = 0f - _selected.transform.localPosition.x;
					TL.PlayTo("CenterScroll", target, num6);
				}
			}
		};
		onValueChanged.AddListener(call);
		for (int num = 0; App.RPGLevels.Count > num; num++)
		{
			RPGLevelIcon rPGLevelIcon = UnityEngine.Object.Instantiate(_levelIconPrefab, _parent);
			rPGLevelIcon.SetIcon(num);
			_levelsIcons.Add(rPGLevelIcon);
			if (num == BaseGameData<PlayerData>.Cached.RPGLastLevel)
			{
				_selected = rPGLevelIcon;
			}
		}
	}

	private void Start()
	{
		Canvas.ForceUpdateCanvases();
		Transform transform = _parent.transform;
		Vector3 localPosition = _selected.transform.localPosition;
		Vector3 localPosition2 = _parent.transform.localPosition;
		Vector3 localPosition3 = _parent.transform.localPosition;
		Vector3 localPosition4 = new Vector3(0f - localPosition.x, localPosition2.y, localPosition3.z);
		transform.localPosition = localPosition4;
	}

	private void Update()
	{
		if (!Input.GetMouseButtonDown(0))
		{
			return;
		}
		Vector3 position = transform.position;
		float x = _scrollZone.x;
		Vector3 position2 = transform.position;
		float x2 = _scrollZone.x;
		float y = _scrollZone.y;
		Camera main = Camera.main;
		Vector3 mousePosition = Input.mousePosition;
		float num = position.x - x * 0.5f;
		Vector3 vector = main.ScreenToWorldPoint(mousePosition);
		if (num <= vector.x && vector.x < num + x2)
		{
			float num2 = position2.y - y * 0.5f;
			if (num2 <= vector.y && vector.y < y + num2)
			{
				_isDragged = true;
			}
		}
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = new Color(0f, 0f, 1f);
		Vector3 position = transform.position;
		Vector3 size = new Vector3(_scrollZone.x, _scrollZone.y);
		Gizmos.DrawWireCube(position, size);
	}
}
