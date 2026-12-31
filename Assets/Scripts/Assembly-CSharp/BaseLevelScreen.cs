using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using VG.Utilites;

public abstract class BaseLevelScreen : MyScreen
{
	[SerializeField]
	private LevelIcon _levelIconPrefab;

	[SerializeField]
	private int _columns = 5;

	[SerializeField]
	private int _rows = 3;

	[SerializeField]
	private float _elementSize = 1f;

	[SerializeField]
	private Text _campaignName;

	[SerializeField]
	private GameObject _random;

	[SerializeField]
	private Button _randomStartButton;

	[SerializeField]
	private Transform _parent;

	[SerializeField]
	protected ValueField _difficulty;

	[SerializeField]
	protected ValueField _p1Stickman;

	[SerializeField]
	protected ValueField _p1Left;

	[SerializeField]
	protected ValueField _p1Right;

	private SortedGameObjectsPool<LevelIcon> _levelIconsPool;

	protected abstract SortedList<int, Campaign> Campaigns { get; }

	protected override void Awake()
	{
		base.Awake();
		Button.ButtonClickedEvent onClick = _randomStartButton.onClick;
		UnityAction call = RandomStartButtonOnClicked;
		onClick.AddListener(call);
		LevelIcon levelIconPrefab = _levelIconPrefab;
		SortedGameObjectsPool<LevelIcon> levelIconsPool = new SortedGameObjectsPool<LevelIcon>(levelIconPrefab);
		_levelIconsPool = levelIconsPool;
	}

	protected override void OnDrawGizmos()
	{
		base.OnDrawGizmos();
		Gizmos.color = new Color(1f, 1f, 1f, 0.1f);
		Vector3 position = transform.position;
		Quaternion rotation = transform.rotation;
		Vector3 lossyScale = transform.lossyScale;
		Matrix4x4 matrix = Matrix4x4.TRS(position, rotation, lossyScale);
		Gizmos.matrix = matrix;
		int columns = _columns;
		if (columns < 1)
		{
			return;
		}
		int rows = _rows;
		float elementSize = _elementSize;
		float num = (0f - elementSize * (float)columns) * 0.5f;
		float num2 = elementSize * (float)rows * 0.5f;
		int num3 = rows;
		int num4 = 0;
		int num5 = columns;
		while (true)
		{
			int num9;
			int num10;
			if (num3 >= 1)
			{
				float num6 = (float)num4 + 0.5f;
				int num7 = 0;
				int rows2;
				while (true)
				{
					float elementSize2 = _elementSize;
					Gizmos.DrawWireCube(new Vector3(num + num6 * elementSize2, num2 - ((float)num7 + 0.5f) * elementSize2), new Vector3(elementSize2, elementSize2));
					rows2 = _rows;
					int num8 = num7 + 1;
					if (num8 >= rows2)
					{
						break;
					}
					num7 = num8;
				}
				num9 = _columns;
				num10 = rows2;
			}
			else
			{
				num9 = num5;
				num10 = num3;
			}
			int num11 = num4 + 1;
			if (num11 >= num9)
			{
				break;
			}
			num3 = num10;
			num4 = num11;
			num5 = num9;
		}
	}

	private void OnDestroy()
	{
		_randomStartButton.onClick.RemoveAllListeners();
	}

	public override void Show(object data)
	{
		base.Show(data);
		int currentCampaign = App.CurrentCampaign;
		_random.SetActive(currentCampaign == -1);
		_parent.gameObject.SetActive(currentCampaign != -1);
		if (currentCampaign == -1)
		{
			_campaignName.text = Sl.GetValue("Random").ToUpper();
			return;
		}
		Campaign campaign = Campaigns[currentCampaign];
		_campaignName.text = Sl.GetValue(campaign.Name).ToUpper();
		_levelIconsPool.PutAll();
		int rows = _rows;
		if (rows < 1)
		{
			return;
		}
		int columns = _columns;
		float elementSize = _elementSize;
		float startY = elementSize * (float)rows * 0.5f;
		float startX = (0f - elementSize * (float)columns) * 0.5f;
		int levelCount = campaign.Levels.Count;
		for (int row = 0; row < rows; row++)
		{
			for (int column = 0; column < columns; column++)
			{
				int levelIndex = column + row * columns;
				if (levelIndex >= levelCount)
				{
					return;
				}
				LevelIcon levelIcon = _levelIconsPool.Get(_parent);
				levelIcon.Set(App.IsCooperative, levelIndex);
				Transform iconTransform = levelIcon.transform;
				Vector3 localPosition = new Vector3(startX + ((float)column + 0.5f) * elementSize, startY - ((float)row + 0.5f) * elementSize, 0f);
				iconTransform.localPosition = localPosition;
				Tweener tween = TL.Play("ScaleComponent", levelIcon.gameObject);
				if (tween != null)
				{
					tween.SetDelay(Random.Range(0f, 0.15f) + 0.1f);
				}
			}
		}
	}

	protected abstract void RandomStartButtonOnClicked();
}
