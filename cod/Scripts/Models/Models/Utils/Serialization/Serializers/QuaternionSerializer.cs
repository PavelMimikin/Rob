using System.Numerics;
using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;

namespace Models.Utils.Serialization.Serializers
{
	public class QuaternionSerializer : ISerializer<Quaternion>
	{
		public void Put(Quaternion value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out Quaternion value)
		{
			value = default(Quaternion);
			return false;
		}
	}
}
