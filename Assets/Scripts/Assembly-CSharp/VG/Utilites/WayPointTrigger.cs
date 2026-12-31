using System;
using UnityEngine;

namespace VG.Utilites
{
	[Serializable]
	public struct WayPointTrigger
	{
		[SerializeField]
		public string _name;

		[SerializeField]
		public float _minDelay;

		[SerializeField]
		public float _maxDelay;

		public string Name => _name;

		public float MinDelay => _minDelay;

		public float MaxDelay => _maxDelay;
	}
}
