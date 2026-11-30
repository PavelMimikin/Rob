using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Framework.Value.Stream;

namespace Framework.Value.Values
{
	[NullableContext(1)]
	public interface IValue
	{
		static readonly BoolValue True;

		static readonly BoolValue False;

		static readonly NullValue Null;

		IValue this[string key] { get; }

		IValue this[IValue key] { get; }

		IEnumerable<string> Keys { get; }

		int Count { get; }

		bool IsNull { get; }

		bool AsBool();

		byte AsByte();

		short AsShort();

		int AsInt();

		long AsLong();

		float AsFloat();

		double AsDouble();

		string AsString();

		byte[] AsByteArray();

		bool TryAsBool(out bool value);

		bool TryAsByte(out byte value);

		bool TryAsShort(out short value);

		bool TryAsInt(out int value);

		bool TryAsLong(out long value);

		bool TryAsFloat(out float value);

		bool TryAsDouble(out double value);

		bool TryAsString([MaybeNullWhen(false)] out string value);

		bool TryAsByteArray([MaybeNullWhen(false)] out byte[] bytes);

		IReadOnlyList<IValue> AsList();

		bool TryAsList([MaybeNullWhen(false)] out IReadOnlyList<IValue> values);

		IEnumerable<KeyValuePair<string, IValue>> AsDictionary();

		IEnumerable<KeyValuePair<string, IValue>> TryAsDictionary();

		IEnumerable<KeyValuePair<IValue, IValue>> AsMap();

		IEnumerable<KeyValuePair<IValue, IValue>> TryAsMap();

		IValue TryGetNode(string key);

		IValue TryGetNode(IValue key);

		bool TryGetValue(string key, [MaybeNullWhen(false)] out IValue value);

		bool TryGetValue(IValue key, [MaybeNullWhen(false)] out IValue value);

		bool Contains(string key);

		bool Contains(IValue key);

		void Write(IStream stream);

		new string ToString();

		static IValue()
		{
		}
	}
}
