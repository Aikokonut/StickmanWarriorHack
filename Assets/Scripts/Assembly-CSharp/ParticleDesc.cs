using System;
using UnityEngine;

[Serializable]
public class ParticleDesc
{
	[SerializeField]
	private ParticlesType _type;

	[SerializeField]
	private ParticleSystem[] _particles;

	public ParticlesType Type => _type;

	public ParticleSystem[] Particles => _particles;
}
