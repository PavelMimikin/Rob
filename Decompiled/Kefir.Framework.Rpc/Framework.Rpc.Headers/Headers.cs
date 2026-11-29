namespace Framework.Rpc.Headers;

public abstract class Headers<TDestination> : IHeaders<TDestination>
{
	private byte _count;

	byte IHeaders<TDestination>.Count => 0;

	protected byte GetNextIndex()
	{
		return 0;
	}
}
