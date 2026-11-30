using System.Runtime.CompilerServices;
using Framework.Replication.PrimitiveSerializer;

namespace Framework.Replication.Data.Primitive
{
	[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })]
	public class StringData : NullablePrimitiveData<string>
	{
		public StringData(int maxLength)
			: base((IPrimitiveSerializer<string>)null)
		{
		}
	}
}
