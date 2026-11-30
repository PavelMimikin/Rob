using Framework.Async.Awaiter;
using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;

namespace ClientCore.Models.DelayedResponsesModel
{
	public interface IDelayedResponsesModel
	{
		IAwaiter<DelayedResponse<T>> WaitResponse<T>(int requestId, ISerializer<T> serializer);

		void Update();

		void ResponseReceived(int requestId, IBinaryReadStream stream);

		void Clear();
	}
}
