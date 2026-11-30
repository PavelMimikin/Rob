using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.Shapes.Data;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsRuntimeHullShapeDataSerializer : ISerializer<RuntimeHullShapeData>
	{
		public void Put(RuntimeHullShapeData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out RuntimeHullShapeData value)
		{
			value = default(RuntimeHullShapeData);
			return false;
		}
	}
}
