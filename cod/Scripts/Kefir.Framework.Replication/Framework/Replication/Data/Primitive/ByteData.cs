using Framework.Replication.PrimitiveSerializer;

namespace Framework.Replication.Data.Primitive
{
	public class ByteData : PrimitiveData<byte>
	{
		public ByteData(byte minValue, byte maxValue, byte defaultValue = 0)
			: base((IPrimitiveSerializer<byte>)null, (byte)0)
		{
		}
	}
}
