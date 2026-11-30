using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Unity.Mathematics;

namespace Models.Utils.Serialization.Serializers
{
	public class Float3Serializer : ISerializer<float3>
	{
		public void Put(float3 value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out float3 value)
		{
			value = default(float3);
			return false;
		}
	}
}
