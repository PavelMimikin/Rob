using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;

namespace System.Runtime.CompilerServices;

[StructLayout(LayoutKind.Auto)]
internal readonly struct ConfiguredCancelableAsyncEnumerable<T>
{
	[StructLayout(LayoutKind.Auto)]
	public readonly struct Enumerator
	{
		private readonly IAsyncEnumerator<T> _enumerator = null;

		private readonly bool _continueOnCapturedContext = false;

		public T Current => default;

		internal Enumerator(IAsyncEnumerator<T> enumerator, bool continueOnCapturedContext)
		{
		}

		public ConfiguredValueTaskAwaitable<bool> MoveNextAsync()
		{
			return default;
		}

		public ConfiguredValueTaskAwaitable DisposeAsync()
		{
			return default;
		}
	}

	private readonly IAsyncEnumerable<T> _enumerable = null;

	private readonly CancellationToken _cancellationToken = default;

	private readonly bool _continueOnCapturedContext = false;

	internal ConfiguredCancelableAsyncEnumerable(IAsyncEnumerable<T> enumerable, bool continueOnCapturedContext, CancellationToken cancellationToken)
	{
	}

	public ConfiguredCancelableAsyncEnumerable<T> ConfigureAwait(bool continueOnCapturedContext)
	{
		return default;
	}

	public ConfiguredCancelableAsyncEnumerable<T> WithCancellation(CancellationToken cancellationToken)
	{
		return default;
	}

	public Enumerator GetAsyncEnumerator()
	{
		return default;
	}
}
