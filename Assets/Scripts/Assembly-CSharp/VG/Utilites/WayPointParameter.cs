using System;
using UnityEngine;

namespace VG.Utilites
{
	[Serializable]
	public struct WayPointParameter
	{
		[SerializeField]
		private string _name;

		[SerializeField]
		private float _value;

		public string Name => _name;

		public float Value => _value;
	}
}
