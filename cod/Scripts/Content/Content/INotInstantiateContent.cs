using Content.ContentWrappers;

namespace Content
{
	public interface INotInstantiateContent<T> : ILoadedContent
	{
		T Value { get; }
	}
}
