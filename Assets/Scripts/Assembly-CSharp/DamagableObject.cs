using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class DamagableObject : MonoBehaviour
{
	private Game _game;

	[SerializeField]
	private int _damage = 1;

	[SerializeField]
	private float _blowMultiplier = 1f;

	private void Start()
	{
		_game = UnityEngine.Object.FindObjectOfType<Game>();
	}

	private void OnCollisionEnter(Collision collision)
	{
		__Rewind.Note("15 part(s) of this method were not recovered: load: address without a typed base; an instance method called on an object of a type it cannot be called on");
		long bits = 0L;
		collision.gameObject.GetComponent<StickmanPart>();
		if (__Rewind.Reference<UnityEngine.Object>(bits) == null || __Rewind.Opaque<int>("__load4((__load8((local4 + 152L)) + 284L))") < 1)
		{
			return;
		}
		Vector3 point = collision.contacts[0].point;
		if (0f < _blowMultiplier)
		{
			__Rewind.Opaque<Component>("__receiver(local4)").GetComponent<Rigidbody>();
			Vector3 position = __Rewind.Opaque<Rigidbody>("__receiver(local4)").position;
			float num = position.x - point.x;
			float num2 = position.y - point.y;
			float num3 = position.z - point.z;
			float num4 = (float)Math.Sqrt(num3 * num3 + (num * num + num2 * num2));
			float num5;
			float num6;
			if (1E-05f < num4)
			{
				num5 = num / num4;
				num6 = num2 / num4;
			}
			else
			{
				num5 = Vector3.zero.x;
				num6 = Vector3.zero.y;
			}
			Game game = _game;
			float blowForce = game.BlowForce;
			float blowMultiplier = _blowMultiplier;
			Vector2 force = new Vector2(num5 * blowForce * blowMultiplier, num6 * blowForce * blowMultiplier);
			Vector2 position2 = new Vector2(point.x, point.y);
			__Rewind.Opaque<StickmanPart>("__receiver(local4)").StartForce(force, position2, game.BlowTime);
		}
		Game game2 = _game;
		Vector3 point2 = collision.contacts[0].point;
		Vector2 position3 = new Vector2(point2.x, point2.y);
		game2.CreateHitParticles(position3, withCircle: false);
		__Rewind.Opaque<Stickman>("__receiver(__load8((local4 + 152L)))").Hit(_damage);
		__Rewind.Opaque<StickmanPart>("__receiver(local4)").Blink();
		if (0 >= __Rewind.Opaque<int>("__load4((__load8((local4 + 152L)) + 284L))"))
		{
			_game.PlayDeathSound();
		}
		_game.PlaySwordSound();
		if (__Rewind.Opaque<UnityEngine.Object>("__receiver(local4)").name.Contains("Head"))
		{
			__Rewind.Opaque<Stickman>("__receiver(__load8((local4 + 152L)))").ReleaseWeapons();
		}
		Game game3 = _game;
		if (!game3.IsOver)
		{
			game3.SlowMo(__Rewind.Opaque<int>("__load4((__load8((local4 + 152L)) + 284L))") < 1);
		}
	}
}
