using Framework.Core.BinaryStream;

namespace Framework.Rpc.Handlers;

public interface IHandlers<in TArguments, out TResult>
{
	TResult Handle(IBinaryReadStream inputStream, TArguments arguments);
}
