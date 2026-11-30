namespace Common.ReactCore
{
	public interface IProperty<out T>
	{
		T Value { get; }

		event PropertyChangedHandler<T> Changed;
	}
}
