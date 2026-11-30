using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;

namespace Models.Utils.Serialization.Serializers
{
	public class DelegateSerializer<T> : ISerializer<T>
	{
		public delegate void PutDelegate(IBinaryWriteStream stream, T value);

		public delegate bool TryGetDelegate(IBinaryReadStream stream, out T value);

		private readonly PutDelegate _putAction;

		private readonly TryGetDelegate _tryGetFunc;

		public DelegateSerializer(PutDelegate putAction, TryGetDelegate tryGetFunc)
		{
		}

		public void Put(T value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out T value)
		{
			value = default(T);
			return false;
		}
	}
}
