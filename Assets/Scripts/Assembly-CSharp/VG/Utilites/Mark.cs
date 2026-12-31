using System;
using UnityEngine;
using UnityEngine.UI;

namespace VG.Utilites
{
	public class Mark : MonoBehaviour
	{
		[SerializeField]
		private string _name;

		[SerializeField]
		private GameObject _mark;

		[SerializeField]
		[Optional]
		private Text _markCount;

		public string Name
		{
			get
			{
				return _name;
			}
			set
			{
				_name = value;
				Check();
			}
		}

		public bool IsChecked => 0 < CheckedCount;

		public int CheckedCount { get; private set; }

		protected virtual void Awake()
		{
			Action<string, int> value = OnMarkChanged;
			MarksManager.MarkChanged += value;
			_mark.SetActive(value: false);
		}

		protected virtual void OnEnable()
		{
			Check();
		}

		protected virtual void OnDestroy()
		{
			Action<string, int> value = OnMarkChanged;
			MarksManager.MarkChanged -= value;
		}

		public void Clear()
		{
			if (CheckedCount >= 1)
			{
				MarksManager.ClearMark(_name);
			}
		}

		protected virtual void Changed(int count)
		{
			int num = count;
			_mark.SetActive(0 < count);
			if (_markCount != null)
			{
				Text markCount = _markCount;
				string text = num.ToString();
				markCount.text = text;
			}
		}

		private void Check()
		{
			int markCount = MarksManager.GetMarkCount(_name);
			if (CheckedCount != markCount)
			{
				CheckedCount = markCount;
				Changed(markCount);
			}
		}

		private void OnMarkChanged(string markName, int count)
		{
			if (markName == _name)
			{
				Check();
			}
		}
	}
}
