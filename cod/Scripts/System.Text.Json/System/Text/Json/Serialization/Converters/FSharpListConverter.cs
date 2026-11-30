using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Text.Json.Serialization.Converters
{
	internal sealed class FSharpListConverter<TList, TElement> : IEnumerableDefaultConverter<TList, TElement> where TList : IEnumerable<TElement>
	{
		private readonly Func<IEnumerable<TElement>, TList> _listConstructor;

		internal override bool SupportsCreateObjectDelegate
		{
			get
			{
				return false;
			}
		}

		internal sealed override bool IsConvertibleCollection
		{
			get
			{
				return false;
			}
		}

		[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
		[RequiresDynamicCode("Uses Reflection to access FSharp.Core components at runtime.")]
		public FSharpListConverter()
		{
		}

		protected override void Add([In][IsReadOnly] ref TElement value, ref ReadStack state)
		{
		}

		protected override void CreateCollection(ref Utf8JsonReader reader, [ScopedRef] ref ReadStack state, JsonSerializerOptions options)
		{
		}

		protected override void ConvertCollection(ref ReadStack state, JsonSerializerOptions options)
		{
		}
	}
}
