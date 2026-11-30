using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Framework.Value.Stream;

namespace Framework.Value.Values
{
	[NullableContext(1)]
	[Nullable(0)]
	public abstract class Value : IValue
	{
		public abstract IValue this[string key] { get; }

		public abstract IValue this[IValue key] { get; }

		public abstract IEnumerable<string> Keys { get; }

		public abstract int Count { get; }

		public abstract bool IsNull { get; }

		public abstract bool AsBool();

		public abstract byte AsByte();

		public abstract short AsShort();

		public abstract int AsInt();

		public abstract long AsLong();

		public abstract float AsFloat();

		public abstract double AsDouble();

		public abstract string AsString();

		public abstract byte[] AsByteArray();

		public abstract bool TryAsBool(out bool value);

		public abstract bool TryAsByte(out byte value);

		public abstract bool TryAsShort(out short value);

		public abstract bool TryAsInt(out int value);

		public abstract bool TryAsLong(out long value);

		public abstract bool TryAsFloat(out float value);

		public abstract bool TryAsDouble(out double value);

		public abstract bool TryAsString([MaybeNullWhen(false)] out string value);

		public abstract bool TryAsByteArray([MaybeNullWhen(false)] out byte[] bytes);

		public abstract IReadOnlyList<IValue> AsList();

		public abstract bool TryAsList([MaybeNullWhen(false)] out IReadOnlyList<IValue> values);

		public abstract IEnumerable<KeyValuePair<string, IValue>> AsDictionary();

		public abstract IEnumerable<KeyValuePair<string, IValue>> TryAsDictionary();

		public abstract IEnumerable<KeyValuePair<IValue, IValue>> AsMap();

		public abstract IEnumerable<KeyValuePair<IValue, IValue>> TryAsMap();

		public abstract IValue TryGetNode(string key);

		public abstract IValue TryGetNode(IValue key);

		public abstract bool TryGetValue(string key, [MaybeNullWhen(false)] out IValue value);

		public abstract bool TryGetValue(IValue key, [MaybeNullWhen(false)] out IValue value);

		public abstract bool Contains(string key);

		public abstract bool Contains(IValue key);

		public abstract void Write(IStream stream);
	}
}
