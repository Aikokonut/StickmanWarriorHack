using System.Collections.Generic;
using UnityEngine;

namespace VG.Utilites
{
	public class ParticlesRenderSystem : MonoBehaviour
	{
		private static readonly Dictionary<string, ParticlesRenderSystem> _systems;

		private ParticleSystem.Particle[] _particles;

		private readonly List<ParticlesRenderElement> _elements = new List<ParticlesRenderElement>();

		private int _addAmount;

		[SerializeField]
		private ParticleSystem _particleSystem;

		[SerializeField]
		private int _maxParticles = 1000;

		public static ParticlesRenderSystem GetSystem(string name)
		{
			long num = 0L;
			long bits;
			if (_systems.ContainsKey(name))
			{
				_ = _systems[name];
				bits = num;
			}
			else
			{
				bits = 0L;
			}
			return __Rewind.Reference<ParticlesRenderSystem>(bits);
		}

		private void Awake()
		{
			Dictionary<string, ParticlesRenderSystem> systems = _systems;
			if (systems.ContainsKey(name))
			{
				Debug.LogWarning(name + " ParticlesRenderSystem is already exists!");
				return;
			}
			Dictionary<string, ParticlesRenderSystem> systems2 = _systems;
			systems2.Add(name, this);
			_particleSystem.maxParticles = _maxParticles;
			_particles = new ParticleSystem.Particle[_particleSystem.maxParticles];
		}

		private unsafe void LateUpdate()
		{
			__Rewind.Note("7 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on; load: address without a typed base");
			long bits = 0L;
			Color color = default;
			int addAmount = _addAmount;
			if (addAmount >= 1)
			{
				_particleSystem.Emit(addAmount);
				_addAmount = 0;
			}
			_particleSystem.GetParticles(_particles);
			List<ParticlesRenderElement> elements = _elements;
			int num = 0;
			int count;
			while (true)
			{
				count = elements.Count;
				if (count <= num)
				{
					break;
				}
				_ = elements[num];
				int num2;
				if (__Rewind.Reference<Object>(bits) == null)
				{
					_elements.RemoveAt(num);
					num2 = num + -1;
				}
				else
				{
					ParticleSystem.Particle[] particles = _particles;
					_ = _elements[num];
					Vector3 position = __Rewind.Opaque<Component>("__receiver(local9)").transform.position;
					particles[num].position = position;
					ParticleSystem.Particle[] particles2 = _particles;
					_ = _elements[num];
					Vector3 eulerAngles = __Rewind.Opaque<Component>("__receiver(local9)").transform.eulerAngles;
					particles2[num].rotation3D = eulerAngles;
					ParticleSystem.Particle[] particles3 = _particles;
					_ = _elements[num];
					Vector3 lossyScale = __Rewind.Opaque<Component>("__receiver(local9)").transform.lossyScale;
					particles3[num].startSize3D = lossyScale;
					ParticleSystem.Particle[] particles4 = _particles;
					_ = _elements[num];
					int num3 = __Rewind.Opaque<int>("__load4((local9 + 48L))");
					color.r = *(float*)(&num3);
					int num4 = __Rewind.Opaque<int>("__load4((local9 + 52L))");
					color.g = *(float*)(&num4);
					int num5 = __Rewind.Opaque<int>("__load4((local9 + 56L))");
					color.b = *(float*)(&num5);
					int num6 = __Rewind.Opaque<int>("__load4((local9 + 60L))");
					color.a = *(float*)(&num6);
					Color32 startColor = color;
					particles4[num].startColor = startColor;
					_particles[num].remainingLifetime = 0.1f;
					num2 = num;
				}
				elements = _elements;
				num = num2 + 1;
			}
			_particleSystem.SetParticles(_particles, count);
		}

		private void OnDestroy()
		{
			Dictionary<string, ParticlesRenderSystem> systems = _systems;
			systems.Remove(name);
		}

		public void Add(ParticlesRenderElement e)
		{
			if (!(e == null) && !_elements.Contains(e))
			{
				_elements.Add(e);
				_addAmount++;
			}
		}

		public void Remove(ParticlesRenderElement e)
		{
			if (!(e == null))
			{
				_elements.Remove(e);
			}
		}

		static ParticlesRenderSystem()
		{
			Dictionary<string, ParticlesRenderSystem> systems = new Dictionary<string, ParticlesRenderSystem>();
			_systems = systems;
		}
	}
}
