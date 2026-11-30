using System.Runtime.CompilerServices;
using Framework.Rpc.RequestHeader;
using Framework.Rpc.Serializer;

namespace Framework.Rpc.Headers
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })]
	public class RequestHeaders<TDestination> : Headers<TDestination>
	{
		public RequestHeader<TDestination, TInput, TOutput> Add<TInput, TOutput>(ISerializer<TInput> input, ISerializer<TOutput> output)
		{
			return null;
		}
	}
}
