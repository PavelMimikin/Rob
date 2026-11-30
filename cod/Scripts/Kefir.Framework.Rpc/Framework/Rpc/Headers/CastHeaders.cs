using System.Runtime.CompilerServices;
using Framework.Rpc.CastHeader;
using Framework.Rpc.Serializer;

namespace Framework.Rpc.Headers
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })]
	public class CastHeaders<TDestination> : Headers<TDestination>
	{
		public CastHeader<TDestination, TInput> Add<TInput>(ISerializer<TInput> input)
		{
			return null;
		}
	}
}
