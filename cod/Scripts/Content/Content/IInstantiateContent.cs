using Content.Disposable;

namespace Content
{
	public interface IInstantiateContent<T>
	{
		IDisposableContent<T> Generate();
	}
}
