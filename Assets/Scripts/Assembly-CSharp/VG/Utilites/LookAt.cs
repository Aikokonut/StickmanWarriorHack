using UnityEngine;

namespace VG.Utilites
{
	public class LookAt : MonoBehaviour
	{
		[SerializeField]
		private Transform _target;

		[SerializeField]
		private Vector3 _worldUp = Vector3.up;

		[SerializeField]
		private Vector3 _offset;

		[SerializeField]
		[Range(0f, 1f)]
		private float _weight = 1f;

		[SerializeField]
		private bool _isActive = true;

		private bool _byOrder;

		public Transform Target
		{
			get
			{
				return _target;
			}
			set
			{
				_target = value;
			}
		}

		public Vector3 WorldUp
		{
			get
			{
				return _worldUp;
			}
			set
			{
				_worldUp = value;
			}
		}

		public Vector3 Offset
		{
			get
			{
				return _offset;
			}
			set
			{
				_offset = value;
			}
		}

		public float Weight
		{
			get
			{
				return _weight;
			}
			set
			{
				_weight = value;
			}
		}

		public bool IsActive
		{
			get
			{
				return _isActive;
			}
			set
			{
				_isActive = value;
			}
		}

		private void Start()
		{
			long bits = 0L;
			GetComponentInParent<LookAtOrder>();
			_byOrder = __Rewind.Reference<Object>(bits) != null;
		}

		private void LateUpdate()
		{
			if (!_byOrder)
			{
				ProcessUpdate();
			}
		}

		public void ProcessUpdate()
		{
			if (_isActive && !(_target == null) && !(_weight <= 1E-45f))
			{
				Quaternion rotation = this.transform.rotation;
				this.transform.LookAt(_target, _worldUp);
				this.transform.Rotate(_offset, Space.Self);
				Transform transform = this.transform;
				Quaternion rotation2 = this.transform.rotation;
				Quaternion rotation3 = Quaternion.Lerp(rotation, rotation2, _weight);
				transform.rotation = rotation3;
			}
		}
	}
}
