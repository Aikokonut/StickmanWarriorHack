using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VG.Utilites;

public class First : MonoBehaviour
{
	[SerializeField]
	private Image _vg;

	[SerializeField]
	private Image _vgBack;

	private void Start()
	{
		App.Init();
		Image vg = _vg;
		int fade = 1;
		int duration = 2;
		vg.gameObject.SetActive(value: true);
		_vgBack.gameObject.SetActive(value: true);
		Time.timeScale = 1f;
		_vg.SetColorA(0f);
		TweenerCore<Color, Color, ColorOptions> t = _vg.DOFade(1f, fade).SetEase(Ease.Linear).SetDelay((float)fade * 0.5f);
		TweenCallback action = () =>
		{
			TweenerCore<Color, Color, ColorOptions> t2 = _vg.DOFade(0f, fade).SetEase(Ease.OutExpo).SetDelay(duration);
			TweenCallback action2 = () =>
			{
				SceneManager.LoadScene(1);
			};
			t2.OnComplete(action2);
		};
		t.OnComplete(action);
		Transform target = _vg.transform;
		float x = Vector3.one.x;
		float y = Vector3.one.y;
		Vector3 endValue = new Vector3(x * 1.05f, y * 1.05f, Vector3.one.z * 1.05f);
		target.DOScale(endValue, fade + duration).SetEase(Ease.Linear).SetDelay((float)fade * 0.5f);
	}
}
