namespace VG.Utilites
{
	public interface IAtomicValue<out T> : IAtomicEvent<T>
	{
		T Value { get; }
	}
}
