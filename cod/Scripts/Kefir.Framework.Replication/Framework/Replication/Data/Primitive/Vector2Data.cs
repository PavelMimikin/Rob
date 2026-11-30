using System.Numerics;
using Framework.Replication.PrimitiveSerializer;

namespace Framework.Replication.Data.Primitive
{
	public class Vector2Data : PrimitiveData<Vector2>
	{
		public Vector2Data(Vector2 defaultValue = default(Vector2))
			: base((IPrimitiveSerializer<Vector2>)null, default(Vector2))
		{
		}
	}
}
