using UnityEngine;

namespace VG.Utilites
{
	public class ParticlesRenderElement : MonoBehaviour
	{
		private ParticlesRenderSystem _system;

		[SerializeField]
		private string _systemName;

		[SerializeField]
		private Color _color = new Color(1f, 1f, 1f);

		public Color Color
		{
			get
			{
				return _color;
			}
			set
			{
				_color = value;
			}
		}

		private void Start()
		{
			_system = ParticlesRenderSystem.GetSystem(_systemName);
			if (_system != null)
			{
				_system.Add(this);
			}
		}

		private void OnEnable()
		{
			if (_system != null)
			{
				_system.Add(this);
			}
		}

		private void OnDisable()
		{
			if (_system != null)
			{
				_system.Remove(this);
			}
		}
	}
}
