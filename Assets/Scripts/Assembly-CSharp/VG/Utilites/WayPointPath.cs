using System;
using UnityEngine;

namespace VG.Utilites
{
	[Serializable]
	public struct WayPointPath
	{
		[SerializeField]
		private WayPoint _wayPoint;

		[SerializeField]
		private string[] _outStates;

		public WayPoint WayPoint => _wayPoint;

		public string[] OutStates => _outStates;
	}
}
