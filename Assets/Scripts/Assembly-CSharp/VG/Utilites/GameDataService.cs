using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using UnityEngine;

namespace VG.Utilites
{
	public static class GameDataService
	{
		private static readonly BinaryFormatter _formatter;

		private static bool _wasSerialize;

		public static SerializationBinder FormatterBinder
		{
			get
			{
				return _formatter.Binder;
			}
			set
			{
				_formatter.Binder = value;
			}
		}

		public static byte[] Serialize<T>(T data) where T : class
		{
			if (data != null)
			{
				MemoryStream memoryStream = new MemoryStream();
				byte[] result;
				using (MemoryStream memoryStream2 = memoryStream)
				{
					try
					{
						_formatter.Serialize(memoryStream2, data);
						_wasSerialize = true;
						byte[] array = new byte[(int)memoryStream2.Length];
						memoryStream2.Position = 0L;
						memoryStream2.Read(array, 0, array.Length);
						string s = Convert.ToBase64String(array);
						Encoding uTF = Encoding.UTF8;
						byte[] bytes = uTF.GetBytes(s);
						Array.Reverse(bytes);
						result = bytes;
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						result = null;
					}
				}
				return result;
			}
			return null;
		}

		public static T Deserialize<T>(byte[] bytes) where T : class
		{
			__Rewind.Note("1 part(s) of this method were not recovered: which instantiation of GameDataService.Serialize is called was not recovered (its code is shared by every instantiation over classes)");
			if (bytes != null && bytes.Length != 0)
			{
				MemoryStream memoryStream = new MemoryStream();
				T result;
				using (MemoryStream memoryStream2 = memoryStream)
				{
					try
					{
						Array.Reverse(bytes);
						Encoding uTF = Encoding.UTF8;
						byte[] array = Convert.FromBase64String(uTF.GetString(bytes));
						memoryStream2.Write(array, 0, array.Length);
						memoryStream2.Position = 0L;
						T val = _formatter.Deserialize(memoryStream2) as T;
						if (!_wasSerialize)
						{
							Serialize((object)val);
							result = val;
						}
						else
						{
							result = val;
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						result = null;
					}
				}
				return result;
			}
			return null;
		}

		public static byte[] SaveData<T>(T data, string filename) where T : class
		{
			__Rewind.Note("1 part(s) of this method were not recovered: which instantiation of GameDataService.Serialize is called was not recovered (its code is shared by every instantiation over classes)");
			byte[] array = Serialize((object)data);
			if (array != null)
			{
				string savePath = GetSavePath(filename);
				FileStream fileStream = new FileStream(savePath, FileMode.Create);
				int num;
				using (fileStream)
				{
					try
					{
						fileStream.Write(array, 0, array.Length);
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						num = 1;
						goto end_IL_002e;
					}
					num = 0;
				end_IL_002e:;
				}
				return (num == 0) ? array : null;
			}
			return null;
		}

		public static T LoadData<T>(string filename) where T : class
		{
			if (IsDataExists(filename))
			{
				string savePath = GetSavePath(filename);
				FileStream fileStream = new FileStream(savePath, FileMode.Open);
				T result;
				using (FileStream fileStream2 = fileStream)
				{
					T val;
					try
					{
						byte[] array = new byte[(int)fileStream.Length];
						fileStream2.Read(array, 0, array.Length);
						val = Deserialize<T>(array);
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						result = null;
						goto end_IL_0020;
					}
					result = val;
				end_IL_0020:;
				}
				return result;
			}
			return null;
		}

		public static bool DeleteData(string filename)
		{
			if (IsDataExists(filename))
			{
				try
				{
					File.Delete(GetSavePath(filename));
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
					goto IL_002c;
				}
				return true;
			}
			goto IL_002c;
		IL_002c:
			return false;
		}

		public static bool IsDataExists(string filename)
		{
			return File.Exists(GetSavePath(filename));
		}

		private static string GetSavePath(string name)
		{
			return Path.Combine(Application.persistentDataPath, name);
		}

		static GameDataService()
		{
			BinaryFormatter formatter = new BinaryFormatter();
			_formatter = formatter;
		}
	}
}
