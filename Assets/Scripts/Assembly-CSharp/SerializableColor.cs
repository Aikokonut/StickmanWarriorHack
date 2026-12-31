using System;
using UnityEngine;

[Serializable]
public struct SerializableColor
{
	public float R { get; set; }

	public float G { get; set; }

	public float B { get; set; }

	public float A { get; set; }

	public SerializableColor(float r, float g, float b, float a)
	{
		R = 0f;
		G = 0f;
		B = 0f;
		A = 0f;
		R = r;
		G = g;
		B = b;
		A = a;
	}

	public SerializableColor(Color color)
	{
		R = 0f;
		G = 0f;
		B = 0f;
		A = 0f;
		R = color.r;
		G = color.g;
		B = color.b;
		A = color.a;
	}

	public Color ToColor()
	{
		return new Color(R, G, B, A);
	}
}
