using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using VG.Utilites;

public class GunWeapon : Weapon
{
	private class AdditionalPose
	{
		public Vector3 BulletPosition;

		public Quaternion BulletRotation;

		public bool IsBulletVisible;

		public Vector3 MuzzleScale;

		public Color MuzzleColor;

		public bool IsShoot;
	}

	[CompilerGenerated]
	private sealed class StartBullet__d__14 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int __1__state;

		private object __2__current;

		public float delay;

		public GunWeapon __4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return __2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return __2__current;
			}
		}

		[DebuggerHidden]
		public StartBullet__d__14(int __1__state)
		{
			this.__1__state = __1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = __1__state;
			switch (num)
			{
			case 1:
			{
				GunWeapon gunWeapon = __4__this;
				__1__state = -1;
				gunWeapon._bullet.transform.parent = null;
				gunWeapon._bullet.gameObject.SetActive(value: true);
				Transform transform = gunWeapon._bullet.transform;
				Vector3 position = gunWeapon._bulletPosition.position;
				transform.position = position;
				Transform transform2 = gunWeapon._bullet.transform;
				Quaternion rotation = gunWeapon._bulletPosition.rotation;
				transform2.rotation = rotation;
				Game game = gunWeapon.Game;
				gunWeapon._isShoot = true;
				game.AddWeaponKey(gunWeapon);
				Rigidbody weaponBodyToSet = gunWeapon.WeaponBodyToSet;
				gunWeapon._isShoot = false;
				Vector3 position2 = weaponBodyToSet.position;
				Vector3 position3 = gunWeapon._bulletPosition.position;
				float num2 = position2.x - position3.x;
				float num3 = position2.y - position3.y;
				float num4 = position2.z - position3.z;
				float num5 = (float)Math.Sqrt(num4 * num4 + (num2 * num2 + num3 * num3));
				float num6;
				float num7;
				if (1E-05f < num5)
				{
					num6 = num2 / num5;
					num7 = num3 / num5;
				}
				else
				{
					num6 = Vector3.zero.x;
					num7 = Vector3.zero.y;
				}
				float blowForce = gunWeapon.Game.BlowForce;
				Vector3 position4 = gunWeapon._bulletPosition.position;
				Vector2 force = new Vector2(num6 * blowForce * 0.25f, num7 * blowForce * 0.25f);
				Vector2 position5 = new Vector2(position4.x, position4.y);
				gunWeapon.AddForce(weaponBodyToSet, force, position5, gunWeapon.Game.BlowTime);
				break;
			}
			case 0:
			{
				float seconds = delay;
				__1__state = -1;
				WaitForSeconds waitForSeconds = new WaitForSeconds(seconds);
				__2__current = waitForSeconds;
				__1__state = 1;
				break;
			}
			}
			return num == 0;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			NotSupportedException ex = new NotSupportedException();
			throw ex;
		}
	}

	private float _time;

	private bool _isShoot;

	[SerializeField]
	private Bullet _bullet;

	[SerializeField]
	private Transform _bulletPosition;

	[SerializeField]
	private Transform _muzzleFlashTransform;

	[SerializeField]
	private SpriteRenderer _muzzleFlashSprite;

	[SerializeField]
	private float _rechargeTime = 1f;

	protected override void Awake()
	{
		__Rewind.Note("1 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on");
		long bits = 0L;
		base.Awake();
		_bullet.GetComponent<Collider>();
		GetComponent<Collider>();
		Physics.IgnoreCollision(__Rewind.Reference<Collider>(bits), __Rewind.Reference<Collider>(bits));
		_bullet.GetComponent<Rigidbody>();
		__Rewind.Opaque<Rigidbody>("__receiver(local0)").isKinematic = true;
		_bullet.Parent = this;
		Transform transform = _bullet.transform;
		transform.parent = this.transform;
		_bullet.gameObject.SetActive(value: false);
		_muzzleFlashTransform.localScale = Vector3.zero;
		_muzzleFlashSprite.SetColorA(0f);
	}

	protected override void Update()
	{
		base.Update();
		if (Game.IsControlsAvailable && !(Stickman == null))
		{
			Stickman stickman = Stickman;
			if (stickman.CurrentHealth >= 1 && !stickman.IsStunned && !(Time.time - _time < _rechargeTime))
			{
				StartCoroutine(StartBullet(0.05f));
				Game.PlayShootSound();
				TL.Play("MuzzleFlashScale", _muzzleFlashTransform.gameObject);
				TL.Play("MuzzleFlashFade", _muzzleFlashSprite.gameObject).SetDelay(0.05f);
				_time = Time.time;
			}
		}
	}

	public override void PrepareToReplay()
	{
		base.PrepareToReplay();
		_bullet.transform.parent = null;
	}

	public override object GetAdditionalPose()
	{
		AdditionalPose additionalPose = new AdditionalPose();
		Vector3 position = _bullet.transform.position;
		additionalPose.BulletPosition = position;
		Quaternion rotation = _bullet.transform.rotation;
		additionalPose.BulletRotation = rotation;
		bool activeSelf = _bullet.gameObject.activeSelf;
		Transform muzzleFlashTransform = _muzzleFlashTransform;
		additionalPose.IsBulletVisible = activeSelf;
		Vector3 localScale = muzzleFlashTransform.localScale;
		additionalPose.MuzzleScale = localScale;
		Color color = _muzzleFlashSprite.material.color;
		additionalPose.MuzzleColor = color;
		additionalPose.IsShoot = _isShoot;
		return additionalPose;
	}

	public override void SetAdditionalPose(object startPose, object endPose, float time)
	{
		if (endPose != null)
		{
			Quaternion rotation = new Quaternion(((AdditionalPose)endPose).BulletRotation.x, ((AdditionalPose)endPose).BulletRotation.y, ((AdditionalPose)endPose).BulletRotation.z, ((AdditionalPose)endPose).BulletRotation.w);
			_bullet.transform.rotation = rotation;
			Bullet bullet = _bullet;
			GameObject gameObject2;
			if (((AdditionalPose)endPose).IsShoot)
			{
				Vector3 position = new Vector3(((AdditionalPose)endPose).BulletPosition.x, ((AdditionalPose)endPose).BulletPosition.y, ((AdditionalPose)endPose).BulletPosition.z);
				bullet.transform.position = position;
				GameObject gameObject = _bullet.gameObject;
				gameObject2 = gameObject;
			}
			else
			{
				Transform transform = bullet.transform;
				float x = ((AdditionalPose)startPose).BulletPosition.x;
				float y = ((AdditionalPose)startPose).BulletPosition.y;
				float x2 = ((AdditionalPose)endPose).BulletPosition.x;
				float y2 = ((AdditionalPose)endPose).BulletPosition.y;
				float num;
				if (time < 0f)
				{
					num = 0f;
				}
				else
				{
					num = ((!(1f < time)) ? time : 1f);
				}
				float z = ((AdditionalPose)startPose).BulletPosition.z;
				Vector3 position2 = new Vector3(x + (x2 - x) * num, y + (y2 - y) * num, z + num * (((AdditionalPose)endPose).BulletPosition.z - z));
				transform.position = position2;
				GameObject gameObject3 = _bullet.gameObject;
				gameObject2 = gameObject3;
			}
			gameObject2.SetActive(((AdditionalPose)startPose).IsBulletVisible);
			float num2;
			if (time < 0f)
			{
				num2 = 0f;
			}
			else
			{
				num2 = ((!(1f < time)) ? time : 1f);
			}
			float x3 = ((AdditionalPose)startPose).MuzzleScale.x;
			float y3 = ((AdditionalPose)startPose).MuzzleScale.y;
			float x4 = ((AdditionalPose)endPose).MuzzleScale.x;
			float y4 = ((AdditionalPose)endPose).MuzzleScale.y;
			float z2 = ((AdditionalPose)startPose).MuzzleScale.z;
			Vector3 localScale = new Vector3(x3 + (x4 - x3) * num2, y3 + (y4 - y3) * num2, z2 + num2 * (((AdditionalPose)endPose).MuzzleScale.z - z2));
			_muzzleFlashTransform.localScale = localScale;
			Material material = _muzzleFlashSprite.material;
			float r = ((AdditionalPose)startPose).MuzzleColor.r;
			float g = ((AdditionalPose)startPose).MuzzleColor.g;
			float b = ((AdditionalPose)startPose).MuzzleColor.b;
			float a = ((AdditionalPose)startPose).MuzzleColor.a;
			float r2 = ((AdditionalPose)endPose).MuzzleColor.r;
			float g2 = ((AdditionalPose)endPose).MuzzleColor.g;
			float b2 = ((AdditionalPose)endPose).MuzzleColor.b;
			float a2 = ((AdditionalPose)endPose).MuzzleColor.a;
			material.color = new Color(r + (r2 - r) * num2, g + (g2 - g) * num2, b + (b2 - b) * num2, a + (a2 - a) * num2);
			return;
		}
		_ = _bullet.transform;
		throw new NullReferenceException();
	}

	public override void SetToStickman(Stickman stickman, StickmanPart part)
	{
		base.SetToStickman(stickman, part);
		if (Stickman != null)
		{
			float time = Time.time;
			_time = time + UnityEngine.Random.Range(0f, _rechargeTime);
		}
	}

	public void ProcessOnCollision(Collision collision, Rigidbody weaponBody)
	{
		__Rewind.Note("4 part(s) of this method were not recovered: load: address without a typed base; an instance method called on an object of a type it cannot be called on");
		long bits = 0L;
		collision.gameObject.GetComponent<BaseWeapon>();
		if (__Rewind.Reference<UnityEngine.Object>(bits) != null && __Rewind.Opaque<UnityEngine.Object>("__load8((local3 + 104L))") != null && __Rewind.Reference<UnityEngine.Object>(bits) != this)
		{
			__Rewind.Opaque<Component>("__receiver(local3)").GetComponent<Rigidbody>();
			__Rewind.Opaque<Component>("__receiver(local3)").GetComponent<Rigidbody>();
			Vector3 position = __Rewind.Opaque<Rigidbody>("__receiver(local3)").position;
			Vector3 point = collision.contacts[0].point;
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
			float blowForce = Game.BlowForce;
			float blowMultiplier = BlowMultiplier;
			Vector3 point2 = collision.contacts[0].point;
			Vector2 force = new Vector2(num5 * blowForce * blowMultiplier, num6 * blowForce * blowMultiplier);
			Vector2 position2 = new Vector2(point2.x, point2.y);
			AddForce(__Rewind.Reference<Rigidbody>(bits), force, position2, Game.BlowTime);
		}
		else
		{
			Process(collision, weaponBody);
		}
		_bullet.gameObject.SetActive(value: false);
		Transform transform = _bullet.transform;
		transform.parent = this.transform;
	}

	[IteratorStateMachine(typeof(StartBullet__d__14))]
	private IEnumerator StartBullet(float delay)
	{
		//yield-return decompiler failed: Unable to find 'return true' for yield return
		StartBullet__d__14 obj = new StartBullet__d__14(0);
		obj.__4__this = this;
		obj.delay = delay;
		return obj;
	}
}
