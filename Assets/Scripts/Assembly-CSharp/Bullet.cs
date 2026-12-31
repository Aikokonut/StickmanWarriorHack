using UnityEngine;

[RequireComponent(typeof(Collider), typeof(Rigidbody))]
public class Bullet : MonoBehaviour
{
	[SerializeField]
	private float _speed = 100f;

	public GunWeapon Parent { get; set; }

	private void Update()
	{
		if (this.transform.parent == null)
		{
			Transform transform = this.transform;
			float speed = _speed;
			transform.Translate(speed * Time.deltaTime, 0f, 0f, Space.Self);
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		long bits = 0L;
		GunWeapon parent = Parent;
		GetComponent<Rigidbody>();
		parent.ProcessOnCollision(collision, __Rewind.Reference<Rigidbody>(bits));
	}
}
