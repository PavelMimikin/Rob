using System.Diagnostics.CodeAnalysis;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Framework.Rpc.Serializer;

public class ReferenceSerializer<T> : ISerializer<T> where T : class, IEnumItem
{
	private readonly IEnum<T> _enum;

	public ReferenceSerializer(IEnum<T> @enum)
	{
	}

	public void Put(T value, IBinaryWriteStream stream)
	{
	}

	public bool TryGet(IBinaryReadStream stream, [MaybeNullWhen(false)] out T value)
	{
		value = null;
		return false;
	}
}
