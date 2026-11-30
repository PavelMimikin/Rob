using Framework.Async.Awaiter;
using Framework.Core.BinaryStream;
using Framework.Core.Either;
using Framework.Core.Unit;
using Framework.Rpc.Serializer;

namespace Models.Utils.Serialization.AsyncSerializers
{
	public interface IAsyncSerializer<T> : ISerializer<T>
	{
		IAwaiter<IEither<Unit, T>> TryGetAsync(IBinaryReadStream stream);
	}
}
