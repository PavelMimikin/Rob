using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Text.Json.Serialization.Converters
{
	internal sealed class ConcurrentStackOfTConverter<TCollection, TElement> : IEnumerableDefaultConverter<TCollection, TElement> where TCollection : ConcurrentStack<TElement>
	{
		internal override bool CanPopulate
		{
			get
			{
				return false;
			}
		}

		protected override void Add([In][IsReadOnly] ref TElement value, ref ReadStack state)
		{
		}
	}
}
