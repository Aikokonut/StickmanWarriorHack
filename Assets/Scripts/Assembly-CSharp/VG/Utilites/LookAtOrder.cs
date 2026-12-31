using UnityEngine;

namespace VG.Utilites
{
	public class LookAtOrder : MonoBehaviour
	{
		[SerializeField]
		private bool _orderByHierarchy = true;

		[SerializeField]
		private LookAt[] _customOrderedLookAts;

		private LookAt[] _lookAts;

		private void Awake()
		{
			LookAt[] lookAts;
			if (_orderByHierarchy)
			{
				LookAt[] array = transform.GetChildren<LookAt>(recursive: true).ToArray();
				lookAts = array;
			}
			else
			{
				lookAts = _customOrderedLookAts;
			}
			_lookAts = lookAts;
		}

		private void LateUpdate()
		{
			LookAt[] lookAts = _lookAts;
			long num = 0L;
			while (lookAts.Length > num)
			{
				lookAts[num].ProcessUpdate();
				lookAts = _lookAts;
				num++;
			}
		}
	}
}
