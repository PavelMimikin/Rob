using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Value.Values;

namespace Framework.Replication.Serializer.Value.Read
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IReadValueSerializer
	{
		bool Read(IData data, IValue value);
	}
}
