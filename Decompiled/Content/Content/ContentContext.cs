namespace Content;

public sealed class ContentContext
{
	private static ContentContext _instance;

	public PoolRegistry PoolRegistry { get; }

	public static ContentContext Instance => null;
}
