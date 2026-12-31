using UnityEngine;
using UnityEngine.UI;

public class StarDesc : MonoBehaviour
{
	public bool _isCompleted;

	[SerializeField]
	public Image _icon;

	[SerializeField]
	public Text _desc;

	[SerializeField]
	public GameObject _line;

	public string Desc
	{
		get
		{
			Text desc = _desc;
			return desc.text;
		}
		set
		{
			Text desc = _desc;
			desc.text = value;
		}
	}

	public bool IsCompleted
	{
		get
		{
			return _isCompleted;
		}
		set
		{
			Text desc = _desc;
			_isCompleted = value;
			Image icon = _icon;
			float num = ((!value) ? 1f : 0.5f);
			desc.color = new Color(num, num, num, num);
			icon.color = new Color(num, num, num, num);
			_line.gameObject.SetActive(_isCompleted);
		}
	}
}
