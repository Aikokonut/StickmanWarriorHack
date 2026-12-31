using UnityEngine;

public class WeaponPart : MonoBehaviour
{
	public ComplexWeapon Parent { get; set; }

	private void OnCollisionEnter(Collision collision)
	{
		ComplexWeapon parent = Parent;
		parent.ProcessOnCollision(collision, GetComponent<Rigidbody>());
	}
}
