using UnityEngine;

namespace VG.Utilites
{
	[AddComponentMenu("ColorTheme/SpriteRendererColorBinder")]
	[RequireComponent(typeof(SpriteRenderer))]
	public class SpriteRendererColorBinder : BaseColorBinder<SpriteRenderer>
	{
		protected override void SetColor(Color color)
		{
			Component.color = color;
		}
	}
}
