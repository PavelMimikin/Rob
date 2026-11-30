using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Framework.Http.Selector
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class FirstPredicateOrDefaultSelector<T> : ISelector<T>
	{
		private readonly Func<T, bool> _predicate;

		public FirstPredicateOrDefaultSelector(Func<T, bool> predicate)
		{
		}

		public T Select(IReadOnlyList<T> items)
		{
			return default(T);
		}
	}
}
