using System.Runtime.CompilerServices;
using Framework.Replication.PrimitiveSerializer;

namespace Framework.Replication.Data.Primitive
{
	[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })]
	public class ByteArrayData : NullablePrimitiveData<byte[]>
	{
		public ByteArrayData(int maxLength)
			: base((IPrimitiveSerializer<byte[]>)null)
		{
		}
	}
}
