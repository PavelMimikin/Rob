using Framework.Core.BinaryStream;
using Framework.Rpc.Serializer;
using Models.Physics.Shapes.Data.Common;
using Models.Physics.Shapes.Data.Hull;
using Unity.Collections;
using Unity.Mathematics;

namespace Models.Physics.Serialization.Serializers
{
	public class PhysicsHullShapeDataSerializer : ISerializer<HullShapeData>
	{
		private readonly ISerializer<NativeArray<float3>> _verticesSerializer;

		private readonly ISerializer<NativeArray<HullHalfEdgeData>> _edgesSerializer;

		private readonly ISerializer<NativeArray<HullFaceData>> _facesSerializer;

		private readonly ISerializer<NativeArray<PlaneData>> _planesSerializer;

		private readonly ISerializer<float3> _vector3Serializer;

		public void Put(HullShapeData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out HullShapeData value)
		{
			value = default(HullShapeData);
			return false;
		}
	}
}
