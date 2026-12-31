using UnityEngine;

public class Weapon : BaseWeapon
{
	private Collider _collider;

	private Rigidbody _rigidbody;

	private Vector3 _lastPosition;

	private float _disableTime;

	protected override void Awake()
	{
		base.Awake();
		_rigidbody = GetComponent<Rigidbody>();
		WeaponBodyToSet = _rigidbody;
		_collider = GetComponent<Collider>();
	}

	private void FixedUpdate()
	{
		if (_collider == null || _rigidbody == null)
		{
			return;
		}
		if (0.3f < Time.time - _disableTime)
		{
			_collider.enabled = true;
		}
		if (Stickman != null)
		{
			Vector3 position = _rigidbody.position;
			float num = position.x - _lastPosition.x;
			float num2 = position.y - _lastPosition.y;
			float num3 = position.z - _lastPosition.z;
			if (num * num + num2 * num2 + num3 * num3 == 0f)
			{
				_collider.enabled = false;
				_disableTime = Time.time;
			}
		}
		Vector3 position2 = _rigidbody.position;
		_lastPosition = position2;
	}

	private void OnCollisionEnter(Collision collision)
	{
		Process(collision, _rigidbody);
	}

	private void OnDrawGizmos()
	{
		if (!(_collider == null) && !(_rigidbody == null))
		{
			float r;
			float g;
			float b;
			float a;
			if (_collider.enabled)
			{
				r = 0f;
				g = 1f;
				b = 0f;
				a = 1f;
			}
			else
			{
				Color gray = Color.gray;
				r = gray.r;
				g = gray.g;
				b = gray.b;
				a = gray.a;
			}
			Gizmos.color = new Color(r, g, b, a);
			Vector3 position = _rigidbody.position;
			Gizmos.DrawSphere(position, 1f);
		}
	}

	public override void SetToStickman(Stickman stickman, StickmanPart part)
	{
		base.SetToStickman(stickman, part);
		if (Stickman == null || Stickman.CurrentHealth < 1 || _collider == null)
		{
			return;
		}
		Collider[] componentsInChildren = Stickman.GetComponentsInChildren<Collider>();
		if (componentsInChildren.Length < 1)
		{
			return;
		}
		long num = 0L;
		while (true)
		{
			if (componentsInChildren[num] != _collider)
			{
				Physics.IgnoreCollision(componentsInChildren[num], _collider, ignore: true);
			}
			long num2 = num + 1L;
			if (num2 >= componentsInChildren.Length)
			{
				break;
			}
			num = num2;
		}
	}

	public override void Release()
	{
		if (Stickman != null)
		{
			Collider[] componentsInChildren = Stickman.GetComponentsInChildren<Collider>();
			if (componentsInChildren.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					EnableCollision(componentsInChildren[num], _collider, 1f);
					long num2 = num + 1L;
					if (num2 >= componentsInChildren.Length)
					{
						break;
					}
					num = num2;
				}
			}
		}
		base.Release();
	}
}
