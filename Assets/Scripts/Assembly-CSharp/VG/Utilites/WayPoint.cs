using System.Collections.ObjectModel;
using UnityEngine;

namespace VG.Utilites
{
	public class WayPoint : MonoBehaviour
	{
		[SerializeField]
		private WayPointPath[] _pointPaths;

		[SerializeField]
		private WayPointBehavior[] _behaviors;

		[SerializeField]
		private WayPointParameter[] _parameters;

		[SerializeField]
		private Vector3 _zone = Vector3.one;

		[SerializeField]
		private bool _setRotationX;

		[SerializeField]
		private float _rotationX;

		[SerializeField]
		private bool _setRotationY;

		[SerializeField]
		private float _rotationY;

		[SerializeField]
		private bool _setRotationZ;

		[SerializeField]
		private float _rotationZ;

		public ReadOnlyCollection<WayPointPath> PointPaths { get; private set; }

		public ReadOnlyCollection<WayPointBehavior> Behaviors { get; private set; }

		public ReadOnlyCollection<WayPointParameter> Parameters { get; private set; }

		public Vector3 Zone => _zone;

		public bool SetRotationX => _setRotationX;

		public float RotationX => _rotationX;

		public bool SetRotationY => _setRotationY;

		public float RotationY => _rotationY;

		public bool SetRotationZ => _setRotationZ;

		public float RotationZ => _rotationZ;

		public WayPointCollection WayPointCollection { get; private set; }

		public bool IsStartPoint { get; set; }

		private void Awake()
		{
			long bits = 0L;
			WayPointPath[] pointPaths = _pointPaths;
			ReadOnlyCollection<WayPointPath> pointPaths2 = new ReadOnlyCollection<WayPointPath>(pointPaths);
			PointPaths = pointPaths2;
			WayPointBehavior[] behaviors = _behaviors;
			ReadOnlyCollection<WayPointBehavior> behaviors2 = new ReadOnlyCollection<WayPointBehavior>(behaviors);
			Behaviors = behaviors2;
			WayPointParameter[] parameters = _parameters;
			ReadOnlyCollection<WayPointParameter> parameters2 = new ReadOnlyCollection<WayPointParameter>(parameters);
			Parameters = parameters2;
			GetComponentInParent<WayPointCollection>();
			WayPointCollection = __Rewind.Reference<WayPointCollection>(bits);
		}
	}
}
