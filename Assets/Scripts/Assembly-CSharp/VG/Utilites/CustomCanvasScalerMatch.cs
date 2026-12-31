using UnityEngine;
using UnityEngine.UI;

namespace VG.Utilites
{
	[RequireComponent(typeof(Canvas), typeof(CanvasScaler))]
	public class CustomCanvasScalerMatch : MonoBehaviour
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
			__Rewind.Note("2 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on; store: address without a typed base");
			long num = 0L;
			GetComponent<Canvas>();
			Camera worldCamera = __Rewind.Opaque<Canvas>("__receiver(local3)").worldCamera;
			Camera camera;
			if (worldCamera != null)
			{
				camera = worldCamera;
			}
			else
			{
				Camera main = Camera.main;
				camera = main;
			}
			float num2 = camera.aspect / ((float)_standartWidth / (float)_standartHeight);
			if (1.01f < num2)
			{
				GetComponent<CanvasScaler>();
				long num3 = num;
				__Rewind.Effect("__store4((m2 + 56L), this._overStandartMatch)");
			}
			else if (num2 < 0.99f)
			{
				GetComponent<CanvasScaler>();
				long num3 = num;
				__Rewind.Effect("__store4((m2 + 56L), this._lessStandartMatch)");
			}
		}
	}
}
