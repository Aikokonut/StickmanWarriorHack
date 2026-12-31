using UnityEngine;

namespace VG.Utilites
{
	public class FlagSelectorAttribute : PropertyAttribute
	{
		public int MinButtonWidth { get; private set; }

		public FlagSelectorAttribute(int minButtonWidth = 60)
		{
			MinButtonWidth = minButtonWidth;
		}
	}
}
