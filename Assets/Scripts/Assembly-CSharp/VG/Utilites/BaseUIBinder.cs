using UnityEngine;

namespace VG.Utilites
{
	public abstract class BaseUIBinder : MonoBehaviour
	{
		protected virtual void Awake()
		{
			BaseUIBinder[] components = GetComponents<BaseUIBinder>();
			if (components.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				BaseUIBinder baseUIBinder = components[num];
				if (!(baseUIBinder == this))
				{
					baseUIBinder.Unbind();
					Object.DestroyImmediate(baseUIBinder);
				}
				long num2 = num + 1L;
				if (num2 >= components.Length)
				{
					break;
				}
				num = num2;
			}
		}

		public abstract void Unbind();
	}
}
