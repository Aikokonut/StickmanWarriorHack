using System;
using System.Collections;
using UnityEngine;
using VG.Utilites;

[ExecuteInEditMode]
[AddComponentMenu("")]
public class StickmanPart : MonoBehaviour
{
	[SerializeField]
	private Color _color = new Color(1f, 1f, 1f);

	[SerializeField]
	private bool _twoSides = true;

	[SerializeField]
	private float _length = 1f;

	[SerializeField]
	private float _thickness = 1f;

	[SerializeField]
	private bool _canHit;

	[SerializeField]
	private bool _canGetHit;

	private GameObject _circleStart;

	private GameObject _circleEnd;

	private GameObject _quad;

	private Rigidbody _rigidbody;

	private Game _game;

	private Mesh _startMesh;

	private Mesh _bodyMesh;

	private Mesh _endMesh;

	private float _time;

	private Color _baseColor;

	public Stickman Stickman { get; private set; }

	public bool TwoSides
	{
		get
		{
			return _twoSides;
		}
		set
		{
			_twoSides = value;
			UpdatePart();
		}
	}

	public float Length
	{
		get
		{
			return _length;
		}
		set
		{
			ref float length = ref _length;
			float num;
			if (value < 0f)
			{
				num = 0f;
			}
			else
			{
				num = ((!(3.4028235E+38f < value)) ? value : 3.4028235E+38f);
			}
			length = num;
			UpdatePart();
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
			ref float thickness = ref _thickness;
			float num;
			if (value < 0f)
			{
				num = 0f;
			}
			else
			{
				num = ((!(3.4028235E+38f < value)) ? value : 3.4028235E+38f);
			}
			thickness = num;
			UpdatePart();
		}
	}

	public bool CanHit
	{
		get
		{
			return _canHit;
		}
		set
		{
			_canHit = value;
		}
	}

	public bool CanGetHit
	{
		get
		{
			return _canGetHit;
		}
		set
		{
			_canGetHit = value;
		}
	}

	public Color Color
	{
		get
		{
			return _color;
		}
		private set
		{
			_color = value;
			if (Application.isPlaying)
			{
				Mesh startMesh = _startMesh;
				startMesh.colors = new Color[4] { _color, _color, _color, _color };
				Mesh bodyMesh = _bodyMesh;
				bodyMesh.colors = new Color[4] { _color, _color, _color, _color };
				Mesh endMesh = _endMesh;
				endMesh.colors = new Color[4] { _color, _color, _color, _color };
			}
		}
	}

	public Material QuadMaterial
	{
		get
		{
			__Rewind.Note("1 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on");
			long num = 0L;
			if (_quad != null)
			{
				return _quad.GetComponent<Renderer>().sharedMaterial;
			}
			return null;
		}
	}

	public Material CircleMaterial
	{
		get
		{
			__Rewind.Note("1 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on");
			long num = 0L;
			if (_circleStart != null)
			{
				return _circleStart.GetComponent<Renderer>().sharedMaterial;
			}
			return null;
		}
	}

	public Transform Transform { get; private set; }

	public Rigidbody Rigidbody => _rigidbody;

	private void Awake()
	{
		__Rewind.Note("3 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on");
		long bits = 0L;
		_game = UnityEngine.Object.FindFirstObjectByType<Game>();
		Transform = transform;
		_quad = Transform.Find("body").gameObject;
		_circleStart = Transform.Find("start").gameObject;
		_circleEnd = Transform.Find("end").gameObject;
		if (Application.isPlaying)
		{
			_startMesh = _circleStart.GetComponent<MeshFilter>().mesh;
			_bodyMesh = _quad.GetComponent<MeshFilter>().mesh;
			_endMesh = _circleEnd.GetComponent<MeshFilter>().mesh;
			float r = _color.r;
			float g = _color.g;
			float b = _color.b;
			float a = _color.a;
			_baseColor = new Color(r, g, b, a);
			Color color = new Color(r, g, b, a);
			Color = color;
		}
		if (Transform.parent != null)
		{
			Stickman = Transform.parent.GetComponent<Stickman>();
		}
		_rigidbody = GetComponent<Rigidbody>();
		UpdatePart();
	}

	private void Update()
	{
		if (_time != 0f)
		{
			float num = Time.time - _time;
			float num2 = num + num;
			if (1f < num2)
			{
				Transform transform = Transform;
				_time = 0f;
				Vector3 localPosition = transform.localPosition;
				Vector3 localPosition2 = Transform.localPosition;
				Vector3 localPosition3 = new Vector3(localPosition.x, localPosition2.y);
				transform.localPosition = localPosition3;
			}
			else
			{
				float g = _baseColor.g;
				float b = _baseColor.b;
				float num3 = ((!(num2 < 0f)) ? num2 : 0f);
				Color color = new Color(num3 * (_baseColor.r + -1f) + 1f, g * num3 + 0f, b * num3 + 0f, num3 * (_baseColor.a + -1f) + 1f);
				Color = color;
			}
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		StickmanPart other = collision.gameObject.GetComponent<StickmanPart>();
		if (other == null || other.Stickman == Stickman)
		{
			return;
		}
		if (Stickman == null || Stickman.CurrentHealth < 1)
		{
			return;
		}
		if (other.Stickman == null || other.Stickman.CurrentHealth < 1 || Stickman.IsPlayer == other.Stickman.IsPlayer)
		{
			return;
		}
		if (_rigidbody == null || other._rigidbody == null)
		{
			return;
		}
		Vector3 linearVelocity = _rigidbody.linearVelocity;
		Vector3 linearVelocity2 = other._rigidbody.linearVelocity;
		if (linearVelocity.sqrMagnitude < linearVelocity2.sqrMagnitude)
		{
			return;
		}
		Vector3 point = collision.contacts[0].point;
		if (_canHit || other._canHit)
		{
			Vector3 position = _rigidbody.position;
			Vector3 normalized = (position - point).normalized;
			StartForce(new Vector2(normalized.x, normalized.y) * _game.BlowForce, new Vector2(point.x, point.y), _game.BlowTime);
			Vector3 position3 = other._rigidbody.position;
			Vector3 normalized2 = (position3 - point).normalized;
			other.StartForce(new Vector2(normalized2.x, normalized2.y) * _game.BlowForce, new Vector2(point.x, point.y), _game.BlowTime);
			if (_canHit && other.CanGetHit)
			{
				int damage = Stickman.Damage;
				bool crit = UnityEngine.Random.value * 100f <= Stickman.CriticalChance;
				if (crit)
				{
					damage <<= 1;
				}
				string attack = name.Contains("Head") ? "Butt" : (name.Contains("Arm") ? "Punch" : (name.Contains("Leg") ? "Kick" : string.Empty));
				string partName = other.name.Contains("Head") ? "Head" : (other.name.Contains("Arm") ? "Arm" : (other.name.Contains("Leg") ? "Leg" : (other.name.Contains("Spine") ? "Body" : string.Empty)));
				string text;
				Color color;
				if (App.GameType == GameType.RPGMode)
				{
					text = crit ? (Sl.GetValue("CRIT.") + " -" + damage) : ("-" + damage);
					color = crit ? new Color(1f, 0.5f, 0.25f) : Color.white;
				}
				else
				{
					text = partName + " " + attack;
					color = Color.white;
				}
				_game.CreateText(text, color, new Vector2(point.x, point.y));
				float stunTime = 0f;
				if (other.name.Contains("Head"))
				{
					other.Stickman.ReleaseWeapons();
					if (50f < collision.relativeVelocity.magnitude)
					{
						stunTime = Stickman.StunningTime;
					}
				}
				_game.CreateHitParticles(new Vector2(point.x, point.y), withCircle: true);
				other.Stickman.Hit(damage, stunTime);
				other.Blink();
				if (other.Stickman.CurrentHealth > 0)
				{
					_game.PlayHitSound();
				}
				else
				{
					_game.PlayDeathSound();
				}
				_game.SlowMo(other.Stickman.CurrentHealth <= 0);
			}
		}
	}


	public static StickmanPart Create(string name = "Part", float length = 1f, float thickness = 1f, float mass = 1f, bool twoSides = false)
	{
		long bits = 0L;
		GameObject gameObject = new GameObject(name);
		StickmanPart stickmanPart = gameObject.AddComponent<StickmanPart>();
		stickmanPart._length = length;
		stickmanPart._thickness = thickness;
		stickmanPart._twoSides = twoSides;
		stickmanPart._rigidbody = stickmanPart.gameObject.AddComponent<Rigidbody>();
		stickmanPart._rigidbody.mass = mass;
		stickmanPart._rigidbody.constraints = (RigidbodyConstraints)56;
		stickmanPart._rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
		stickmanPart._quad = UnityEngine.Object.Instantiate(stickmanPart._game.QuadPrefab);
		stickmanPart._quad.name = "body";
		stickmanPart._quad.transform.parent = stickmanPart.Transform;
		stickmanPart._circleStart = UnityEngine.Object.Instantiate(stickmanPart._game.CirclePrefab);
		stickmanPart._circleStart.name = "start";
		stickmanPart._circleStart.transform.parent = stickmanPart.Transform;
		stickmanPart._circleEnd = UnityEngine.Object.Instantiate(stickmanPart._game.CirclePrefab);
		stickmanPart._circleEnd.name = "end";
		stickmanPart._circleEnd.transform.parent = stickmanPart.Transform;
		stickmanPart.UpdatePart();
		return stickmanPart;
	}

	public void Blink()
	{
		_time = Time.time;
		Transform transform = this.transform;
		Vector3 localPosition = this.transform.localPosition;
		Vector3 localPosition2 = this.transform.localPosition;
		Vector3 localPosition3 = new Vector3(localPosition.x, localPosition2.y, -0.1f);
		transform.localPosition = localPosition3;
	}

	public void SetColor(Color color, bool withBase = true)
	{
		if (withBase)
		{
			_baseColor = color;
			_color = color;
		}
		Color = color;
	}

	private void UpdatePart()
	{
		__Rewind.Note("5 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on");
		long num = 0L;
		Transform transform = _quad.transform;
		transform.parent = this.transform;
		Vector3 localScale = new Vector3(_thickness, _length, 1f);
		_quad.transform.localScale = localScale;
		Transform transform2 = _quad.transform;
		float length = _length;
		Vector3 localPosition = new Vector3(0f, length * -0.5f, _quad.transform.localPosition.z);
		transform2.localPosition = localPosition;
		Transform transform3 = _circleStart.transform;
		transform3.parent = this.transform;
		Transform transform4 = _circleStart.transform;
		float thickness = _thickness;
		Vector3 localScale2 = new Vector3(thickness, thickness, 1f);
		transform4.localScale = localScale2;
		Transform transform5 = _circleStart.transform;
		Vector3 localPosition2 = new Vector3(0f, 0f, _circleStart.transform.localPosition.z);
		transform5.localPosition = localPosition2;
		_circleEnd.SetActive(_twoSides);
		Transform transform6 = _circleEnd.transform;
		transform6.parent = this.transform;
		Transform transform7 = _circleEnd.transform;
		float thickness2 = _thickness;
		Vector3 localScale3 = new Vector3(thickness2, thickness2, 1f);
		transform7.localScale = localScale3;
		Transform transform8 = _circleEnd.transform;
		float length2 = _length;
		Vector3 localPosition3 = new Vector3(0f, 0f - length2, _circleEnd.transform.localPosition.z);
		transform8.localPosition = localPosition3;
		CapsuleCollider capsule = GetComponent<CapsuleCollider>();
		if (capsule != null)
		{
			capsule.height = _length + _thickness;
			capsule.radius = _thickness * 0.5f;
			capsule.center = new Vector3(0f, capsule.radius - capsule.height * 0.5f);
		}
	}

	internal void StartForce(Vector2 force, Vector2 position, float time)
	{
		StopAllCoroutines();
		StartCoroutine(AddForce(force, position, time));
	}

	private IEnumerator AddForce(Vector2 force, Vector2 position, float time)
	{
		float startTme = Time.time;
		while (Time.time - startTme < time)
		{
			Vector3 force2 = new Vector3(force.x, force.y);
			Vector3 position2 = new Vector3(position.x, position.y);
			_rigidbody.AddForceAtPosition(force2, position2);
			yield return new WaitForFixedUpdate();
		}
	}
}
