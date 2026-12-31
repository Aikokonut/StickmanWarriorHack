using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using VG.Utilites;

[ExecuteInEditMode]
public class Stickman : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class Stun__d__148 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int __1__state;

		private object __2__current;

		public Stickman __4__this;

		public float time;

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
		public Stun__d__148(int __1__state)
		{
			this.__1__state = __1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			Stickman stickman = __4__this;
			int num = __1__state;
			switch (num)
			{
			case 1:
				__1__state = -1;
				stickman._stunnedParticles.Stop();
				stickman.IsStunned = false;
				break;
			case 0:
			{
				__1__state = -1;
				if (stickman._stunnedParticles == null)
				{
					stickman._stunnedParticles = UnityEngine.Object.Instantiate(UnityEngine.Object.FindObjectOfType<Game>().StunnedParticlesPrefab);
					Transform transform = stickman._stunnedParticles.transform;
					transform.parent = stickman._head.transform;
					stickman._stunnedParticles.transform.localPosition = new Vector3(0f, 0f, -1f);
				}
				ParticleSystem stunnedParticles = stickman._stunnedParticles;
				stickman.IsStunned = true;
				stunnedParticles.Play();
				float seconds = time;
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

	private const float LEG_COEFF = 2f;

	private const float ARM_COEFF = 1.25f;

	private const float HEAD_COEFF = 2.5f;

	private const float MIGRATION_COEFF = 4f;

	[SerializeField]
	private Color _color = new Color(1f, 1f, 1f);

	[SerializeField]
	private float _height = 15f;

	[SerializeField]
	private float _thickness = 1.25f;

	[SerializeField]
	private int _partMass = 5;

	[SerializeField]
	private float _damp = 20f;

	[SerializeField]
	private float _spring = 3500f;

	[SerializeField]
	private bool _isPlayer;

	[SerializeField]
	private bool _canHoldWeapon = true;

	[SerializeField]
	private int _movingForce = 3000;

	[SerializeField]
	private int _health = 100;

	[SerializeField]
	private int _damage = 10;

	[SerializeField]
	private int _criticalChance;

	[SerializeField]
	private float _stunningTime;

	[SerializeField]
	private int _difficulty = 10;

	[SerializeField]
	private bool _useRoll = true;

	[SerializeField]
	private int _money = 10;

	[SerializeField]
	private SpriteRenderer _headSpriteRenderer;

	[SerializeField]
	private Sprite[] _headSprites;

	private StickmanPart _head;

	private StickmanPart _spine1;

	private StickmanPart _spine2;

	private StickmanPart _spine3;

	private StickmanPart _upArmL;

	private StickmanPart _upArmR;

	private StickmanPart _downArmL;

	private StickmanPart _downArmR;

	private StickmanPart _upLegL;

	private StickmanPart _upLegR;

	private StickmanPart _downLegL;

	private StickmanPart _downLegR;

	private GameObject _leftLife;

	private Mesh _leftLifeMesh;

	private GameObject _rightLife;

	private Mesh _rightLifeMesh;

	private Color _lifeColor;

	private float _headOriginSpriteSize;

	private float _headOriginThickness;

	private ParticleSystem _stunnedParticles;

	public float Height
	{
		get
		{
			return _height;
		}
		set
		{
			_height = value;
			UpdateSize();
		}
	}

	public float Thickness
	{
		get
		{
			return _thickness;
		}
		set
		{
			_thickness = value;
			UpdateSize();
		}
	}

	public float Spring
	{
		get
		{
			return _spring;
		}
		set
		{
			_spring = value;
			UpdateJointsSpring();
		}
	}

	public float Damper
	{
		get
		{
			return _damp;
		}
		set
		{
			_damp = value;
			UpdateJointsSpring();
		}
	}

	public bool IsPlayer
	{
		get
		{
			return _isPlayer;
		}
		set
		{
			_isPlayer = value;
		}
	}

	public bool CanHoldWeapon
	{
		get
		{
			return _canHoldWeapon;
		}
		set
		{
			_canHoldWeapon = value;
		}
	}

	public int Health
	{
		get
		{
			return _health;
		}
		set
		{
			_health = value;
			CurrentHealth = value;
		}
	}

	public int Damage
	{
		get
		{
			return _damage;
		}
		set
		{
			_damage = value;
		}
	}

	public int CriticalChance
	{
		get
		{
			return _criticalChance;
		}
		set
		{
			_criticalChance = value;
		}
	}

	public float StunningTime
	{
		get
		{
			return _stunningTime;
		}
		set
		{
			_stunningTime = value;
		}
	}

	public int Difficulty
	{
		get
		{
			return _difficulty;
		}
		set
		{
			int num = ((value >= 10) ? 10 : value);
			_difficulty = num & ~(num >> 31);
		}
	}

	public bool IsUseRoll
	{
		get
		{
			return _useRoll;
		}
		set
		{
			_useRoll = value;
		}
	}

	public int Money
	{
		get
		{
			return _money;
		}
		set
		{
			_money = value;
		}
	}

	public float TimeToWait { get; set; }

	public int CurrentHealth { get; private set; }

	public Color Color
	{
		get
		{
			return _color;
		}
		set
		{
			StickmanPart spine = _spine3;
			_color = value;
			spine.SetColor(value);
			_spine2.SetColor(_color);
			_spine1.SetColor(_color);
			_head.SetColor(_color);
			_upArmL.SetColor(_color);
			_upArmR.SetColor(_color);
			_downArmL.SetColor(_color);
			_downArmR.SetColor(_color);
			_upLegL.SetColor(_color);
			_upLegR.SetColor(_color);
			_downLegL.SetColor(_color);
			_downLegR.SetColor(_color);
			if (Application.isPlaying)
			{
				Mesh leftLifeMesh = _leftLifeMesh;
				_lifeColor = _color;
				leftLifeMesh.colors = new Color[4] { _lifeColor, _lifeColor, _lifeColor, _lifeColor };
				Mesh rightLifeMesh = _rightLifeMesh;
				rightLifeMesh.colors = new Color[4] { _lifeColor, _lifeColor, _lifeColor, _lifeColor };
			}
		}
	}

	public Vector2 Position
	{
		get
		{
			Vector3 position = _spine3.Transform.position;
			return new Vector2(position.x, position.y);
		}
	}

	public Vector2 Velocity
	{
		get
		{
			Vector3 velocity = _spine3.Rigidbody.linearVelocity;
			return new Vector2(velocity.x, velocity.y);
		}
	}

	public int MovingForce
	{
		get
		{
			return _movingForce;
		}
		set
		{
			_movingForce = value;
		}
	}

	public int PartMass
	{
		get
		{
			return _partMass;
		}
		set
		{
			_partMass = value;
			UpdateMass();
		}
	}

	public bool IsStunned { get; private set; }

	public Transform WeaponRTransform { get; private set; }

	public Transform WeaponLTransform { get; private set; }

	public BaseWeapon WeaponL { get; set; }

	public BaseWeapon WeaponR { get; set; }

	public int Id { get; private set; }

	public int HeadSpritesCount => _headSprites?.Length ?? (-1);

	public static Stickman Create(string name = "Stickman")
	{
		GameObject gameObject = new GameObject(name);
		Stickman stickman = gameObject.AddComponent<Stickman>();
		float num = stickman._height * 0.125f;
		stickman._spine3 = stickman.CreatePart("Spine3", null, num, 1f, 5f, 30, twoSides: true, 180);
		stickman._spine2 = stickman.CreatePart("Spine2", stickman._spine3, num, 1f, 5f, 30);
		stickman._spine1 = stickman.CreatePart("Spine1", stickman._spine2, num, 1f, 5f, 30);
		stickman._head = stickman.CreatePart("Head", stickman._spine1, 0f, 2.5f, 10f, 45, twoSides: false);
		float length = num + num;
		stickman._upLegL = stickman.CreatePart("UpLegL", stickman._spine3, length, 1f, 5f, 45, twoSides: true, 145);
		stickman._upLegR = stickman.CreatePart("UpLegR", stickman._spine3, length, 1f, 5f, 45, twoSides: true, -145);
		stickman._downLegL = stickman.CreatePart("DownLegL", stickman._upLegL, length, 1f, 5f, 45);
		stickman._downLegR = stickman.CreatePart("DownLegR", stickman._upLegR, length, 1f, 5f, 45);
		float length2 = num * 1.25f;
		stickman._upArmL = stickman.CreatePart("UpArmL", stickman._spine1, length2, 1f, 5f, 180, twoSides: true, 90);
		stickman._upArmR = stickman.CreatePart("UpArmR", stickman._spine1, length2, 1f, 5f, 180, twoSides: true, -90);
		stickman._downArmR = stickman.CreatePart("DownArmR", stickman._upArmR, length2, 1f, 5f, 90);
		stickman._downArmL = stickman.CreatePart("DownArmL", stickman._upArmL, length2, 1f, 5f, 90);
		stickman._head.CanHit = true;
		stickman._head.CanGetHit = true;
		stickman._spine3.CanGetHit = true;
		StickmanPart spine = stickman._spine1;
		stickman._spine2.CanGetHit = true;
		StickmanPart downLegR = stickman._downLegR;
		spine.CanGetHit = true;
		StickmanPart downLegL = stickman._downLegL;
		StickmanPart downArmL = stickman._downArmL;
		StickmanPart downArmR = stickman._downArmR;
		downLegR.CanHit = true;
		downLegL.CanHit = true;
		downArmR.CanHit = true;
		StickmanPart upLegR = stickman._upLegR;
		downArmL.CanHit = true;
		StickmanPart upLegL = stickman._upLegL;
		StickmanPart upArmL = stickman._upArmL;
		StickmanPart upArmR = stickman._upArmR;
		upLegR.CanGetHit = true;
		upLegL.CanGetHit = true;
		upArmR.CanGetHit = true;
		upArmL.CanGetHit = true;
		stickman.UpdateMass();
		stickman.UpdateSize();
		stickman.UpdateJointsSpring();
		return stickman;
	}

	private StickmanPart FindPart(string partName)
	{
		Transform direct = transform.Find(partName);
		if (direct != null)
		{
			return direct.GetComponent<StickmanPart>();
		}
		StickmanPart[] parts = GetComponentsInChildren<StickmanPart>();
		for (int i = 0; i < parts.Length; i++)
		{
			if (parts[i].name == partName)
			{
				return parts[i];
			}
		}
		return null;
	}

	private void Awake()
	{
		_spine3 = FindPart("Spine3");
		_spine2 = FindPart("Spine2");
		_spine1 = FindPart("Spine1");
		_head = FindPart("Head");
		_upArmL = FindPart("UpArmL");
		_upArmR = FindPart("UpArmR");
		_downArmL = FindPart("DownArmL");
		_downArmR = FindPart("DownArmR");
		_upLegL = FindPart("UpLegL");
		_upLegR = FindPart("UpLegR");
		_downLegL = FindPart("DownLegL");
		_downLegR = FindPart("DownLegR");
		Physics.IgnoreCollision(_upLegL.GetComponent<Collider>(), _upLegR.GetComponent<Collider>());
		Physics.IgnoreCollision(_upArmL.GetComponent<Collider>(), _head.GetComponent<Collider>());
		Physics.IgnoreCollision(_upArmR.GetComponent<Collider>(), _head.GetComponent<Collider>());
		Physics.IgnoreCollision(_upArmL.GetComponent<Collider>(), _spine2.GetComponent<Collider>());
		Physics.IgnoreCollision(_upArmR.GetComponent<Collider>(), _spine2.GetComponent<Collider>());
		Physics.IgnoreCollision(_downArmL.GetComponent<Collider>(), _head.GetComponent<Collider>());
		Physics.IgnoreCollision(_downArmR.GetComponent<Collider>(), _head.GetComponent<Collider>());
		Physics.IgnoreCollision(_upArmL.GetComponent<Collider>(), _upArmR.GetComponent<Collider>());
		CurrentHealth = _health;
		if (Application.isPlaying)
		{
			_lifeColor = _color;
			_leftLife = GameObject.CreatePrimitive(PrimitiveType.Quad);
			UnityEngine.Object.DestroyImmediate(_leftLife.GetComponent<Collider>());
			_leftLife.name = "leftLife";
			Transform transform = _leftLife.transform;
			Vector3 lossyScale = this.transform.lossyScale;
			float thickness = _thickness;
			Vector3 localScale = new Vector3(lossyScale.x * thickness, lossyScale.y * thickness, lossyScale.z * thickness);
			transform.localScale = localScale;
			Transform transform2 = _leftLife.transform;
			transform2.parent = _downArmL.transform;
			Vector3 localPosition = new Vector3(0f, _downArmL.Length * -0.7f, -0.01f);
			_leftLife.transform.localPosition = localPosition;
			_leftLife.GetComponent<Renderer>().material = _spine3.QuadMaterial;
			_leftLifeMesh = _leftLife.GetComponent<MeshFilter>().mesh;
			Mesh leftLifeMesh = _leftLifeMesh;
			leftLifeMesh.colors = new Color[4] { _lifeColor, _lifeColor, _lifeColor, _lifeColor };
			_rightLife = GameObject.CreatePrimitive(PrimitiveType.Quad);
			UnityEngine.Object.DestroyImmediate(_rightLife.GetComponent<Collider>());
			_rightLife.name = "rightLife";
			Transform transform3 = _rightLife.transform;
			Vector3 lossyScale2 = this.transform.lossyScale;
			float thickness2 = _thickness;
			Vector3 localScale2 = new Vector3(lossyScale2.x * thickness2, lossyScale2.y * thickness2, lossyScale2.z * thickness2);
			transform3.localScale = localScale2;
			Transform transform4 = _rightLife.transform;
			transform4.parent = _downArmR.transform;
			Vector3 localPosition2 = new Vector3(0f, _downArmR.Length * -0.7f, -0.01f);
			_rightLife.transform.localPosition = localPosition2;
			_rightLife.GetComponent<Renderer>().material = _spine3.QuadMaterial;
			_rightLifeMesh = _rightLife.GetComponent<MeshFilter>().mesh;
			Mesh rightLifeMesh = _rightLifeMesh;
			rightLifeMesh.colors = new Color[4] { _lifeColor, _lifeColor, _lifeColor, _lifeColor };
			GameObject gameObject = new GameObject("weaponL");
			WeaponLTransform = gameObject.transform;
			Transform weaponLTransform = WeaponLTransform;
			weaponLTransform.parent = _downArmL.transform;
			Vector3 localPosition3 = new Vector3(0f, _downArmL.Length * -0.85f, 0.02f);
			WeaponLTransform.localPosition = localPosition3;
			Vector3 localEulerAngles = new Vector3(0f, 180f, -90f);
			WeaponLTransform.localEulerAngles = localEulerAngles;
			GameObject gameObject2 = new GameObject("weaponR");
			WeaponRTransform = gameObject2.transform;
			Transform weaponRTransform = WeaponRTransform;
			weaponRTransform.parent = _downArmR.transform;
			Vector3 localPosition4 = new Vector3(0f, _downArmR.Length * -0.85f, 0.02f);
			WeaponRTransform.localPosition = localPosition4;
			PlayerPrefInt flexibility = DeviceData.Flexibility;
			float num = (float)flexibility.Value * 0.1f;
			float damp = _damp;
			float spring = _spring;
			_damp = damp * (num * 0.5f * 4f);
			_spring = spring * (num * 4f);
			UpdateJointsSpring();
			int instanceID = GetInstanceID();
			SpriteRenderer headSpriteRenderer = _headSpriteRenderer;
			Id = instanceID;
			if (headSpriteRenderer != null)
			{
				_headOriginSpriteSize = _headSpriteRenderer.transform.localScale.x;
			}
			_headOriginThickness = _head.Thickness;
		}
	}

	private void Start()
	{
		Color = _color;
	}

	private void Update()
	{
		float timeToWait = TimeToWait;
		if (0f < timeToWait)
		{
			float num = (TimeToWait = timeToWait - Time.deltaTime);
			if (num < 0f)
			{
				TimeToWait = 0f;
			}
		}
	}

	public void ReleaseWeapons()
	{
		if (WeaponL != null)
		{
			BaseWeapon weaponL = WeaponL;
			if (weaponL.CanBeReleased)
			{
				weaponL.Release();
				WeaponL = null;
			}
		}
		if (WeaponR != null)
		{
			BaseWeapon weaponR = WeaponR;
			if (weaponR.CanBeReleased)
			{
				weaponR.Release();
				WeaponR = null;
			}
		}
	}

	public void Move(Vector2 direction)
	{
		if (CurrentHealth >= 1 && !IsStunned)
		{
			float num2;
			if (0f < direction.x)
			{
				num2 = 1f;
			}
			else
			{
				num2 = ((!(direction.x < 0f)) ? 0f : (-1f));
			}
			float num3;
			if (0f < direction.y)
			{
				num3 = 1f;
			}
			else
			{
				num3 = ((!(direction.y < 0f)) ? 0f : (-1f));
			}
			Vector3 force = new Vector3(num2 * _movingForce, num3 * _movingForce);
			_head.GetComponent<Rigidbody>().AddForce(force);
		}
	}

	public unsafe void Hit(int damage, float stunTime = 0f)
	{
		int health = _health;
		float r = _lifeColor.r;
		int num = CurrentHealth - damage;
		float a = _lifeColor.a;
		float g = _lifeColor.g;
		float b = _lifeColor.b;
		Mesh leftLifeMesh = _leftLifeMesh;
		CurrentHealth = num;
		float num2 = (float)num / (float)health;
		Color[] array = new Color[4];
		float value;
		if (num2 < 0f)
		{
			value = 0f;
		}
		else
		{
			value = ((!(1f < num2)) ? num2 : 1f);
		}
		int num3 = BitConverter.SingleToInt32Bits(value);
		float num4 = *(float*)(&num3);
		float g2 = g * num4 + 0f;
		float b2 = b * num4 + 0f;
		array[0].g = g2;
		array[0].b = b2;
		float r2 = (r + -1f) * *(float*)(&num3) + 1f;
		float a2 = (a + -1f) * *(float*)(&num3) + 1f;
		array[0].r = r2;
		array[0].a = a2;
		array[1] = new Color(r2, g2, b2, a2);
		array[2] = new Color(r2, g2, b2, a2);
		array[3] = new Color(r2, g2, b2, a2);
		leftLifeMesh.colors = array;
		Mesh rightLifeMesh = _rightLifeMesh;
		rightLifeMesh.colors = new Color[4]
		{
			new Color(r2, g2, b2, a2),
			new Color(r2, g2, b2, a2),
			new Color(r2, g2, b2, a2),
			new Color(r2, g2, b2, a2)
		};
		if (CurrentHealth >= 1)
		{
			if (0f < stunTime)
			{
				StartCoroutine(Stun(stunTime));
			}
			return;
		}
		CurrentHealth = 0;
		ReleaseWeapons();
		if (_stunnedParticles != null)
		{
			_stunnedParticles.Stop();
		}
		DestroyJoint(_spine3);
		DestroyJoint(_spine2);
		DestroyJoint(_spine1);
		DestroyJoint(_head);
		DestroyJoint(_upArmL);
		DestroyJoint(_upArmR);
		DestroyJoint(_downArmL);
		DestroyJoint(_downArmR);
		DestroyJoint(_upLegL);
		DestroyJoint(_upLegR);
		DestroyJoint(_downLegL);
		DestroyJoint(_downLegR);
	}

	private static void DestroyJoint(StickmanPart part)
	{
		Joint joint = part.GetComponent<Joint>();
		if (joint != null)
		{
			UnityEngine.Object.Destroy(joint);
		}
	}

	public void Heal()
	{
		if (CurrentHealth >= 1)
		{
			Mesh leftLifeMesh = _leftLifeMesh;
			CurrentHealth = _health;
			leftLifeMesh.colors = new Color[4] { _lifeColor, _lifeColor, _lifeColor, _lifeColor };
			Mesh rightLifeMesh = _rightLifeMesh;
			rightLifeMesh.colors = new Color[4] { _lifeColor, _lifeColor, _lifeColor, _lifeColor };
		}
	}

	public void Destroy()
	{
		if (WeaponL != null)
		{
			UnityEngine.Object.Destroy(WeaponL.gameObject);
		}
		if (WeaponR != null)
		{
			UnityEngine.Object.Destroy(WeaponR.gameObject);
		}
		UnityEngine.Object.Destroy(gameObject);
	}

	public void PrepareToReplay()
	{
		int num = 0;
		while (transform.childCount > num)
		{
			StickmanPart part = transform.GetChild(num).GetComponent<StickmanPart>();
			if (part != null)
			{
				HingeJoint joint = part.GetComponent<HingeJoint>();
				if (joint != null)
				{
					UnityEngine.Object.Destroy(joint);
				}
				Rigidbody body = part.GetComponent<Rigidbody>();
				if (body != null)
				{
					UnityEngine.Object.Destroy(body);
				}
				Collider col = part.GetComponent<Collider>();
				if (col != null)
				{
					UnityEngine.Object.Destroy(col);
				}
			}
			num++;
		}
		_leftLife.SetActive(value: false);
		_rightLife.SetActive(value: false);
	}

	public StickmanPose GetPose()
	{
		StickmanPose stickmanPose = new StickmanPose();
		Vector3 eulerAngles = _spine3.Transform.eulerAngles;
		StickmanPart spine = _spine2;
		stickmanPose.Spine3Angle = eulerAngles.z;
		Vector3 eulerAngles2 = spine.Transform.eulerAngles;
		StickmanPart spine2 = _spine1;
		stickmanPose.Spine2Angle = eulerAngles2.z;
		Vector3 eulerAngles3 = spine2.Transform.eulerAngles;
		StickmanPart head = _head;
		stickmanPose.Spine1Angle = eulerAngles3.z;
		Vector3 eulerAngles4 = head.Transform.eulerAngles;
		StickmanPart upArmL = _upArmL;
		stickmanPose.HeadAngle = eulerAngles4.z;
		Vector3 eulerAngles5 = upArmL.Transform.eulerAngles;
		StickmanPart upArmR = _upArmR;
		stickmanPose.UpArmLAngle = eulerAngles5.z;
		Vector3 eulerAngles6 = upArmR.Transform.eulerAngles;
		StickmanPart downArmL = _downArmL;
		stickmanPose.UpArmRAngle = eulerAngles6.z;
		Vector3 eulerAngles7 = downArmL.Transform.eulerAngles;
		StickmanPart downArmR = _downArmR;
		stickmanPose.DownArmLAngle = eulerAngles7.z;
		Vector3 eulerAngles8 = downArmR.Transform.eulerAngles;
		StickmanPart upLegL = _upLegL;
		stickmanPose.DownArmRAngle = eulerAngles8.z;
		Vector3 eulerAngles9 = upLegL.Transform.eulerAngles;
		StickmanPart upLegR = _upLegR;
		stickmanPose.UpLegLAngle = eulerAngles9.z;
		Vector3 eulerAngles10 = upLegR.Transform.eulerAngles;
		StickmanPart downLegL = _downLegL;
		stickmanPose.UpLegRAngle = eulerAngles10.z;
		Vector3 eulerAngles11 = downLegL.Transform.eulerAngles;
		StickmanPart downLegR = _downLegR;
		stickmanPose.DownLegLAngle = eulerAngles11.z;
		Vector3 eulerAngles12 = downLegR.Transform.eulerAngles;
		StickmanPart spine3 = _spine3;
		stickmanPose.DownLegRAngle = eulerAngles12.z;
		Vector3 position = spine3.Transform.position;
		stickmanPose.Spine3Position = new Vector2(position.x, position.y);
		Vector3 position2 = _spine2.Transform.position;
		stickmanPose.Spine2Position = position2;
		Vector3 position3 = _spine1.Transform.position;
		stickmanPose.Spine1Position = position3;
		Vector3 position4 = _head.Transform.position;
		stickmanPose.HeadPosition = position4;
		Vector3 position5 = _upArmL.Transform.position;
		stickmanPose.UpArmLPosition = position5;
		Vector3 position6 = _upArmR.Transform.position;
		stickmanPose.UpArmRPosition = position6;
		Vector3 position7 = _downArmL.Transform.position;
		stickmanPose.DownArmLPosition = position7;
		Vector3 position8 = _downArmR.Transform.position;
		stickmanPose.DownArmRPosition = position8;
		Vector3 position9 = _upLegL.Transform.position;
		stickmanPose.UpLegLPosition = position9;
		Vector3 position10 = _upLegR.Transform.position;
		stickmanPose.UpLegRPosition = position10;
		Vector3 position11 = _downLegL.Transform.position;
		stickmanPose.DownLegLPosition = position11;
		Vector3 position12 = _downLegR.Transform.position;
		stickmanPose.DownLegRPosition = position12;
		StickmanPart spine4 = _spine3;
		stickmanPose.Spine3Color = spine4.Color;
		StickmanPart spine5 = _spine2;
		stickmanPose.Spine2Color = spine5.Color;
		StickmanPart spine6 = _spine1;
		stickmanPose.Spine1Color = spine6.Color;
		StickmanPart head2 = _head;
		stickmanPose.HeadColor = head2.Color;
		StickmanPart upArmL2 = _upArmL;
		stickmanPose.UpArmLColor = upArmL2.Color;
		StickmanPart upArmR2 = _upArmR;
		stickmanPose.UpArmRColor = upArmR2.Color;
		StickmanPart downArmL2 = _downArmL;
		stickmanPose.DownArmLColor = downArmL2.Color;
		StickmanPart downArmR2 = _downArmR;
		stickmanPose.DownArmRColor = downArmR2.Color;
		StickmanPart upLegL2 = _upLegL;
		stickmanPose.UpLegLColor = upLegL2.Color;
		StickmanPart upLegR2 = _upLegR;
		stickmanPose.UpLegRColor = upLegR2.Color;
		StickmanPart downLegL2 = _downLegL;
		stickmanPose.DownLegLColor = downLegL2.Color;
		StickmanPart downLegR2 = _downLegR;
		stickmanPose.DownLegRColor = downLegR2.Color;
		return stickmanPose;
	}

	public unsafe void SetPose(StickmanPose poseStart, StickmanPose poseEnd, float time)
	{
		Vector3 eulerAngles = default;
		Vector3 eulerAngles2 = default;
		Vector3 eulerAngles3 = default;
		Vector3 eulerAngles4 = default;
		Vector3 eulerAngles5 = default;
		Vector3 eulerAngles6 = default;
		Vector3 eulerAngles7 = default;
		Vector3 eulerAngles8 = default;
		Vector3 eulerAngles9 = default;
		Vector3 eulerAngles10 = default;
		Vector3 eulerAngles11 = default;
		Vector3 position = default;
		Vector3 position2 = default;
		Vector3 position3 = default;
		Vector3 position4 = default;
		Vector3 position5 = default;
		Vector3 position6 = default;
		Vector3 position7 = default;
		Vector3 position8 = default;
		Vector3 position9 = default;
		Vector3 position10 = default;
		Vector3 position11 = default;
		Transform transform = _spine3.Transform;
		float num;
		if (time < 0f)
		{
			num = 0f;
		}
		else
		{
			num = ((!(1f < time)) ? time : 1f);
		}
		float spine3Angle = poseStart.Spine3Angle;
		float num2 = poseEnd.Spine3Angle - spine3Angle;
		ulong num3 = (uint)BitConverter.SingleToInt32Bits(num);
		float num4 = num2 + (float)Math.Floor(num2 / 360f) * -360f;
		float num5;
		if (num4 < 0f)
		{
			num5 = 0f;
		}
		else
		{
			num5 = ((!(360f < num4)) ? num4 : 360f);
		}
		Vector3 eulerAngles12 = new Vector3(0f, 0f, spine3Angle + num * ((!(180f < num5)) ? num5 : (num5 + -360f)));
		transform.eulerAngles = eulerAngles12;
		Transform transform2 = _spine2.Transform;
		float spine2Angle = poseStart.Spine2Angle;
		float num6 = poseEnd.Spine2Angle - spine2Angle;
		float num7 = num6 + (float)Math.Floor(num6 / 360f) * -360f;
		float num8;
		if (num7 < 0f)
		{
			num8 = 0f;
		}
		else
		{
			num8 = ((!(360f < num7)) ? num7 : 360f);
		}
		eulerAngles.x = 0f;
		eulerAngles.y = 0f;
		int num9 = (int)num3;
		eulerAngles.z = spine2Angle + *(float*)(&num9) * ((!(180f < num8)) ? num8 : (num8 + -360f));
		transform2.eulerAngles = eulerAngles;
		Transform transform3 = _spine1.Transform;
		float spine1Angle = poseStart.Spine1Angle;
		float num10 = poseEnd.Spine1Angle - spine1Angle;
		float num11 = num10 + (float)Math.Floor(num10 / 360f) * -360f;
		float num12;
		if (num11 < 0f)
		{
			num12 = 0f;
		}
		else
		{
			num12 = ((!(360f < num11)) ? num11 : 360f);
		}
		eulerAngles2.x = 0f;
		eulerAngles2.y = 0f;
		int num13 = (int)num3;
		eulerAngles2.z = spine1Angle + *(float*)(&num13) * ((!(180f < num12)) ? num12 : (num12 + -360f));
		transform3.eulerAngles = eulerAngles2;
		Transform transform4 = _head.Transform;
		float headAngle = poseStart.HeadAngle;
		float num14 = poseEnd.HeadAngle - headAngle;
		float num15 = num14 + (float)Math.Floor(num14 / 360f) * -360f;
		float num16;
		if (num15 < 0f)
		{
			num16 = 0f;
		}
		else
		{
			num16 = ((!(360f < num15)) ? num15 : 360f);
		}
		eulerAngles3.x = 0f;
		eulerAngles3.y = 0f;
		int num17 = (int)num3;
		eulerAngles3.z = headAngle + *(float*)(&num17) * ((!(180f < num16)) ? num16 : (num16 + -360f));
		transform4.eulerAngles = eulerAngles3;
		Transform transform5 = _upArmL.Transform;
		float upArmLAngle = poseStart.UpArmLAngle;
		float num18 = poseEnd.UpArmLAngle - upArmLAngle;
		float num19 = num18 + (float)Math.Floor(num18 / 360f) * -360f;
		float num20;
		if (num19 < 0f)
		{
			num20 = 0f;
		}
		else
		{
			num20 = ((!(360f < num19)) ? num19 : 360f);
		}
		eulerAngles4.x = 0f;
		eulerAngles4.y = 0f;
		int num21 = (int)num3;
		eulerAngles4.z = upArmLAngle + *(float*)(&num21) * ((!(180f < num20)) ? num20 : (num20 + -360f));
		transform5.eulerAngles = eulerAngles4;
		Transform transform6 = _upArmR.Transform;
		float upArmRAngle = poseStart.UpArmRAngle;
		float num22 = poseEnd.UpArmRAngle - upArmRAngle;
		float num23 = num22 + (float)Math.Floor(num22 / 360f) * -360f;
		float num24;
		if (num23 < 0f)
		{
			num24 = 0f;
		}
		else
		{
			num24 = ((!(360f < num23)) ? num23 : 360f);
		}
		eulerAngles5.x = 0f;
		eulerAngles5.y = 0f;
		int num25 = (int)num3;
		eulerAngles5.z = upArmRAngle + *(float*)(&num25) * ((!(180f < num24)) ? num24 : (num24 + -360f));
		transform6.eulerAngles = eulerAngles5;
		Transform transform7 = _downArmL.Transform;
		float downArmLAngle = poseStart.DownArmLAngle;
		float num26 = poseEnd.DownArmLAngle - downArmLAngle;
		float num27 = num26 + (float)Math.Floor(num26 / 360f) * -360f;
		float num28;
		if (num27 < 0f)
		{
			num28 = 0f;
		}
		else
		{
			num28 = ((!(360f < num27)) ? num27 : 360f);
		}
		eulerAngles6.x = 0f;
		eulerAngles6.y = 0f;
		int num29 = (int)num3;
		eulerAngles6.z = downArmLAngle + *(float*)(&num29) * ((!(180f < num28)) ? num28 : (num28 + -360f));
		transform7.eulerAngles = eulerAngles6;
		Transform transform8 = _downArmR.Transform;
		float downArmRAngle = poseStart.DownArmRAngle;
		float num30 = poseEnd.DownArmRAngle - downArmRAngle;
		float num31 = num30 + (float)Math.Floor(num30 / 360f) * -360f;
		float num32;
		if (num31 < 0f)
		{
			num32 = 0f;
		}
		else
		{
			num32 = ((!(360f < num31)) ? num31 : 360f);
		}
		eulerAngles7.x = 0f;
		eulerAngles7.y = 0f;
		int num33 = (int)num3;
		eulerAngles7.z = downArmRAngle + *(float*)(&num33) * ((!(180f < num32)) ? num32 : (num32 + -360f));
		transform8.eulerAngles = eulerAngles7;
		Transform transform9 = _upLegL.Transform;
		float upLegLAngle = poseStart.UpLegLAngle;
		float num34 = poseEnd.UpLegLAngle - upLegLAngle;
		float num35 = num34 + (float)Math.Floor(num34 / 360f) * -360f;
		float num36;
		if (num35 < 0f)
		{
			num36 = 0f;
		}
		else
		{
			num36 = ((!(360f < num35)) ? num35 : 360f);
		}
		eulerAngles8.x = 0f;
		eulerAngles8.y = 0f;
		int num37 = (int)num3;
		eulerAngles8.z = upLegLAngle + *(float*)(&num37) * ((!(180f < num36)) ? num36 : (num36 + -360f));
		transform9.eulerAngles = eulerAngles8;
		Transform transform10 = _upLegR.Transform;
		float upLegRAngle = poseStart.UpLegRAngle;
		float num38 = poseEnd.UpLegRAngle - upLegRAngle;
		float num39 = num38 + (float)Math.Floor(num38 / 360f) * -360f;
		float num40;
		if (num39 < 0f)
		{
			num40 = 0f;
		}
		else
		{
			num40 = ((!(360f < num39)) ? num39 : 360f);
		}
		eulerAngles9.x = 0f;
		eulerAngles9.y = 0f;
		int num41 = (int)num3;
		eulerAngles9.z = upLegRAngle + *(float*)(&num41) * ((!(180f < num40)) ? num40 : (num40 + -360f));
		transform10.eulerAngles = eulerAngles9;
		Transform transform11 = _downLegL.Transform;
		float downLegLAngle = poseStart.DownLegLAngle;
		float num42 = poseEnd.DownLegLAngle - downLegLAngle;
		float num43 = num42 + (float)Math.Floor(num42 / 360f) * -360f;
		float num44;
		if (num43 < 0f)
		{
			num44 = 0f;
		}
		else
		{
			num44 = ((!(360f < num43)) ? num43 : 360f);
		}
		eulerAngles10.x = 0f;
		eulerAngles10.y = 0f;
		int num45 = (int)num3;
		eulerAngles10.z = downLegLAngle + *(float*)(&num45) * ((!(180f < num44)) ? num44 : (num44 + -360f));
		transform11.eulerAngles = eulerAngles10;
		Transform transform12 = _downLegR.Transform;
		float downLegRAngle = poseStart.DownLegRAngle;
		float num46 = poseEnd.DownLegRAngle - downLegRAngle;
		float num47 = num46 + (float)Math.Floor(num46 / 360f) * -360f;
		float num48;
		if (num47 < 0f)
		{
			num48 = 0f;
		}
		else
		{
			num48 = ((!(360f < num47)) ? num47 : 360f);
		}
		eulerAngles11.x = 0f;
		eulerAngles11.y = 0f;
		int num49 = (int)num3;
		eulerAngles11.z = downLegRAngle + *(float*)(&num49) * ((!(180f < num48)) ? num48 : (num48 + -360f));
		transform12.eulerAngles = eulerAngles11;
		Vector2 spine3Position = poseStart.Spine3Position;
		float x = spine3Position.x;
		float y = spine3Position.y;
		Vector2 spine3Position2 = poseEnd.Spine3Position;
		int num50 = (int)num3;
		float num51 = *(float*)(&num50);
		_spine3.Transform.position = new Vector3(x + (spine3Position2.x - x) * num51, y + (spine3Position2.y - y) * num51);
		float x2 = poseStart.Spine2Position.x;
		float y2 = poseStart.Spine2Position.y;
		float x3 = poseEnd.Spine2Position.x;
		float y3 = poseEnd.Spine2Position.y;
		float z = poseStart.Spine2Position.z;
		int num52 = (int)num3;
		float num53 = *(float*)(&num52);
		position.x = x2 + (x3 - x2) * num53;
		position.y = y2 + (y3 - y2) * num53;
		position.z = z + *(float*)(&num52) * (poseEnd.Spine2Position.z - z);
		_spine2.Transform.position = position;
		float x4 = poseStart.Spine1Position.x;
		float y4 = poseStart.Spine1Position.y;
		float x5 = poseEnd.Spine1Position.x;
		float y5 = poseEnd.Spine1Position.y;
		float z2 = poseStart.Spine1Position.z;
		int num54 = (int)num3;
		float num55 = *(float*)(&num54);
		position2.x = x4 + (x5 - x4) * num55;
		position2.y = y4 + (y5 - y4) * num55;
		position2.z = z2 + *(float*)(&num54) * (poseEnd.Spine1Position.z - z2);
		_spine1.Transform.position = position2;
		float x6 = poseStart.HeadPosition.x;
		float y6 = poseStart.HeadPosition.y;
		float x7 = poseEnd.HeadPosition.x;
		float y7 = poseEnd.HeadPosition.y;
		float z3 = poseStart.HeadPosition.z;
		int num56 = (int)num3;
		float num57 = *(float*)(&num56);
		position3.x = x6 + (x7 - x6) * num57;
		position3.y = y6 + (y7 - y6) * num57;
		position3.z = z3 + *(float*)(&num56) * (poseEnd.HeadPosition.z - z3);
		_head.Transform.position = position3;
		float x8 = poseStart.UpArmLPosition.x;
		float y8 = poseStart.UpArmLPosition.y;
		float x9 = poseEnd.UpArmLPosition.x;
		float y9 = poseEnd.UpArmLPosition.y;
		float z4 = poseStart.UpArmLPosition.z;
		int num58 = (int)num3;
		float num59 = *(float*)(&num58);
		position4.x = x8 + (x9 - x8) * num59;
		position4.y = y8 + (y9 - y8) * num59;
		position4.z = z4 + *(float*)(&num58) * (poseEnd.UpArmLPosition.z - z4);
		_upArmL.Transform.position = position4;
		float x10 = poseStart.UpArmRPosition.x;
		float y10 = poseStart.UpArmRPosition.y;
		float x11 = poseEnd.UpArmRPosition.x;
		float y11 = poseEnd.UpArmRPosition.y;
		float z5 = poseStart.UpArmRPosition.z;
		int num60 = (int)num3;
		float num61 = *(float*)(&num60);
		position5.x = x10 + (x11 - x10) * num61;
		position5.y = y10 + (y11 - y10) * num61;
		position5.z = z5 + *(float*)(&num60) * (poseEnd.UpArmRPosition.z - z5);
		_upArmR.Transform.position = position5;
		float x12 = poseStart.DownArmLPosition.x;
		float y12 = poseStart.DownArmLPosition.y;
		float x13 = poseEnd.DownArmLPosition.x;
		float y13 = poseEnd.DownArmLPosition.y;
		float z6 = poseStart.DownArmLPosition.z;
		int num62 = (int)num3;
		float num63 = *(float*)(&num62);
		position6.x = x12 + (x13 - x12) * num63;
		position6.y = y12 + (y13 - y12) * num63;
		position6.z = z6 + *(float*)(&num62) * (poseEnd.DownArmLPosition.z - z6);
		_downArmL.Transform.position = position6;
		float x14 = poseStart.DownArmRPosition.x;
		float y14 = poseStart.DownArmRPosition.y;
		float x15 = poseEnd.DownArmRPosition.x;
		float y15 = poseEnd.DownArmRPosition.y;
		float z7 = poseStart.DownArmRPosition.z;
		int num64 = (int)num3;
		float num65 = *(float*)(&num64);
		position7.x = x14 + (x15 - x14) * num65;
		position7.y = y14 + (y15 - y14) * num65;
		position7.z = z7 + *(float*)(&num64) * (poseEnd.DownArmRPosition.z - z7);
		_downArmR.Transform.position = position7;
		float x16 = poseStart.UpLegLPosition.x;
		float y16 = poseStart.UpLegLPosition.y;
		float x17 = poseEnd.UpLegLPosition.x;
		float y17 = poseEnd.UpLegLPosition.y;
		float z8 = poseStart.UpLegLPosition.z;
		int num66 = (int)num3;
		float num67 = *(float*)(&num66);
		position8.x = x16 + (x17 - x16) * num67;
		position8.y = y16 + (y17 - y16) * num67;
		position8.z = z8 + *(float*)(&num66) * (poseEnd.UpLegLPosition.z - z8);
		_upLegL.Transform.position = position8;
		float x18 = poseStart.UpLegRPosition.x;
		float y18 = poseStart.UpLegRPosition.y;
		float x19 = poseEnd.UpLegRPosition.x;
		float y19 = poseEnd.UpLegRPosition.y;
		float z9 = poseStart.UpLegRPosition.z;
		int num68 = (int)num3;
		float num69 = *(float*)(&num68);
		position9.x = x18 + (x19 - x18) * num69;
		position9.y = y18 + (y19 - y18) * num69;
		position9.z = z9 + *(float*)(&num68) * (poseEnd.UpLegRPosition.z - z9);
		_upLegR.Transform.position = position9;
		float x20 = poseStart.DownLegLPosition.x;
		float y20 = poseStart.DownLegLPosition.y;
		float x21 = poseEnd.DownLegLPosition.x;
		float y21 = poseEnd.DownLegLPosition.y;
		float z10 = poseStart.DownLegLPosition.z;
		int num70 = (int)num3;
		float num71 = *(float*)(&num70);
		position10.x = x20 + (x21 - x20) * num71;
		position10.y = y20 + (y21 - y20) * num71;
		position10.z = z10 + *(float*)(&num70) * (poseEnd.DownLegLPosition.z - z10);
		_downLegL.Transform.position = position10;
		float x22 = poseStart.DownLegRPosition.x;
		float y22 = poseStart.DownLegRPosition.y;
		float x23 = poseEnd.DownLegRPosition.x;
		float y23 = poseEnd.DownLegRPosition.y;
		float z11 = poseStart.DownLegRPosition.z;
		int num72 = (int)num3;
		float num73 = *(float*)(&num72);
		position11.x = x22 + (x23 - x22) * num73;
		position11.y = y22 + (y23 - y22) * num73;
		position11.z = z11 + *(float*)(&num72) * (poseEnd.DownLegRPosition.z - z11);
		_downLegR.Transform.position = position11;
		float r = poseStart.Spine3Color.r;
		float g = poseStart.Spine3Color.g;
		float b = poseStart.Spine3Color.b;
		float a = poseStart.Spine3Color.a;
		float r2 = poseEnd.Spine3Color.r;
		float g2 = poseEnd.Spine3Color.g;
		float b2 = poseEnd.Spine3Color.b;
		float a2 = poseEnd.Spine3Color.a;
		int num74 = (int)num3;
		float num75 = *(float*)(&num74);
		_spine3.SetColor(new Color(r + (r2 - r) * num75, g + (g2 - g) * num75, b + (b2 - b) * num75, a + (a2 - a) * num75), withBase: false);
		float r3 = poseStart.Spine2Color.r;
		float g3 = poseStart.Spine2Color.g;
		float b3 = poseStart.Spine2Color.b;
		float a3 = poseStart.Spine2Color.a;
		float r4 = poseEnd.Spine2Color.r;
		float g4 = poseEnd.Spine2Color.g;
		float b4 = poseEnd.Spine2Color.b;
		float a4 = poseEnd.Spine2Color.a;
		int num76 = (int)num3;
		float num77 = *(float*)(&num76);
		_spine2.SetColor(new Color(r3 + (r4 - r3) * num77, g3 + (g4 - g3) * num77, b3 + (b4 - b3) * num77, a3 + (a4 - a3) * num77), withBase: false);
		float r5 = poseStart.Spine1Color.r;
		float g5 = poseStart.Spine1Color.g;
		float b5 = poseStart.Spine1Color.b;
		float a5 = poseStart.Spine1Color.a;
		float r6 = poseEnd.Spine1Color.r;
		float g6 = poseEnd.Spine1Color.g;
		float b6 = poseEnd.Spine1Color.b;
		float a6 = poseEnd.Spine1Color.a;
		int num78 = (int)num3;
		float num79 = *(float*)(&num78);
		_spine1.SetColor(new Color(r5 + (r6 - r5) * num79, g5 + (g6 - g5) * num79, b5 + (b6 - b5) * num79, a5 + (a6 - a5) * num79), withBase: false);
		float r7 = poseStart.HeadColor.r;
		float g7 = poseStart.HeadColor.g;
		float b7 = poseStart.HeadColor.b;
		float a7 = poseStart.HeadColor.a;
		float r8 = poseEnd.HeadColor.r;
		float g8 = poseEnd.HeadColor.g;
		float b8 = poseEnd.HeadColor.b;
		float a8 = poseEnd.HeadColor.a;
		int num80 = (int)num3;
		float num81 = *(float*)(&num80);
		_head.SetColor(new Color(r7 + (r8 - r7) * num81, g7 + (g8 - g7) * num81, b7 + (b8 - b7) * num81, a7 + (a8 - a7) * num81), withBase: false);
		float r9 = poseStart.UpArmLColor.r;
		float g9 = poseStart.UpArmLColor.g;
		float b9 = poseStart.UpArmLColor.b;
		float a9 = poseStart.UpArmLColor.a;
		float r10 = poseEnd.UpArmLColor.r;
		float g10 = poseEnd.UpArmLColor.g;
		float b10 = poseEnd.UpArmLColor.b;
		float a10 = poseEnd.UpArmLColor.a;
		int num82 = (int)num3;
		float num83 = *(float*)(&num82);
		_upArmL.SetColor(new Color(r9 + (r10 - r9) * num83, g9 + (g10 - g9) * num83, b9 + (b10 - b9) * num83, a9 + (a10 - a9) * num83), withBase: false);
		float r11 = poseStart.UpArmRColor.r;
		float g11 = poseStart.UpArmRColor.g;
		float b11 = poseStart.UpArmRColor.b;
		float a11 = poseStart.UpArmRColor.a;
		float r12 = poseEnd.UpArmRColor.r;
		float g12 = poseEnd.UpArmRColor.g;
		float b12 = poseEnd.UpArmRColor.b;
		float a12 = poseEnd.UpArmRColor.a;
		int num84 = (int)num3;
		float num85 = *(float*)(&num84);
		_upArmR.SetColor(new Color(r11 + (r12 - r11) * num85, g11 + (g12 - g11) * num85, b11 + (b12 - b11) * num85, a11 + (a12 - a11) * num85), withBase: false);
		float r13 = poseStart.DownArmLColor.r;
		float g13 = poseStart.DownArmLColor.g;
		float b13 = poseStart.DownArmLColor.b;
		float a13 = poseStart.DownArmLColor.a;
		float r14 = poseEnd.DownArmLColor.r;
		float g14 = poseEnd.DownArmLColor.g;
		float b14 = poseEnd.DownArmLColor.b;
		float a14 = poseEnd.DownArmLColor.a;
		int num86 = (int)num3;
		float num87 = *(float*)(&num86);
		_downArmL.SetColor(new Color(r13 + (r14 - r13) * num87, g13 + (g14 - g13) * num87, b13 + (b14 - b13) * num87, a13 + (a14 - a13) * num87), withBase: false);
		float r15 = poseStart.DownArmRColor.r;
		float g15 = poseStart.DownArmRColor.g;
		float b15 = poseStart.DownArmRColor.b;
		float a15 = poseStart.DownArmRColor.a;
		float r16 = poseEnd.DownArmRColor.r;
		float g16 = poseEnd.DownArmRColor.g;
		float b16 = poseEnd.DownArmRColor.b;
		float a16 = poseEnd.DownArmRColor.a;
		int num88 = (int)num3;
		float num89 = *(float*)(&num88);
		_downArmR.SetColor(new Color(r15 + (r16 - r15) * num89, g15 + (g16 - g15) * num89, b15 + (b16 - b15) * num89, a15 + (a16 - a15) * num89), withBase: false);
		float r17 = poseStart.UpLegLColor.r;
		float g17 = poseStart.UpLegLColor.g;
		float b17 = poseStart.UpLegLColor.b;
		float a17 = poseStart.UpLegLColor.a;
		float r18 = poseEnd.UpLegLColor.r;
		float g18 = poseEnd.UpLegLColor.g;
		float b18 = poseEnd.UpLegLColor.b;
		float a18 = poseEnd.UpLegLColor.a;
		int num90 = (int)num3;
		float num91 = *(float*)(&num90);
		_upLegL.SetColor(new Color(r17 + (r18 - r17) * num91, g17 + (g18 - g17) * num91, b17 + (b18 - b17) * num91, a17 + (a18 - a17) * num91), withBase: false);
		float r19 = poseStart.UpLegRColor.r;
		float g19 = poseStart.UpLegRColor.g;
		float b19 = poseStart.UpLegRColor.b;
		float a19 = poseStart.UpLegRColor.a;
		float r20 = poseEnd.UpLegRColor.r;
		float g20 = poseEnd.UpLegRColor.g;
		float b20 = poseEnd.UpLegRColor.b;
		float a20 = poseEnd.UpLegRColor.a;
		int num92 = (int)num3;
		float num93 = *(float*)(&num92);
		_upLegR.SetColor(new Color(r19 + (r20 - r19) * num93, g19 + (g20 - g19) * num93, b19 + (b20 - b19) * num93, a19 + (a20 - a19) * num93), withBase: false);
		float r21 = poseStart.DownLegLColor.r;
		float g21 = poseStart.DownLegLColor.g;
		float b21 = poseStart.DownLegLColor.b;
		float a21 = poseStart.DownLegLColor.a;
		float r22 = poseEnd.DownLegLColor.r;
		float g22 = poseEnd.DownLegLColor.g;
		float b22 = poseEnd.DownLegLColor.b;
		float a22 = poseEnd.DownLegLColor.a;
		int num94 = (int)num3;
		float num95 = *(float*)(&num94);
		_downLegL.SetColor(new Color(r21 + (r22 - r21) * num95, g21 + (g22 - g21) * num95, b21 + (b22 - b21) * num95, a21 + (a22 - a21) * num95), withBase: false);
		float r23 = poseStart.DownLegRColor.r;
		float g23 = poseStart.DownLegRColor.g;
		float b23 = poseStart.DownLegRColor.b;
		float a23 = poseStart.DownLegRColor.a;
		float r24 = poseEnd.DownLegRColor.r;
		float g24 = poseEnd.DownLegRColor.g;
		float b24 = poseEnd.DownLegRColor.b;
		float a24 = poseEnd.DownLegRColor.a;
		int num96 = (int)num3;
		float num97 = *(float*)(&num96);
		_downLegR.SetColor(new Color(r23 + (r24 - r23) * num97, g23 + (g24 - g23) * num97, b23 + (b24 - b23) * num97, a23 + (a24 - a23) * num97), withBase: false);
	}

	public void SetHead(int index)
	{
		Sprite[] headSprites = _headSprites;
		if (headSprites != null && headSprites.Length > index && !(_headSpriteRenderer == null))
		{
			_headSpriteRenderer.sprite = _headSprites[index];
		}
	}

	public void SetHeadColor(Color color)
	{
		_head.SetColor(color);
	}

	public void SetBodyColor(Color color1, Color color2)
	{
		_spine3.SetColor(color1);
		_spine2.SetColor(color1);
		_spine1.SetColor(color1);
		_upArmL.SetColor(color1);
		_upArmR.SetColor(color1);
		_downArmL.SetColor(color2);
		_downArmR.SetColor(color2);
		Mesh leftLifeMesh = _leftLifeMesh;
		_lifeColor = color2;
		leftLifeMesh.colors = new Color[4] { _lifeColor, _lifeColor, _lifeColor, _lifeColor };
		Mesh rightLifeMesh = _rightLifeMesh;
		rightLifeMesh.colors = new Color[4] { _lifeColor, _lifeColor, _lifeColor, _lifeColor };
	}

	public void SetLegsColor(Color color1, Color color2)
	{
		_upLegL.SetColor(color1);
		_upLegR.SetColor(color1);
		_downLegL.SetColor(color2);
		_downLegR.SetColor(color2);
	}

	private void UpdateMass()
	{
		_spine3.GetComponent<Rigidbody>().mass = _partMass;
		_spine2.GetComponent<Rigidbody>().mass = _partMass;
		_spine1.GetComponent<Rigidbody>().mass = _partMass;
		_head.GetComponent<Rigidbody>().mass = _partMass << 1;
		_upArmL.GetComponent<Rigidbody>().mass = _partMass;
		_upArmR.GetComponent<Rigidbody>().mass = _partMass;
		_downArmL.GetComponent<Rigidbody>().mass = _partMass;
		_downArmR.GetComponent<Rigidbody>().mass = _partMass;
		_upLegL.GetComponent<Rigidbody>().mass = _partMass;
		_upLegR.GetComponent<Rigidbody>().mass = _partMass;
		_downLegL.GetComponent<Rigidbody>().mass = _partMass;
		_downLegR.GetComponent<Rigidbody>().mass = _partMass;
	}

	private void UpdateSize()
	{
		float num = _height * 0.125f;
		_spine3.Length = num;
		_spine3.Thickness = _thickness;
		_spine2.Length = num;
		_spine2.Thickness = _thickness;
		Transform transform = _spine2.transform;
		transform.parent = _spine3.transform;
		Vector3 localPosition = new Vector3(0f, 0f - _spine3.Length);
		_spine2.transform.localPosition = localPosition;
		_spine1.Length = num;
		_spine1.Thickness = _thickness;
		Transform transform2 = _spine1.transform;
		transform2.parent = _spine2.transform;
		Vector3 localPosition2 = new Vector3(0f, 0f - _spine2.Length);
		_spine1.transform.localPosition = localPosition2;
		_head.Length = 0f;
		_head.Thickness = _thickness * 2.5f;
		Transform transform3 = _head.transform;
		transform3.parent = _spine1.transform;
		Vector3 localPosition3 = new Vector3(0f, 0f - _spine1.Length);
		_head.transform.localPosition = localPosition3;
		Transform transform4 = _head.transform;
		Vector3 localPosition4 = transform4.localPosition;
		Vector3 localPosition5 = new Vector3(localPosition4.x, localPosition4.y + _head.Thickness * -0.33f, localPosition4.z);
		transform4.localPosition = localPosition5;
		float length = num * 1.25f;
		_upArmL.Length = length;
		_upArmL.Thickness = _thickness;
		Transform transform5 = _upArmL.transform;
		transform5.parent = _spine1.transform;
		Transform transform6 = _upArmL.transform;
		float length2 = _spine1.Length;
		float thickness = _spine1.Thickness;
		transform6.localPosition = new Vector3(thickness * 0.5f, length2 * -0.3f);
		_upArmR.Length = length;
		_upArmR.Thickness = _thickness;
		Transform transform7 = _upArmR.transform;
		transform7.parent = _spine1.transform;
		Transform transform8 = _upArmR.transform;
		float length3 = _spine1.Length;
		float thickness2 = _spine1.Thickness;
		transform8.localPosition = new Vector3(thickness2 * -0.5f, length3 * -0.3f);
		_downArmL.Length = length;
		_downArmL.Thickness = _thickness;
		Transform transform9 = _downArmL.transform;
		transform9.parent = _upArmL.transform;
		Vector3 localPosition6 = new Vector3(0f, 0f - _upArmL.Length);
		_downArmL.transform.localPosition = localPosition6;
		_downArmR.Length = length;
		_downArmR.Thickness = _thickness;
		Transform transform10 = _downArmR.transform;
		transform10.parent = _upArmR.transform;
		Vector3 localPosition7 = new Vector3(0f, 0f - _upArmR.Length);
		_downArmR.transform.localPosition = localPosition7;
		float length4 = num + num;
		_upLegL.Length = length4;
		_upLegL.Thickness = _thickness;
		Transform transform11 = _upLegL.transform;
		transform11.parent = _spine3.transform;
		Transform transform12 = _upLegL.transform;
		transform12.localPosition = Vector3.zero;
		_upLegR.Length = length4;
		_upLegR.Thickness = _thickness;
		Transform transform13 = _upLegR.transform;
		transform13.parent = _spine3.transform;
		Transform transform14 = _upLegR.transform;
		transform14.localPosition = Vector3.zero;
		_downLegL.Length = length4;
		_downLegL.Thickness = _thickness;
		Transform transform15 = _downLegL.transform;
		transform15.parent = _upLegL.transform;
		Vector3 localPosition8 = new Vector3(0f, 0f - _upLegL.Length);
		_downLegL.transform.localPosition = localPosition8;
		_downLegR.Length = length4;
		_downLegR.Thickness = _thickness;
		Transform transform16 = _downLegR.transform;
		transform16.parent = _upLegR.transform;
		Vector3 localPosition9 = new Vector3(0f, 0f - _upLegR.Length);
		_downLegR.transform.localPosition = localPosition9;
		_leftLife.transform.parent = null;
		Transform transform17 = _leftLife.transform;
		Vector3 lossyScale = this.transform.lossyScale;
		float thickness3 = _thickness;
		Vector3 localScale = new Vector3(lossyScale.x * thickness3, lossyScale.y * thickness3, lossyScale.z * thickness3);
		transform17.localScale = localScale;
		Transform transform18 = _leftLife.transform;
		transform18.parent = _downArmL.transform;
		Vector3 localPosition10 = new Vector3(0f, _downArmL.Length * -0.7f, -0.01f);
		_leftLife.transform.localPosition = localPosition10;
		_rightLife.transform.parent = null;
		Transform transform19 = _rightLife.transform;
		Vector3 lossyScale2 = this.transform.lossyScale;
		float thickness4 = _thickness;
		Vector3 localScale2 = new Vector3(lossyScale2.x * thickness4, lossyScale2.y * thickness4, lossyScale2.z * thickness4);
		transform19.localScale = localScale2;
		Transform transform20 = _rightLife.transform;
		transform20.parent = _downArmR.transform;
		Vector3 localPosition11 = new Vector3(0f, _downArmR.Length * -0.7f, -0.01f);
		_rightLife.transform.localPosition = localPosition11;
		Transform transform21 = _spine3.transform;
		transform21.parent = this.transform;
		Transform transform22 = _spine2.transform;
		transform22.parent = this.transform;
		Transform transform23 = _spine1.transform;
		transform23.parent = this.transform;
		Transform transform24 = _head.transform;
		transform24.parent = this.transform;
		Transform transform25 = _upArmL.transform;
		transform25.parent = this.transform;
		Transform transform26 = _upArmR.transform;
		transform26.parent = this.transform;
		Transform transform27 = _downArmL.transform;
		transform27.parent = this.transform;
		Transform transform28 = _downArmR.transform;
		transform28.parent = this.transform;
		Transform transform29 = _upLegL.transform;
		transform29.parent = this.transform;
		Transform transform30 = _upLegR.transform;
		transform30.parent = this.transform;
		Transform transform31 = _downLegL.transform;
		transform31.parent = this.transform;
		Transform transform32 = _downLegR.transform;
		transform32.parent = this.transform;
		RenewJoints();
		if (!(_headSpriteRenderer == null))
		{
			Transform transform33 = _headSpriteRenderer.transform;
			float thickness5 = _head.Thickness;
			float headOriginThickness = _headOriginThickness;
			float x = Vector3.one.x;
			float y = Vector3.one.y;
			float headOriginSpriteSize = _headOriginSpriteSize;
			Vector3 localScale3 = new Vector3(x * thickness5 / headOriginThickness * headOriginSpriteSize, y * thickness5 / headOriginThickness * headOriginSpriteSize, Vector3.one.z * thickness5 / headOriginThickness * headOriginSpriteSize);
			transform33.localScale = localScale3;
		}
	}

	private void UpdateJointsSpring()
	{
		int childCount = transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = transform.GetChild(i);
			HingeJoint joint = child.GetComponent<HingeJoint>();
			if (joint == null)
			{
				continue;
			}
			JointSpring spring = joint.spring;
			spring.spring = _spring * (child.name.Contains("Spine") ? 1.5f : 1f);
			spring.damper = _damp;
			spring.targetPosition = 0f;
			joint.spring = spring;
			joint.enablePreprocessing = false;
		}
	}

	private void RenewJoints()
	{
		int childCount = transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = transform.GetChild(i);
			HingeJoint oldJoint = child.GetComponent<HingeJoint>();
			if (oldJoint == null)
			{
				continue;
			}
			JointLimits limits = oldJoint.limits;
			Rigidbody connectedBody = oldJoint.connectedBody;
			JointSpring spring = oldJoint.spring;
			UnityEngine.Object.DestroyImmediate(oldJoint);
			HingeJoint hingeJoint = child.gameObject.AddComponent<HingeJoint>();
			hingeJoint.connectedBody = connectedBody;
			hingeJoint.axis = Vector3.forward;
			hingeJoint.useLimits = true;
			hingeJoint.limits = limits;
			hingeJoint.useSpring = true;
			hingeJoint.spring = spring;
			hingeJoint.enablePreprocessing = false;
		}
	}

	private StickmanPart CreatePart(string partName, StickmanPart parent, float length, float thickness, float mass, int limits, bool twoSides = true, int angle = 0)
	{
		StickmanPart stickmanPart = StickmanPart.Create(partName, length, thickness, mass, twoSides);
		if (parent == null)
		{
			Transform transform = stickmanPart.transform;
			transform.parent = this.transform;
			Transform transform2 = stickmanPart.transform;
			transform2.localPosition = Vector3.zero;
		}
		else
		{
			Transform transform3 = stickmanPart.transform;
			transform3.parent = parent.transform;
			Vector3 localPosition = new Vector3(0f, 0f - parent.Length);
			stickmanPart.transform.localPosition = localPosition;
			HingeJoint hingeJoint = stickmanPart.gameObject.AddComponent<HingeJoint>();
			hingeJoint.connectedBody = parent.GetComponent<Rigidbody>();
			hingeJoint.axis = Vector3.forward;
			hingeJoint.useLimits = true;
			hingeJoint.limits = new JointLimits
			{
				max = limits,
				min = -limits,
				bounciness = 0.5f
			};
			hingeJoint.useSpring = true;
			hingeJoint.enablePreprocessing = false;
		}
		stickmanPart.transform.localEulerAngles = new Vector3(0f, 0f, angle);
		return stickmanPart;
	}

	[IteratorStateMachine(typeof(Stun__d__148))]
	private IEnumerator Stun(float time)
	{
		//yield-return decompiler failed: Unable to find 'return true' for yield return
		Stun__d__148 obj = new Stun__d__148(0);
		obj.__4__this = this;
		obj.time = time;
		return obj;
	}
}

