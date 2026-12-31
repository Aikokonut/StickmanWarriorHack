using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace VG.Utilites
{
	public class DIContainer
	{
		public readonly struct TypeObject
		{
			public Type Type { get; }

			public object Object { get; }

			public TypeObject(Type type, object o)
			{
				Type = type;
				Object = o;
			}
		}

		private readonly Dictionary<Type, object> _objects = new Dictionary<Type, object>();

		private readonly Dictionary<Type, Dictionary<string, object>> _variants = new Dictionary<Type, Dictionary<string, object>>();

		public void Install(Type type, object obj, string id = null)
		{
			if (string.IsNullOrEmpty(id))
			{
				if (!_objects.TryAdd(type, obj))
				{
					Debug.LogWarning($"DI collection already has a type {type}");
				}
				return;
			}
			if (!_variants.ContainsKey(type))
			{
				Dictionary<Type, Dictionary<string, object>> variants = _variants;
				Dictionary<string, object> value = new Dictionary<string, object>();
				variants.Add(type, value);
			}
			if (!_variants[type].TryAdd(id, obj))
			{
				Debug.LogWarning($"DI collection already has a type {type} with id {id}");
			}
		}

		public void Install<T>(string id = null) where T : new()
		{
			Install(typeof(T), new T(), id);
		}

		public void Install<T>(T obj, string id = null)
		{
			Install(typeof(T), obj, id);
		}

		public void Install(DIContainer container)
		{
			__Rewind.Note("12 part(s) of this method were not recovered: return buffer location not recovered; Frame value used as data (%3321 Add); runtime helper Memcpy not translated; Frame value used as data (%3461 Add)");
			Dictionary<Type, object>.Enumerator enumerator = default;
			KeyValuePair<Type, object> keyValuePair = default;
			object value = null;
			Type key = null;
			Dictionary<Type, Dictionary<string, object>>.Enumerator enumerator2 = default;
			KeyValuePair<Type, Dictionary<string, object>> keyValuePair2 = default;
			Dictionary<string, object> value2 = null;
			Dictionary<string, object>.Enumerator enumerator3 = default;
			KeyValuePair<string, object> keyValuePair3 = default;
			string key2 = null;
			if (container != this)
			{
				foreach (KeyValuePair<Type, object> pair in container._objects)
					Install(pair.Key, pair.Value);

				foreach (KeyValuePair<Type, Dictionary<string, object>> pair in container._variants)
				{
					foreach (KeyValuePair<string, object> variant in pair.Value)
						Install(pair.Key, variant.Value, variant.Key);
				}

				return;
			}
			Debug.LogWarning("Can't add self");
		}

		public void AddInstaller<T>() where T : Installer, new()
		{
			AddInstaller(new T());
		}

		public void AddInstaller(Installer installer)
		{
			installer.Install(this);
		}

		public object Get(Type type, string id = null)
		{
			Dictionary<string, object> value = null;
			object value2 = null;
			object value3 = null;
			if (string.IsNullOrEmpty(id))
			{
				_objects.TryGetValue(type, out value2);
				return value2;
			}
			if (_variants.TryGetValue(type, out value))
			{
				value.TryGetValue(id, out value3);
				return value3;
			}
			return null;
		}

		public T Get<T>(string id = null)
		{
			object obj = Get(typeof(T), id);
			if (obj == null)
			{
				return default;
			}
			return (T)obj;
		}

		public void Remove(Type type, string id = null)
		{
			Dictionary<string, object> value = null;
			if (string.IsNullOrEmpty(id))
			{
				_objects.Remove(type);
			}
			else if (_variants.TryGetValue(type, out value))
			{
				value.Remove(id);
			}
		}

		public void Remove<T>(string id = null)
		{
			Remove(typeof(T), id);
		}

		public void Remove(DIContainer container)
		{
			__Rewind.Note("13 part(s) of this method were not recovered: return buffer location not recovered; Frame value used as data (%3296 Add); runtime helper Memcpy not translated; Frame value used as data (%3436 Add)");
			Exception ex = null;
			long num = 0L;
			long bits = 0L;
			long bits2 = 0L;
			long num2 = 0L;
			long bits3 = 0L;
			KeyValuePair<Type, object> keyValuePair = default;
			object value = null;
			Type key = null;
			Dictionary<Type, Dictionary<string, object>>.Enumerator enumerator = default;
			Dictionary<Type, object>.Enumerator enumerator2 = default;
			KeyValuePair<Type, Dictionary<string, object>> keyValuePair2 = default;
			Dictionary<string, object> value2 = null;
			Dictionary<string, object>.KeyCollection.Enumerator enumerator3 = default;
			if (container != this)
			{
				foreach (KeyValuePair<Type, object> pair in container._objects)
					Remove(pair.Key);

				foreach (KeyValuePair<Type, Dictionary<string, object>> pair in container._variants)
				{
					foreach (string id in pair.Value.Keys)
						Remove(pair.Key, id);
				}

				return;
			}

			Debug.LogWarning("Can't add self");
		}

		public bool Contains(Type type, string id = null)
		{
			Dictionary<string, object> value = null;
			if (string.IsNullOrEmpty(id))
			{
				return _objects.ContainsKey(type);
			}
			byte b = ((_variants.TryGetValue(type, out value) && value.ContainsKey(id)) ? ((byte)1) : ((byte)0));
			return (byte)(b & 1) != 0;
		}

		public void InjectTo(Type type, object obj)
		{
			InjectToObject(type, obj, null);
		}

		public void InjectTo<T>(T obj) where T : class
		{
			InjectToObject(typeof(T), obj, null);
		}

		public IEnumerable<TypeObject> GetObjects()
		{
			List<TypeObject> list = new List<TypeObject>();
			foreach (KeyValuePair<Type, object> pair in _objects)
			{
				list.Add(new TypeObject(pair.Key, pair.Value));
			}
			foreach (KeyValuePair<Type, Dictionary<string, object>> variants in _variants)
			{
				foreach (KeyValuePair<string, object> pair in variants.Value)
				{
					list.Add(new TypeObject(variants.Key, pair.Value));
				}
			}
			return list;
		}

		private void InjectToObject(Type type, object obj, MonoBehaviour targetMono)
		{
			long bits = 0L;
			if (obj != null)
			{
				if (type.GetCustomAttribute<InjectToAttribute>() == null)
				{
					return;
				}
				MonoBehaviour monoBehaviour;
				if (targetMono == null)
				{
					monoBehaviour = ((obj is MonoBehaviour) ? (obj as MonoBehaviour) : null);
				}
				else
				{
					monoBehaviour = targetMono;
				}
				IEnumerable<FieldInfo> fields = GetFields(type);
				foreach (FieldInfo field in fields)
				{
					InjectToAttribute customAttribute = field.GetCustomAttribute<InjectToAttribute>();
					FieldInfo fieldInfo = field;
					if (customAttribute != null)
					{
						Type fieldType = fieldInfo.FieldType;
						FieldInfo fieldInfo2 = field;
						InjectToObject(fieldType, fieldInfo2.GetValue(obj), monoBehaviour);
						continue;
					}
					InjectAttribute customAttribute2 = fieldInfo.GetCustomAttribute<InjectAttribute>();
					FieldInfo fieldInfo3 = field;
					if (customAttribute2 != null)
					{
						InjectToField(fieldInfo3, obj, Get(fieldInfo3.FieldType, customAttribute2.Id));
						continue;
					}
					InjectComponentAttribute attr = fieldInfo3.GetCustomAttribute<InjectComponentAttribute>();
					if (attr == null || monoBehaviour == null)
					{
						continue;
					}
					FieldInfo fieldInfo4 = field;
					Component value;
					if (attr.OnlyFromSelf)
					{
						Component component = monoBehaviour.GetComponent(fieldInfo4.FieldType);
						value = component;
					}
					else
					{
						Component[] componentsInChildren = monoBehaviour.GetComponentsInChildren(fieldInfo4.FieldType, includeInactive: true);
						value = null;
						if (string.IsNullOrEmpty(attr.Name))
						{
							if (componentsInChildren.Length == 1)
							{
								value = componentsInChildren[0];
							}
							else
							{
								for (int i = 0; i < componentsInChildren.Length; i++)
								{
									Component c = componentsInChildren[i];
									if (Compare(c.name, field.Name))
									{
										value = c;
										break;
									}
								}
							}
						}
						else
						{
							for (int i = 0; i < componentsInChildren.Length; i++)
							{
								Component c = componentsInChildren[i];
								if (c.name.Equals(attr.Name))
								{
									value = c;
									break;
								}
							}
						}
					}
					InjectToField(field, obj, value);
				}
				IEnumerable<MethodInfo> methods = GetMethods(type);
				{
					foreach (MethodInfo item in methods)
					{
						if (item.GetCustomAttribute<InjectAttribute>() == null)
						{
							continue;
						}
						ParameterInfo[] parameters = item.GetParameters();
						object[] array = new object[parameters.Length];
						if (parameters.Length >= 1)
						{
							long num = 0L;
							while (true)
							{
								ParameterInfo parameterInfo = parameters[num];
								InjectAttribute customAttribute3 = parameterInfo.GetCustomAttribute<InjectAttribute>();
								Type parameterType = parameterInfo.ParameterType;
								string id = customAttribute3?.Id;
								object obj2 = Get(parameterType, id);
								if (obj2 != null)
								{
									Type parameterType2 = parameterInfo.ParameterType;
									string id2 = customAttribute3?.Id;
									array[num] = Get(parameterType2, id2);
								}
								else
								{
									Type parameterType3 = parameterInfo.ParameterType;
									Debug.LogWarning($"Can't inject {parameterType3} to {obj} {parameterInfo.Name}");
								}
								long num2 = num + 1L;
								if (num + 1 >= parameters.Length)
								{
									break;
								}
								num = num2;
							}
						}
						item.Invoke(obj, array);
					}
					return;
				}
			}
			Debug.LogWarning($"Can't inject to {type}, object is null");
		}

		private static IEnumerable<FieldInfo> GetFields(Type type)
		{
			if (type == null)
			{
				return Array.Empty<FieldInfo>();
			}
			FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			return fields.Union(GetFields(type.BaseType));
		}

		private static IEnumerable<MethodInfo> GetMethods(Type type)
		{
			if (type == null)
			{
				return Array.Empty<MethodInfo>();
			}
			MethodInfo[] methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			return methods.Union(GetMethods(type.BaseType));
		}

		private static void InjectToField(FieldInfo field, object obj, object value)
		{
			if (value != null)
			{
				field.SetValue(obj, value);
				return;
			}
			Type fieldType = field.FieldType;
			Debug.LogWarning($"Can't inject {fieldType} to {obj} {field.Name}");
		}

		private static bool Compare(string string1, string string2)
		{
			if (string1 == null || string2 == null)
			{
				return false;
			}
			int i = 0;
			int j = 0;
			while (i < string1.Length && j < string2.Length)
			{
				char c = string1[i];
				char c2 = string2[j];
				if (c == '_' || c == ' ')
				{
					i++;
					continue;
				}
				if (c2 == '_' || c2 == ' ')
				{
					j++;
					continue;
				}
				if (char.ToLower(c) != char.ToLower(c2))
				{
					return false;
				}
				i++;
				j++;
			}
			while (i < string1.Length && (string1[i] == '_' || string1[i] == ' '))
			{
				i++;
			}
			while (j < string2.Length && (string2[j] == '_' || string2[j] == ' '))
			{
				j++;
			}
			return i == string1.Length && j == string2.Length;
		}
	}
}
