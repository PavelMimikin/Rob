using System.Numerics;
using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.Shapes.Data;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsCompoundShapeDataSerializer : ISerializer<CompoundShapeData>
	{
		private readonly ISerializer<Vector3> _vector3Serializer;

		public void Put(CompoundShapeData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out CompoundShapeData value)
		{
			value = default(CompoundShapeData);
			return false;
		}
	}
}
