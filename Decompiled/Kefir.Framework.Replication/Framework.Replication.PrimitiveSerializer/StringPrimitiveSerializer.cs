using System.Diagnostics.CodeAnalysis;
using Framework.Core.BinaryStream;
using Framework.Value.Stream;
using Framework.Value.Values;

namespace Framework.Replication.PrimitiveSerializer;

public class StringPrimitiveSerializer : SequencePrimitiveSerializer<string>
{
	public StringPrimitiveSerializer(int maxLength)
		: base(0)
	{
	}

	public override void WriteBinary(string value, IBinaryWriteStream stream)
	{
	}

	public override bool TryReadBinary(IBinaryReadStream stream, [MaybeNullWhen(false)] out string value)
	{
		value = null;
		return false;
	}

	public override void WriteValue(string value, IStream stream)
	{
	}

	public override bool TryReadValue(IValue rawValue, [MaybeNullWhen(false)] out string value)
	{
		value = null;
		return false;
	}
}
