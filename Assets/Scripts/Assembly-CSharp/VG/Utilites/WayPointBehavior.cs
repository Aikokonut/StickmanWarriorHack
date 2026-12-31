using System;
using UnityEngine;

namespace VG.Utilites
{
	[Serializable]
	public class WayPointBehavior
	{
		[SerializeField]
		private string _inState;

		[SerializeField]
		private float _transitionTime = 0.25f;

		[SerializeField]
		private float _minStateTime = 1f;

		[SerializeField]
		private float _maxStateTime = 10f;

		[SerializeField]
		private WayPointTrigger[] _triggers;

		[SerializeField]
		private string _additionalData;

		public string InState => _inState;

		public float TransitionTime => _transitionTime;

		public float MinStateTime => _minStateTime;

		public float MaxStateTime => _maxStateTime;

		public WayPointTrigger[] Triggers => _triggers;

		public string AdditionalData => _additionalData;
	}
}
