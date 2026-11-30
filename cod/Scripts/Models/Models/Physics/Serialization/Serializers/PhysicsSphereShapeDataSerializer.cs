using System.Numerics;
using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.Shapes.Data;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsSphereShapeDataSerializer : ISerializer<SphereShapeData>
	{
		private readonly ISerializer<Vector3> _vector3Serializer;

		public void Put(SphereShapeData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out SphereShapeData value)
		{
			value = default(SphereShapeData);
			return false;
		}
	}
}
