using System.Numerics;
using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.Shapes.Data;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsPlayerShapeDataSerializer : ISerializer<PlayerShapeData>
	{
		private readonly ISerializer<Vector3> _vector3Serializer;

		public void Put(PlayerShapeData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out PlayerShapeData value)
		{
			value = default(PlayerShapeData);
			return false;
		}
	}
}
