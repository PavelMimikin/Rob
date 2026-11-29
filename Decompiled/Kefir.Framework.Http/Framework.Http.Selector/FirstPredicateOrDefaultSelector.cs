using System;
using System.Collections.Generic;

namespace Framework.Http.Selector;

public class FirstPredicateOrDefaultSelector<T> : ISelector<T> where T : notnull
{
	private readonly Func<T, bool> _predicate;

	public FirstPredicateOrDefaultSelector(Func<T, bool> predicate)
	{
	}

	public T Select(IReadOnlyList<T> items)
	{
		return default;
	}
}
