using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace System.Collections.Generic
{
	internal interface IAsyncEnumerator<out T> : IAsyncDisposable
	{
		[Nullable(1)]
		T Current
		{
			[NullableContext(1)]
			get;
		}

		ValueTask<bool> MoveNextAsync();
	}
}
