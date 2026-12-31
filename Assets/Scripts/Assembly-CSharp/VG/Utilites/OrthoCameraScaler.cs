using UnityEngine;

namespace VG.Utilites
{
	[RequireComponent(typeof(Camera))]
	public class OrthoCameraScaler : MonoBehaviour
	{
		[SerializeField]
		private int _standartWidth = 1920;

		[SerializeField]
		private int _standartHeight = 1080;

		[SerializeField]
		[Range(0f, 1f)]
		private float _lessStandartMatch;

		[SerializeField]
		[Range(0f, 1f)]
		private float _overStandartMatch = 1f;

		private void Awake()
		{
			__Rewind.Note("7 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on");
			long num = 0L;
			GetComponent<Camera>();
			float num2 = (float)_standartWidth / (float)_standartHeight;
			float num3;
			ref float reference = ref __Rewind.Unset<float>.Value;
			float num4;
			if (0.01f < num2 - __Rewind.Opaque<Camera>("__receiver(local5)").aspect)
			{
				float orthographicSize = __Rewind.Opaque<Camera>("__receiver(local5)").orthographicSize;
				float aspect = __Rewind.Opaque<Camera>("__receiver(local5)").aspect;
				num3 = aspect;
				reference = ref _lessStandartMatch;
				num4 = orthographicSize;
			}
			else
			{
				if (!(num2 - __Rewind.Opaque<Camera>("__receiver(local5)").aspect < 0.01f))
				{
					return;
				}
				float orthographicSize2 = __Rewind.Opaque<Camera>("__receiver(local5)").orthographicSize;
				float aspect2 = __Rewind.Opaque<Camera>("__receiver(local5)").aspect;
				num3 = aspect2;
				reference = ref _overStandartMatch;
				num4 = orthographicSize2;
			}
			float num5 = num2 / num3;
			float num6 = reference;
			__Rewind.Opaque<Camera>("__receiver(local5)").orthographicSize = num4 * (num5 + (1f - num5) * ((num6 < 0f) ? 0f : ((!(1f < num6)) ? num6 : 1f)));
		}
	}
}
