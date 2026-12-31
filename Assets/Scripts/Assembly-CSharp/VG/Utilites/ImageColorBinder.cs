using UnityEngine;
using UnityEngine.UI;

namespace VG.Utilites
{
	[AddComponentMenu("ColorTheme/ImageColorBinder")]
	[RequireComponent(typeof(Image))]
	public class ImageColorBinder : BaseColorBinder<Image>
	{
		protected override void SetColor(Color color)
		{
			Image component = Component;
			component.color = color;
		}
	}
}
