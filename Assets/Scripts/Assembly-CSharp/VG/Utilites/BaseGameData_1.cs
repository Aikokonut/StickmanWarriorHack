using System;
using UnityEngine;

namespace VG.Utilites
{
	[Serializable]
	public abstract class BaseGameData<T> : BaseGameData where T : BaseGameData, new()
	{
		private static Action<T, byte[]> _onSaveAction;

		private static bool _isSaving;

		public static bool IsInited { get; private set; }

		public static string FileName { get; private set; }

		public static T Cached { get; private set; }

		public static void Init(string fileName = null, Action<T, byte[]> onSaveAction = null)
		{
			if (!IsInited)
			{
				IsInited = true;
				string fileName2;
				if (string.IsNullOrEmpty(fileName))
				{
					Type typeFromHandle = typeof(T);
					string text = typeFromHandle.Name + ".gd";
					fileName2 = text;
				}
				else
				{
					fileName2 = fileName;
				}
				FileName = fileName2;
				_onSaveAction = onSaveAction;
				if (!GameDataService.IsDataExists(FileName))
				{
					T data = new T();
					GameDataService.SaveData(data, FileName);
				}
				T val = GameDataService.LoadData<T>(FileName);
				T val2;
				if (val == null)
				{
					val2 = new T();
				}
				else
				{
					val2 = val;
				}
				if (val2.CheckProperties())
				{
					GameDataService.SaveData(val2, FileName);
				}
				Cached = val2;
			}
		}

		public static void Save(Action<T> dataAction)
		{
			if (IsInited)
			{
				if (_isSaving)
				{
					Type typeFromHandle = typeof(T);
					Debug.LogError(typeFromHandle.Name + " is already saving!");
					return;
				}
				T val = Load();
				_isSaving = true;
				dataAction?.Invoke(val);
				val.CheckSave();
				_isSaving = false;
				Save(val);
			}
		}

		public static void Save(T data)
		{
			if (!IsInited)
			{
				return;
			}
			if (_isSaving)
			{
				Type typeFromHandle = typeof(T);
				Debug.LogError(typeFromHandle.Name + " is already saving!");
				return;
			}
			_isSaving = true;
			byte[] arg = GameDataService.SaveData(data, FileName);
			Cached = data;
			if (_onSaveAction != null)
			{
				Action<T, byte[]> onSaveAction = _onSaveAction;
				onSaveAction(data, arg);
			}
			_isSaving = false;
		}

		public static T Load()
		{
			if (IsInited)
			{
				return GameDataService.LoadData<T>(FileName);
			}
			return null;
		}

		public static void Clear()
		{
			if (IsInited)
			{
				T data = new T();
				data.CheckProperties();
				Save(data);
			}
		}
	}
}
