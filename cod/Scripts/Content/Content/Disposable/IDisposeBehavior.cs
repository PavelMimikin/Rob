namespace Content.Disposable
{
	public interface IDisposeBehavior<T>
	{
		void Dispose(IDisposableContent<T> content);
	}
}
