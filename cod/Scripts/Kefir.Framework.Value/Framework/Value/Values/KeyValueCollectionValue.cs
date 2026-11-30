using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Framework.Value.Values
{
	[NullableContext(1)]
	[Nullable(0)]
	public abstract class KeyValueCollectionValue<T> : CompositeValue
	{
		protected readonly IReadOnlyDictionary<T, IValue> _items;

		public override int Count
		{
			get
			{
				return 0;
			}
		}

		protected KeyValueCollectionValue(IReadOnlyDictionary<T, IValue> items)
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

		public override IEnumerable<KeyValuePair<string, IValue>> TryAsDictionary()
		{
			return null;
		}

		public override IEnumerable<KeyValuePair<IValue, IValue>> TryAsMap()
		{
			return null;
		}
	}
}
