using UnityEngine;
using UnityEngine.UI;
using VG.Utilites;

public class Reward : MonoBehaviour
{
	[SerializeField]
	private Image _image;

	[SerializeField]
	private Text _coinsText;

	[SerializeField]
	private Text _daysText;

	public int Day;

	public bool IsEnabled;

	private void Start()
	{
		Text coinsText = _coinsText;
		int num = App.DailyRewards[Day + -1];
		string text = num.ToString();
		coinsText.text = text;
		Text daysText = _daysText;
		string text2 = Day.ToString();
		string text3 = text2 + " " + Sl.GetValue("day");
		daysText.text = text3;
		if (!IsEnabled)
		{
			Text daysText2 = _daysText;
			Image image = _image;
			Text coinsText2 = _coinsText;
			daysText2.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
			coinsText2.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
			image.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
		}
	}
}
