using UnityEngine;
using UnityEngine.UI;

namespace VG.Utilites
{
	[AddComponentMenu("ColorTheme/TextColorBinder")]
	[RequireComponent(typeof(Text))]
	public class TextColorBinder : BaseColorBinder<Text>
	{
		protected override void SetColor(Color color)
		{
			Text component = Component;
			component.color = color;
		}
	}
}
