namespace VG.Utilites
{
	public struct Injected<T>
	{
		private T _value;

		private bool _inited;

		public T Value
		{
			get
			{
				T value = default;
				if (!_inited)
				{
					_inited = true;
					DI.Container.Get<T>();
					_value = value;
				}
				value = _value;
				return _value;
			}
		}
	}
}
