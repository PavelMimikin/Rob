using Framework.Core.BinaryStream;

namespace Framework.Rpc.Handler;

public interface IHandler<in TArguments, out TResult>
{
	TResult Handle(IBinaryReadStream inputStream, TArguments arguments);
}
