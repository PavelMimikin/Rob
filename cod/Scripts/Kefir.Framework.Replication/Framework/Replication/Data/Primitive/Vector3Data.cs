using System.Numerics;
using Framework.Replication.PrimitiveSerializer;

namespace Framework.Replication.Data.Primitive
{
	public class Vector3Data : PrimitiveData<Vector3>
	{
		public Vector3Data(Vector3 defaultValue = default(Vector3))
			: base((IPrimitiveSerializer<Vector3>)null, default(Vector3))
		{
		}
	}
}
