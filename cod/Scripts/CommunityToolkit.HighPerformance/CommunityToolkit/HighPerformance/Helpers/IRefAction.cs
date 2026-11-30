using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance.Helpers
{
	[NullableContext(1)]
	public interface IRefAction<T>
	{
		void Invoke(ref T item);
	}
}
