using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public class MusicBox : MonoBehaviour
{
	[SerializeField]
	private AudioClip[] _tracks;

	[SerializeField]
	private CanvasGroup _logo;

	[SerializeField]
	private Text _text;

	private List<int> _indexes = new List<int>();

	private AudioSource _audioSource;

	private void Awake()
	{
		_audioSource = GetComponent<AudioSource>();
		_logo.alpha = 0f;
	}

	private void Update()
	{
		if (_audioSource.isPlaying)
		{
			return;
		}
		if (_indexes.Count == 0)
		{
			for (int i = 0; i < _tracks.Length; i++)
			{
				_indexes.Add(i);
			}
			for (int i = 0; i < _indexes.Count; i++)
			{
				int swapIndex = Random.Range(i, _indexes.Count);
				int current = _indexes[i];
				_indexes[i] = _indexes[swapIndex];
				_indexes[swapIndex] = current;
			}
		}
		_audioSource.clip = _tracks[_indexes[0]];
		_indexes.RemoveAt(0);
		_audioSource.Play();
		_text.text = _audioSource.clip.name;
		_logo.DOFade(1f, 0.5f).SetUpdate(isIndependentUpdate: true).OnComplete(() =>
		{
			_logo.DOFade(0f, 0.5f).SetUpdate(isIndependentUpdate: true).SetDelay(2f);
		});
	}
}
