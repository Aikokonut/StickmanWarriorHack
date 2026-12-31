using UnityEngine;

public class Shake : MonoBehaviour
{
	private Vector3 _originPosition;

	public float Amount = 0.1f;

	private void Awake()
	{
		Vector3 position = transform.position;
		_originPosition = position;
	}

	private void Update()
	{
		Transform transform = this.transform;
		float z = _originPosition.z;
		float amount = Amount;
		float x = _originPosition.x;
		float y = _originPosition.y;
		float num = Random.Range(0f - amount, amount);
		float amount2 = Amount;
		Vector3 position = new Vector3(x + num, y + Random.Range(0f - amount2, amount2), z + 0f);
		transform.position = position;
	}
}
