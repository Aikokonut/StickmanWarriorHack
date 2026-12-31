using UnityEngine;

namespace VG.Utilites
{
	public class WayPointCollection : MonoBehaviour
	{
		[SerializeField]
		private bool _drawGizmos = true;

		[SerializeField]
		private Color _startPointColor = new Color(1f, 235f / 255f, 4f / 255f);

		[SerializeField]
		private Color _pointColor = new Color(0f, 1f, 0f);

		[SerializeField]
		private Color _lineColor = new Color(0f, 1f, 1f);

		public bool IsDrawGizmos
		{
			get
			{
				return _drawGizmos;
			}
			set
			{
				_drawGizmos = value;
			}
		}

		public Color StartPointColor => _startPointColor;

		public Color PointColor => _pointColor;

		public Color LineColor => _lineColor;
	}
}
