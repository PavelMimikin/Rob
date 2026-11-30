using System.Numerics;
using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;

namespace Models.Utils.Serialization.Serializers
{
	public class Vector3Serializer : ISerializer<Vector3>
	{
		public void Put(Vector3 value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out Vector3 value)
		{
			value = default(Vector3);
			return false;
		}
	}
}
