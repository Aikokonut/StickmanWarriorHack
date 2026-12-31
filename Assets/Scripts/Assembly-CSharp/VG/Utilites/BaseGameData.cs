using System;

namespace VG.Utilites
{
	[Serializable]
	public abstract class BaseGameData
	{
		public virtual bool CheckProperties()
		{
			return false;
		}

		public virtual void CheckSave()
		{
		}
	}
}
