using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Framework.Http.Selector
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface ISelector<T>
	{
		T Select(IReadOnlyList<T> items);
	}
}
