using UnityEngine;

public class ParticlesManager : MonoBehaviour
{
	private static ParticlesManager _instanse;

	public ParticleDesc[] ParticleDescs;

	private void Awake()
	{
		_instanse = this;
	}

	public static void CreateParticle(ParticlesType type, Vector3 point, Vector3 rotation)
	{
		ParticleDesc[] particleDescs = _instanse.ParticleDescs;
		int num = particleDescs.Length;
		if (num < 1)
		{
			return;
		}
		int num2 = num & ~(num >> 31);
		int num3 = 0;
		ParticleDesc particleDesc;
		while (true)
		{
			particleDesc = particleDescs[num3];
			if (particleDesc.Type == type)
			{
				break;
			}
			int num4 = num3 + 1;
			if (num2 == num4)
			{
				return;
			}
			num3 = num4;
		}
		ParticleSystem[] particles = particleDesc.Particles;
		long num5 = 0L;
		while (particles.Length > num5)
		{
			ParticleSystem particleSystem = particles[num5];
			particleSystem.transform.position = point;
			particleSystem.transform.eulerAngles = rotation;
			float emissionRate = particleSystem.emissionRate;
			particleSystem.Emit((emissionRate != 1f / 0f) ? ((int)emissionRate) : (-2147483648));
			particles = particleDesc.Particles;
			num5++;
		}
	}
}
