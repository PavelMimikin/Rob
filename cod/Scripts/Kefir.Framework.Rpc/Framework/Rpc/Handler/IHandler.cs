using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;

namespace Framework.Rpc.Handler
{
	[System.Runtime.CompilerServices.NullableContext(2)]
	public interface IHandler<in TArguments, out TResult>
	{
		[System.Runtime.CompilerServices.NullableContext(1)]
		TResult Handle(IBinaryReadStream inputStream, TArguments arguments);
	}
}
