using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class Pulsation : MonoBehaviour
{
	[SerializeField]
	private float _visibleTime = 1f;

	[SerializeField]
	private float _invisibleTime = 1f;

	private Text _text;

	private float _startTime;

	private void Awake()
	{
		long bits = 0L;
		GetComponent<Text>();
		_text = __Rewind.Reference<Text>(bits);
		_startTime = Time.realtimeSinceStartup;
	}

	private void Update()
	{
		bool flag = _text.enabled;
		float num = Time.realtimeSinceStartup - _startTime;
		Text text;
		byte b;
		if (flag)
		{
			if (num < _visibleTime)
			{
				return;
			}
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			text = _text;
			_startTime = realtimeSinceStartup;
			b = 0;
		}
		else
		{
			if (num < _invisibleTime)
			{
				return;
			}
			float realtimeSinceStartup2 = Time.realtimeSinceStartup;
			text = _text;
			_startTime = realtimeSinceStartup2;
			b = 1;
		}
		text.enabled = b != 0;
	}
}
