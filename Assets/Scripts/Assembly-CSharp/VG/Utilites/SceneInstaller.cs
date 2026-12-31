using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace VG.Utilites
{
	[DefaultExecutionOrder(-1000)]
	[DisallowMultipleComponent]
	public sealed class SceneInstaller : MonoBehaviour
	{
		private static bool _inited;

		[SerializeField]
		private string[] _resourcesPaths;

		private readonly DIContainer _container = new DIContainer();

		private readonly List<DIContainer.TypeObject> _monoInjects = new List<DIContainer.TypeObject>();

		private void Awake()
		{
			if (_inited)
			{
				Debug.LogWarning("Deleted duplicated SceneInstaller " + name);
				UnityEngine.Object.Destroy(gameObject);
				return;
			}
			_inited = true;
			InstallSceneObjects();
			string[] resourcesPaths = _resourcesPaths;
			if (resourcesPaths != null && resourcesPaths.Length != 0)
			{
				foreach (string path in resourcesPaths.Distinct())
				{
					InstallPrefabs(path);
					InstallScriptables(path);
				}
				Resources.UnloadUnusedAssets();
			}
			DI.Container.Install(_container);
			foreach (DIContainer.TypeObject current2 in _container.GetObjects())
			{
				DI.Container.InjectTo(current2.Type, current2.Object);
			}
			foreach (DIContainer.TypeObject inject in _monoInjects)
			{
				DI.Container.InjectTo(inject.Type, inject.Object);
			}
			_monoInjects.Clear();
		}

		private void OnDestroy()
		{
			DI.Container.Remove(_container);
		}

		private void Install(Type type, object obj, string id)
		{
			_container.Install(type, obj, id);
		}

		private void InstallMono(Type type, UnityEngine.Object obj)
		{
			if ((object)obj == null || !(obj is ComponentsInstaller) || !(obj is ComponentsInstaller))
			{
				InstallMonoAttribute customAttribute = type.GetCustomAttribute<InstallMonoAttribute>();
				if (customAttribute == null)
				{
					return;
				}
				string id;
				if (customAttribute.IdFromName)
				{
					string text = obj.name;
					id = text;
				}
				else
				{
					id = null;
				}
				InstallType type2 = customAttribute.Type;
				if (InstallType.Factory >= type2)
				{
					DIContainer container;
					Type type4;
					object obj4;
					if (type2 != InstallType.Instance)
					{
						if (type2 != InstallType.Factory)
						{
							return;
						}
						Type typeFromHandle = typeof(Factory<>);
						Type type3 = typeFromHandle.MakeGenericType(type);
						ConstructorInfo constructor = type3.GetConstructor(new Type[1] { type });
						object obj3;
						if ((object)constructor != null)
						{
							object obj2 = constructor.Invoke(new object[1] { obj });
							if ((object)this == null)
							{
								goto IL_02e4;
							}
							obj3 = obj2;
						}
						else
						{
							obj3 = null;
						}
						container = _container;
						type4 = type3;
						obj4 = obj3;
					}
					else
					{
						container = _container;
						type4 = type;
						obj4 = obj;
					}
					container.Install(type4, obj4, id);
					return;
				}
				RuntimeTypeHandle handle;
				switch (type2)
				{
				case InstallType.SortedPoolFactory:
					handle = typeof(SortedPoolFactory<>).TypeHandle;
					break;
				case InstallType.PoolFactory:
					handle = typeof(PoolFactory<>).TypeHandle;
					break;
				default:
					return;
				}
				Type typeFromHandle2 = Type.GetTypeFromHandle(handle);
				Type type5 = typeFromHandle2.MakeGenericType(type);
				ConstructorInfo constructor2 = type5.GetConstructor(new Type[3]
				{
					type,
					typeof(int),
					typeof(int)
				});
				object obj6;
				if ((object)constructor2 != null)
				{
					object[] array = new object[3] { obj, null, null };
					int poolInitSize = customAttribute.PoolInitSize;
					array[1] = poolInitSize;
					int poolMaxSize = customAttribute.PoolMaxSize;
					array[2] = poolMaxSize;
					object obj5 = constructor2.Invoke(array);
					if ((object)this == null)
					{
						goto IL_02e4;
					}
					obj6 = obj5;
				}
				else
				{
					obj6 = null;
				}
				_container.Install(type5, obj6, id);
				return;
			}
			Component[] installs = (Component[])((ComponentsInstaller)obj).Installs;
			foreach (Component item in (IEnumerable<Component>)installs)
			{
				Type type6 = item.GetType();
				string id2;
				switch (((ComponentsInstaller)obj)._idType)
				{
				case ComponentsInstaller.IdType.FromName:
				{
					string text2 = obj.name;
					id2 = text2;
					break;
				}
				case ComponentsInstaller.IdType.Custom:
					id2 = ((ComponentsInstaller)obj)._id;
					break;
				default:
					id2 = null;
					break;
				}
				_container.Install(type6, item, id2);
			}
			return;
			IL_02e4:
			throw new NullReferenceException();
		}

		private void InstallSceneObjects()
		{
			MonoBehaviour[] array = UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None);
			if (array.Length < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				MonoBehaviour monoBehaviour = array[num];
				Type type = monoBehaviour.GetType();
				InstallMono(type, monoBehaviour);
				if (monoBehaviour is MonoInstaller installer)
				{
					installer.Install(_container);
				}
				if (type.GetCustomAttribute<InjectToAttribute>() != null)
				{
					_monoInjects.Add(new DIContainer.TypeObject(type, monoBehaviour));
				}
				int num2 = num + 1;
				if (num2 >= array.Length)
				{
					break;
				}
				num = num2;
			}
		}

		private void InstallPrefabs(string path)
		{
			GameObject[] source = Resources.LoadAll<GameObject>(path + "/");
			Func<GameObject, IEnumerable<MonoBehaviour>> selector = (GameObject go) => go.GetComponents<MonoBehaviour>();
			IEnumerable<MonoBehaviour> enumerable = source.SelectMany(selector);
			foreach (MonoBehaviour item in enumerable)
			{
				InstallMono(item.GetType(), item);
			}
		}

		private void InstallScriptables(string path)
		{
			ScriptableObject[] array = Resources.LoadAll<ScriptableObject>(path + "/");
			if (array.Length < 1)
			{
				return;
			}
			int num2 = 0;
			while (true)
			{
				ScriptableObject scriptableObject = array[num2];
				Type type = scriptableObject.GetType();
				InstallScriptableAttribute customAttribute = type.GetCustomAttribute<InstallScriptableAttribute>();
				if (customAttribute != null)
				{
					_container.Install(type, scriptableObject, customAttribute.Id);
				}
				if (scriptableObject is ScriptableInstaller installer)
				{
					installer.Install(_container);
				}
				int num4 = num2 + 1;
				if (num4 >= array.Length)
				{
					break;
				}
				num2 = num4;
			}
		}
	}
}
