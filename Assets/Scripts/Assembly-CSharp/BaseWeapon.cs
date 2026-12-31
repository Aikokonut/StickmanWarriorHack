using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[AddComponentMenu("")]
public abstract class BaseWeapon : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class EnableCollisionCoroutine__d__42 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int __1__state;

		private object __2__current;

		public float delay;

		public Collider col1;

		public Collider col2;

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
		public EnableCollisionCoroutine__d__42(int __1__state)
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
						Collider collider = col2;
						__1__state = -1;
						Collider collider2 = col1;
						collider.enabled = true;
						collider2.enabled = true;
						Physics.IgnoreCollision(col1, col2, ignore: false);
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

	private HingeJoint _joint;

	private float _startTime;

	protected readonly List<Transform> _parts = new List<Transform>();

	public string WeaponName;

	public bool IsMetallic;

	public bool IsDeadly;

	public float BlowMultiplier = 1f;

	public float EnemyBlowMultiplier = 1f;

	public float DamageMultiplier = 1f;

	public int AdditionalDamage;

	public bool CanHitAnyPart;

	public string[] ExceptedParts;

	public bool CanBeReleased = true;

	public Stickman Stickman { get; protected set; }

	public Game Game { get; protected set; }

	public Rigidbody WeaponBodyToSet { get; protected set; }

	public int Id { get; private set; }

	protected virtual void Awake()
	{
		Game = UnityEngine.Object.FindObjectOfType<Game>();
		float time = Time.time;
		List<Transform> parts = _parts;
		_startTime = time;
		parts.Add(transform);
		Id = GetInstanceID();
	}

	protected virtual void Update()
	{
		if (!(Stickman != null) && !(Time.time - _startTime < 15f))
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	public virtual void SetToStickman(Stickman stickman, StickmanPart part)
	{
		if (stickman == null || stickman.CurrentHealth < 1 || !stickman.CanHoldWeapon || WeaponBodyToSet == null)
		{
			return;
		}
		Transform transform = null;
		if (stickman.WeaponLTransform.parent == part.transform && stickman.WeaponL == null)
		{
			transform = stickman.WeaponLTransform;
			stickman.WeaponL = this;
		}
		else if (stickman.WeaponRTransform.parent == part.transform && stickman.WeaponR == null)
		{
			transform = stickman.WeaponRTransform;
			stickman.WeaponR = this;
		}
		if (transform == null)
		{
			return;
		}
		Stickman = stickman;
		WeaponBodyToSet.transform.position = transform.position;
		WeaponBodyToSet.transform.rotation = transform.rotation;
		_joint = WeaponBodyToSet.gameObject.AddComponent<HingeJoint>();
		_joint.connectedBody = part.GetComponent<Rigidbody>();
		_joint.anchor = Vector3.zero;
		_joint.axis = Vector3.forward;
		_joint.useLimits = true;
		_joint.limits = new JointLimits
		{
			min = -5f,
			max = 5f,
			bounciness = 0.5f
		};
		_joint.useSpring = true;
		JointSpring spring = default;
		HingeJoint partJoint = part.GetComponent<HingeJoint>();
		if (partJoint != null)
		{
			spring.spring = partJoint.spring.spring;
			spring.damper = partJoint.spring.damper;
		}
		spring.targetPosition = 0f;
		_joint.spring = spring;
		_joint.enablePreprocessing = false;
	}

	public virtual void Release()
	{
		Stickman = null;
		UnityEngine.Object.Destroy(_joint);
		_startTime = Time.time;
	}

	public virtual void PrepareToReplay()
	{
		__Rewind.Note("3 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on");
		long bits = 0L;
		_startTime = 3.4028235E+38f;
		UnityEngine.Object.Destroy(_joint);
		GetComponent<Rigidbody>();
		UnityEngine.Object.Destroy(__Rewind.Reference<UnityEngine.Object>(bits));
		Collider[] components = GetComponents<Collider>();
		if (components != null && components.Length >= 1)
		{
			long num = 0L;
			while (true)
			{
				UnityEngine.Object.Destroy(components[num]);
				long num2 = num + 1L;
				if (num2 >= components.Length)
				{
					break;
				}
				num = num2;
			}
		}
		Transform transform = this.transform;
		Transform transform2 = transform;
		int num3 = 0;
		while (transform2.childCount > num3)
		{
			this.transform.GetChild(num3).GetComponent<StickmanPart>();
			if (!(__Rewind.Reference<UnityEngine.Object>(bits) == null))
			{
				__Rewind.Opaque<Component>("__receiver(local3)").GetComponent<HingeJoint>();
				UnityEngine.Object.Destroy(__Rewind.Reference<UnityEngine.Object>(bits));
				__Rewind.Opaque<Component>("__receiver(local3)").GetComponent<Rigidbody>();
				UnityEngine.Object.Destroy(__Rewind.Reference<UnityEngine.Object>(bits));
				__Rewind.Opaque<Component>("__receiver(local3)").GetComponent<Collider>();
				UnityEngine.Object.Destroy(__Rewind.Reference<UnityEngine.Object>(bits));
			}
			num3++;
			Transform transform3 = this.transform;
			transform2 = transform3;
		}
	}

	public virtual IEnumerable<WeaponPose> GetPoses()
	{
		//IL_004f: Expected I4, but got I8
		//IL_0075: Expected I4, but got I8
		__Rewind.Note("2 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on");
		long num = 0L;
		WeaponPose[] array = new WeaponPose[_parts.Count];
		if (array.Length >= 1)
		{
			long num2 = 0L;
			while (true)
			{
				WeaponPose weaponPose = new WeaponPose();
				_ = _parts[(int)num2];
				Vector3 position = __Rewind.Opaque<Transform>("__receiver(local3)").position;
				weaponPose.Position = position;
				_ = _parts[(int)num2];
				Quaternion rotation = __Rewind.Opaque<Transform>("__receiver(local3)").rotation;
				weaponPose.Rotation = rotation;
				array[num2] = weaponPose;
				long num3 = num2 + 1L;
				if (num3 >= array.Length)
				{
					break;
				}
				num2 = num3;
			}
		}
		return array;
	}

	public virtual object GetAdditionalPose()
	{
		return null;
	}

	public unsafe virtual void SetPoses(List<WeaponPose> startPoses, List<WeaponPose> endPoses, float time)
	{
		__Rewind.Note("14 part(s) of this method were not recovered: load: address without a typed base; an instance method called on an object of a type it cannot be called on");
		long num = 0L;
		Quaternion a = default;
		Quaternion b = default;
		Vector3 position = default;
		List<Transform> parts = _parts;
		float num2;
		if (time < 0f)
		{
			num2 = 0f;
		}
		else
		{
			num2 = ((!(1f < time)) ? time : 1f);
		}
		for (int i = 0; parts.Count > i; i++)
		{
			_ = parts[i];
			_ = startPoses[i];
			int num3 = __Rewind.Opaque<int>("__load4((local8 + 28L))");
			int num4 = __Rewind.Opaque<int>("__load4((local8 + 32L))");
			int num5 = __Rewind.Opaque<int>("__load4((local8 + 36L))");
			int num6 = __Rewind.Opaque<int>("__load4((local8 + 40L))");
			_ = endPoses[i];
			a.x = *(float*)(&num3);
			a.y = *(float*)(&num4);
			a.z = *(float*)(&num5);
			a.w = *(float*)(&num6);
			int num7 = __Rewind.Opaque<int>("__load4((local8 + 28L))");
			b.x = *(float*)(&num7);
			int num8 = __Rewind.Opaque<int>("__load4((local8 + 32L))");
			b.y = *(float*)(&num8);
			int num9 = __Rewind.Opaque<int>("__load4((local8 + 36L))");
			b.z = *(float*)(&num9);
			int num10 = __Rewind.Opaque<int>("__load4((local8 + 40L))");
			b.w = *(float*)(&num10);
			Quaternion rotation = Quaternion.Lerp(a, b, time);
			__Rewind.Opaque<Transform>("__receiver(local8)").rotation = rotation;
			_ = _parts[i];
			_ = startPoses[i];
			long num11 = __Rewind.Opaque<long>("__load8((local8 + 16L))");
			int num12 = (int)num11;
			int num13 = (int)((ulong)num11 >> 32);
			int num14 = __Rewind.Opaque<int>("__load4((local8 + 24L))");
			_ = endPoses[i];
			long num15 = __Rewind.Opaque<long>("__load8((local8 + 16L))");
			float num16 = *(float*)(&num12);
			int num17 = (int)num15;
			position.x = num16 + (*(float*)(&num17) - *(float*)(&num12)) * num2;
			float num18 = *(float*)(&num13);
			int num19 = (int)((ulong)num15 >> 32);
			position.y = num18 + (*(float*)(&num19) - *(float*)(&num13)) * num2;
			float num20 = *(float*)(&num14);
			int num21 = __Rewind.Opaque<int>("__load4((local8 + 24L))");
			position.z = num20 + num2 * (*(float*)(&num21) - *(float*)(&num14));
			__Rewind.Opaque<Transform>("__receiver(local8)").position = position;
			parts = _parts;
		}
	}

	public virtual void SetAdditionalPose(object startPose, object endPose, float time)
	{
	}

	protected void Process(Collision collision, Rigidbody weaponBody)
	{
		StickmanPart part = collision.gameObject.GetComponent<StickmanPart>();
		if (part == null)
		{
			return;
		}
		if (Stickman == null)
		{
			SetToStickman(part.Stickman, part);
			return;
		}
		if (Stickman.CurrentHealth < 1 || part.Stickman == Stickman)
		{
			return;
		}
		if (part.Stickman == null || part.Stickman.CurrentHealth < 1 || Stickman.IsPlayer == part.Stickman.IsPlayer)
		{
			return;
		}
		Vector3 point = collision.contacts[0].point;
		if (part.CanHit || part.CanGetHit)
		{
			if (0f < BlowMultiplier && weaponBody != null)
			{
				Vector3 position = weaponBody.position;
				Vector3 normalized = (position - point).normalized;
				AddForce(weaponBody, new Vector2(normalized.x, normalized.y) * Game.BlowForce * BlowMultiplier, new Vector2(point.x, point.y), Game.BlowTime);
			}
			Vector3 position3 = part.Rigidbody.position;
			Vector3 normalized2 = (position3 - point).normalized;
			part.StartForce(new Vector2(normalized2.x, normalized2.y) * Game.BlowForce * EnemyBlowMultiplier, new Vector2(point.x, point.y), Game.BlowTime);
		}
		bool excepted = ExceptedParts != null && Array.IndexOf(ExceptedParts, part.name) >= 0;
		bool twice = false;
		if (!part.CanGetHit && (!CanHitAnyPart || excepted))
		{
			if (part.CanHit)
			{
				Game.CreateBlockParticles(new Vector2(point.x, point.y));
				Game.PlayBlockSound();
				if (part.CanHit || part.CanGetHit)
				{
					Game.SlowMo(false);
				}
			}
			return;
		}
		int damage = IsDeadly ? part.Stickman.CurrentHealth : (AdditionalDamage + Mathf.RoundToInt(DamageMultiplier * Stickman.Damage));
		bool crit = UnityEngine.Random.value * 100f <= Stickman.CriticalChance;
		if (crit)
		{
			damage <<= 1;
		}
		string partName = part.name.Contains("Head") ? "Head" : (part.name.Contains("Arm") ? "Arm" : (part.name.Contains("Leg") ? "Leg" : (part.name.Contains("Spine") ? "Body" : string.Empty)));
		string text;
		Color color;
		if (App.GameType == GameType.RPGMode)
		{
			text = crit ? ("CRIT -" + damage) : ("-" + damage);
			color = crit ? new Color(1f, 0.5f, 0.25f) : Color.white;
		}
		else
		{
			text = partName + " " + WeaponName;
			color = Color.white;
		}
		Game.CreateText(text, color, new Vector2(point.x, point.y));
		float stunTime = 0f;
		if (partName == "Head")
		{
			part.Stickman.ReleaseWeapons();
			stunTime = (50f < collision.relativeVelocity.magnitude) ? Stickman.StunningTime : 0f;
		}
		Game.CreateHitParticles(new Vector2(point.x, point.y), !IsMetallic);
		part.Stickman.Hit(damage, stunTime);
		part.Blink();
		if (part.Stickman.CurrentHealth > 0)
		{
			if (IsMetallic)
			{
				Game.PlaySwordSound();
			}
			else
			{
				Game.PlayHitSound();
			}
		}
		else
		{
			Game.PlayDeathSound();
			twice = true;
		}
		if (part.CanHit || part.CanGetHit)
		{
			Game.SlowMo(twice);
		}
	}

	protected void AddForce(Rigidbody body, Vector2 force, Vector2 position, float time)
	{
		StopCoroutine("StartForce");
		StartCoroutine(AddForceCoroutine(body, force, position, time));
	}

	protected void EnableCollision(Collider col1, Collider col2, float delay)
	{
		StopCoroutine("StartForce");
		StartCoroutine(EnableCollisionCoroutine(col1, col2, delay));
	}

	private IEnumerator AddForceCoroutine(Rigidbody body, Vector2 force, Vector2 position, float time)
	{
		float startTme = Time.time;
		while (Time.time - startTme < time)
		{
			Vector3 force2 = new Vector3(force.x, force.y);
			Vector3 position2 = new Vector3(position.x, position.y);
			body.AddForceAtPosition(force2, position2);
			yield return new WaitForFixedUpdate();
		}
	}

	[IteratorStateMachine(typeof(EnableCollisionCoroutine__d__42))]
	private IEnumerator EnableCollisionCoroutine(Collider col1, Collider col2, float delay)
	{
		//yield-return decompiler failed: Unable to find 'return true' for yield return
		EnableCollisionCoroutine__d__42 obj = new EnableCollisionCoroutine__d__42(0);
		obj.col1 = col1;
		obj.col2 = col2;
		obj.delay = delay;
		return obj;
	}
}
