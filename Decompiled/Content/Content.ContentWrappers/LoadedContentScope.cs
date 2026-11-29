namespace Content.ContentWrappers;

public class LoadedContentScope : ILoadedContentScope
{
	public ILoadedContent[] Content { get; }

	public LoadedContentScope(ILoadedContent[] content)
	{
	}
}
