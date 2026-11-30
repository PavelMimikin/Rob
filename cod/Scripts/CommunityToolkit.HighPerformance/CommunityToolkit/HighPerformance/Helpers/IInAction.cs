using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CommunityToolkit.HighPerformance.Helpers
{
	[NullableContext(1)]
	public interface IInAction<T>
	{
		void Invoke([In][IsReadOnly] ref T item);
	}
}
