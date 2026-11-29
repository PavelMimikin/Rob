using System.Collections.Generic;

namespace Framework.Http.Selector;

public interface ISelector<T> where T : notnull
{
	T Select(IReadOnlyList<T> items);
}
