using UnityEngine;

namespace VG.Utilites
{
	public class TransformFollow : MonoBehaviour
	{
		[SerializeField]
		private Transform _target;

		[SerializeField]
		private bool _getOffsetOnAwake;

		[SerializeField]
		private Vector3 _offset;

		[SerializeField]
		private float _smoothTime = 0.25f;

		private Vector3 _vel;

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

		public float SmoothTime
		{
			get
			{
				return _smoothTime;
			}
			set
			{
				_smoothTime = value;
			}
		}

		private void Awake()
		{
			if (_getOffsetOnAwake)
			{
				Vector3 position = transform.position;
				Vector3 position2 = _target.transform.position;
				_offset = new Vector3(position.x - position2.x, position.y - position2.y, position.z - position2.z);
			}
		}

		private void LateUpdate()
		{
			if (_target != null)
			{
				Transform transform = this.transform;
				Vector3 position = this.transform.position;
				Vector3 position2 = _target.position;
				float x = _offset.x;
				float y = _offset.y;
				float z = _offset.z;
				float smoothTime = _smoothTime;
				Vector3 target = new Vector3(position2.x + x, position2.y + y, position2.z + z);
				Vector3 position3 = Vector3.SmoothDamp(position, target, ref _vel, smoothTime, 1f / 0f, Time.deltaTime);
				transform.position = position3;
			}
		}
	}
}
