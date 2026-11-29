using Framework.Rpc.RequestHeader;
using Framework.Rpc.Serializer;

namespace Framework.Rpc.Headers;

public class RequestHeaders<TDestination> : Headers<TDestination> where TDestination : notnull
{
	public RequestHeader<TDestination, TInput, TOutput> Add<TInput, TOutput>(ISerializer<TInput> input, ISerializer<TOutput> output) where TInput : notnull where TOutput : notnull
	{
		return null;
	}
}
