using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VG.Utilites;

public class RPGLevelIcon : MonoBehaviour
{
	[SerializeField]
	private Button _levelButton;

	[SerializeField]
	private Text _nameText;

	[SerializeField]
	private GameObject _locked;

	private int _index;

	private void Start()
	{
		Button.ButtonClickedEvent onClick = _levelButton.onClick;
		UnityAction call = () =>
		{
			App.CurrentLevel = _index;
			SceneManager.LoadScene(2);
		};
		onClick.AddListener(call);
	}

	public void SetIcon(int index)
	{
		Text nameText = _nameText;
		_index = index;
		string text = (index + 1).ToString();
		nameText.text = text;
		_locked.SetActive(BaseGameData<PlayerData>.Cached.RPGOpenedLevel < _index);
		_levelButton.interactable = _index <= BaseGameData<PlayerData>.Cached.RPGOpenedLevel;
		if (!_levelButton.interactable)
		{
			Text nameText2 = _nameText;
			nameText2.color = new Color(0.25f, 0.25f, 0.25f);
		}
	}
}
