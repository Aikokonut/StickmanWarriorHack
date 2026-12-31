using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

[RequireComponent(typeof(TextMesh))]
public class FlyingText : MonoBehaviour
{
	public float LifeTime = 1f;

	public float MoveSpeed = 1f;

	public float MoveTime = 0.5f;

	public float FadeDelay = 0.5f;

	private SpriteRenderer _sprite;

	public TextMesh TextMesh { get; private set; }

	private void Awake()
	{
		TextMesh = GetComponent<TextMesh>();
		_sprite = GetComponentInChildren<SpriteRenderer>();
	}

	private void Start()
	{
		gameObject.transform.DOMoveY(MoveSpeed, MoveTime).SetRelative();
		DOGetter<Color> getter = () => TextMesh.color;
		DOSetter<Color> setter = (Color c) =>
		{
			TextMesh.color = c;
		};
		TweenerCore<Color, Color, ColorOptions> t = DOTween.ToAlpha(getter, setter, 0f, LifeTime * 3f - FadeDelay).SetDelay(FadeDelay).SetEase(Ease.OutExpo);
		TweenCallback action = () =>
		{
			Object.Destroy(gameObject);
		};
		t.OnComplete(action);
		if (_sprite != null)
		{
			_sprite.DOFade(0f, LifeTime * 3f - FadeDelay).SetDelay(FadeDelay).SetEase(Ease.OutExpo);
		}
	}
}
