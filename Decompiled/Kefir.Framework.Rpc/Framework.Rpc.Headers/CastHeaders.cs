using Framework.Rpc.CastHeader;
using Framework.Rpc.Serializer;

namespace Framework.Rpc.Headers;

public class CastHeaders<TDestination> : Headers<TDestination> where TDestination : notnull
{
	public CastHeader<TDestination, TInput> Add<TInput>(ISerializer<TInput> input) where TInput : notnull
	{
		return null;
	}
}
