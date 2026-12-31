using UnityEngine;

namespace VG.Utilites
{
	public class Rotator : MonoBehaviour
	{
		[SerializeField]
		private Vector3 _minSpeed;

		[SerializeField]
		private Vector3 _maxSpeed;

		[SerializeField]
		private Space _space;

		[SerializeField]
		private bool _resetOnEnable;

		private Quaternion _rotation;

		private Vector3 _speed;

		private void Awake()
		{
			Quaternion rotation = transform.rotation;
			float x = _minSpeed.x;
			float x2 = _maxSpeed.x;
			_rotation = rotation;
			float x3 = Random.Range(x, x2);
			float y = Random.Range(_minSpeed.y, _maxSpeed.y);
			float z = Random.Range(_minSpeed.z, _maxSpeed.z);
			_speed = new Vector3(x3, y, z);
		}

		private void OnEnable()
		{
			if (_resetOnEnable)
			{
				transform.rotation = _rotation;
			}
		}

		private void Update()
		{
			Transform transform = this.transform;
			float x = _speed.x;
			float y = _speed.y;
			float z = _speed.z;
			float deltaTime = Time.deltaTime;
			transform.Rotate(new Vector3(x * deltaTime, y * deltaTime, z * deltaTime), _space);
		}
	}
}
