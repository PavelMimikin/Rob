using System.Runtime.CompilerServices;

namespace Framework.Rpc.Headers
{
	[System.Runtime.CompilerServices.NullableContext(2)]
	public interface IHeaders<TDestination>
	{
		byte Count { get; }
	}
}
