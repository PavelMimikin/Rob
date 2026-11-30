using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;

namespace System.Runtime.CompilerServices
{
	[StructLayout(LayoutKind.Auto)]
	[IsReadOnly]
	internal struct ConfiguredCancelableAsyncEnumerable<T>
	{
		[StructLayout(LayoutKind.Auto)]
		[IsReadOnly]
		public struct Enumerator
		{
			private readonly IAsyncEnumerator<T> _enumerator;

			private readonly bool _continueOnCapturedContext;

			[Nullable(1)]
			public T Current
			{
				[NullableContext(1)]
				get
				{
					return default(T);
				}
			}

			internal Enumerator(IAsyncEnumerator<T> enumerator, bool continueOnCapturedContext)
			{
				_enumerator = null;
				_continueOnCapturedContext = false;
			}

			public ConfiguredValueTaskAwaitable<bool> MoveNextAsync()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ConfiguredValueTaskAwaitable<bool>);
			}

			public ConfiguredValueTaskAwaitable DisposeAsync()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ConfiguredValueTaskAwaitable);
			}
		}

		private readonly IAsyncEnumerable<T> _enumerable;

		private readonly CancellationToken _cancellationToken;

		private readonly bool _continueOnCapturedContext;

		internal ConfiguredCancelableAsyncEnumerable(IAsyncEnumerable<T> enumerable, bool continueOnCapturedContext, CancellationToken cancellationToken)
		{
			_enumerable = null;
			_cancellationToken = default(CancellationToken);
			_continueOnCapturedContext = false;
		}

		public ConfiguredCancelableAsyncEnumerable<T> ConfigureAwait(bool continueOnCapturedContext)
		{
			return default(ConfiguredCancelableAsyncEnumerable<T>);
		}

		public ConfiguredCancelableAsyncEnumerable<T> WithCancellation(CancellationToken cancellationToken)
		{
			return default(ConfiguredCancelableAsyncEnumerable<T>);
		}

		public Enumerator GetAsyncEnumerator()
		{
			return default(Enumerator);
		}
	}
}
