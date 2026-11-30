using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Framework.Value.Stream;

namespace Framework.Value.Values
{
	[NullableContext(1)]
	[Nullable(0)]
	public class ListValue : CompositeValue
	{
		private readonly IReadOnlyList<IValue> _items;

		public override IValue this[string key]
		{
			get
			{
				return null;
			}
		}

		public override IValue this[IValue key]
		{
			get
			{
				return null;
			}
		}

		public override IEnumerable<string> Keys
		{
			get
			{
				return null;
			}
		}

		public override int Count
		{
			get
			{
				return 0;
			}
		}

		public ListValue(IReadOnlyList<IValue> items)
		{
		}

		public override IReadOnlyList<IValue> AsList()
		{
			return null;
		}

		public override bool TryAsList([MaybeNullWhen(false)] out IReadOnlyList<IValue> values)
		{
			values = null;
			return false;
		}

		public override IEnumerable<KeyValuePair<string, IValue>> AsDictionary()
		{
			return null;
		}

		public override IEnumerable<KeyValuePair<string, IValue>> TryAsDictionary()
		{
			return null;
		}

		public override IEnumerable<KeyValuePair<IValue, IValue>> AsMap()
		{
			return null;
		}

		public override IEnumerable<KeyValuePair<IValue, IValue>> TryAsMap()
		{
			return null;
		}

		public override IValue TryGetNode(string key)
		{
			return null;
		}

		public override IValue TryGetNode(IValue key)
		{
			return null;
		}

		public override bool TryGetValue(IValue key, out IValue value)
		{
			value = null;
			return false;
		}

		public override bool TryGetValue(string key, out IValue value)
		{
			value = null;
			return false;
		}

		public override bool Contains(string key)
		{
			return false;
		}

		public override bool Contains(IValue key)
		{
			return false;
		}

		public override void Write(IStream stream)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
