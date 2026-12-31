using UnityEngine;

namespace VG.Utilites
{
	[ExecuteInEditMode]
	[RequireComponent(typeof(Camera))]
	public class CameraOrthographicSortMode : MonoBehaviour
	{
		private void Awake()
		{
			__Rewind.Note("1 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on");
			long num = 0L;
			GetComponent<Camera>();
			__Rewind.Opaque<Camera>("__receiver(local0)").transparencySortMode = TransparencySortMode.Orthographic;
		}
	}
}
