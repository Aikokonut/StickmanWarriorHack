using UnityEngine;

namespace VG.Utilites
{
	[AddComponentMenu("")]
	public abstract class SlItem : MonoBehaviour
	{
		[SerializeField]
		private string _key;

		[SerializeField]
		private bool _autoSetKeyValue = true;

		[SerializeField]
		private SLTextCase _textCase;

		public string LocalizationKey => _key;

		private void Awake()
		{
			if (enabled && _autoSetKeyValue)
			{
				SetValue(_key);
			}
			Sl.AddItem(this);
		}

		private void OnDestroy()
		{
			Sl.RemoveItem(this);
		}

		public void SetValue(string key)
		{
			_key = key;
			string value = Sl.GetValue(_key, _textCase);
			Set(value);
		}

		protected abstract void Set(string text);
	}
}
