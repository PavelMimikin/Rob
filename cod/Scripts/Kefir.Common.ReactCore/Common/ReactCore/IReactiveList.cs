using System.Collections;
using System.Collections.Generic;

namespace Common.ReactCore
{
	public interface IReactiveList<out T> : IEnumerable<T>, IEnumerable
	{
		ITrigger<T> Added { get; }

		ITrigger<T> Removed { get; }
	}
}
