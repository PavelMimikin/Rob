using System.Numerics;
using Framework.Replication.PrimitiveSerializer;

namespace Framework.Replication.Data.Primitive
{
	public class Vector4Data : PrimitiveData<Vector4>
	{
		public Vector4Data(Vector4 defaultValue = default(Vector4))
			: base((IPrimitiveSerializer<Vector4>)null, default(Vector4))
		{
		}
	}
}
