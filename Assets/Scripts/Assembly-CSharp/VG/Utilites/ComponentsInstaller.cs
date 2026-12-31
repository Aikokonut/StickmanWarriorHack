using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace VG.Utilites
{
	[AddComponentMenu("DI/Components Installer")]
	public class ComponentsInstaller : MonoBehaviour
	{
		public enum IdType
		{
			None,
			FromName,
			Custom
		}

		[SerializeField]
		public IdType _idType;

		[SerializeField]
		[ShowIf("_idType", IdType.Custom, ComparsionType.Equals)]
		public string _id;

		[SerializeField]
		public Component[] _installs;

		public string Id => _idType switch
		{
			IdType.FromName => name,
			IdType.Custom => _id,
			_ => null,
		};

		public IEnumerable<Component> Installs => _installs;

		public void OnValidate()
		{
			Component[] installs = _installs;
			if (installs != null && installs.Length != 0)
			{
				_installs = installs.Distinct().ToArray();
			}
		}
	}
}
