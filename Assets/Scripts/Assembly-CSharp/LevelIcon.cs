using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VG.Utilites;

public class LevelIcon : MonoBehaviour
{
	[SerializeField]
	private Image _back1;

	[SerializeField]
	private Image _back2;

	[SerializeField]
	private Image _star1;

	[SerializeField]
	private Image _star2;

	[SerializeField]
	private Image _star3;

	[SerializeField]
	private Text _text;

	[SerializeField]
	private Button _button;

	private int _index;

	private bool[] _stars;

	private bool _isCoop;

	private void Awake()
	{
		Button.ButtonClickedEvent onClick = _button.onClick;
		UnityAction call = () =>
		{
			App.CurrentLevel = _index;
			SceneManager.LoadScene(2);
		};
		onClick.AddListener(call);
	}

	public void Set(bool isCoop, int index)
	{
		_isCoop = isCoop;
		Text text = _text;
		_index = index;
		string text2 = (index + 1).ToString();
		text.text = text2;
		int num = ((!_isCoop) ? BaseGameData<PlayerData>.Cached.OpenedCampaign : BaseGameData<PlayerData>.Cached.OpenedCoopCampaign);
		int num2 = num;
		int num3 = ((!_isCoop) ? BaseGameData<PlayerData>.Cached.OpenedLevel : BaseGameData<PlayerData>.Cached.OpenedCoopLevel);
		_button.interactable = !((num2 <= App.CurrentCampaign) & (num3 < index));
		_star1.gameObject.SetActive(_button.interactable);
		_star2.gameObject.SetActive(_button.interactable);
		_star3.gameObject.SetActive(_button.interactable);
		Image back = _back1;
		if (_button.interactable)
		{
			back.SetColorA(1f);
			_back2.SetColorA(1f);
			Image star = _star3;
			Image star2 = _star1;
			Image star3 = _star2;
			star.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
			star3.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
			star2.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
			bool[] stars;
			if (_isCoop)
			{
				bool[] coopLevelStars = BaseGameData<PlayerData>.Cached.GetCoopLevelStars(App.CurrentCampaign, _index);
				stars = coopLevelStars;
			}
			else
			{
				bool[] levelStars = BaseGameData<PlayerData>.Cached.GetLevelStars(App.CurrentCampaign, _index);
				stars = levelStars;
			}
			_stars = stars;
			bool[] stars2 = _stars;
			bool[] array;
			if (stars2[0])
			{
				Image star4 = _star1;
				star4.color = new Color(1f, 1f, 1f);
				array = _stars;
			}
			else
			{
				array = stars2;
			}
			bool[] array2;
			if (array[1])
			{
				Image star5 = _star2;
				star5.color = new Color(1f, 1f, 1f);
				array2 = _stars;
			}
			else
			{
				array2 = array;
			}
			if (array2[2])
			{
				Image star6 = _star3;
				star6.color = new Color(1f, 1f, 1f);
			}
		}
		else
		{
			back.SetColorA(0.5f);
			_back2.SetColorA(0.5f);
		}
	}
}
