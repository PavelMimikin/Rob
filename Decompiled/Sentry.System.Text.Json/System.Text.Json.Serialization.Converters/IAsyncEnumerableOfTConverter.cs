using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.Tasks.Sources;

namespace System.Text.Json.Serialization.Converters;

internal sealed class IAsyncEnumerableOfTConverter<TAsyncEnumerable, TElement> : JsonCollectionConverter<TAsyncEnumerable, TElement> where TAsyncEnumerable : IAsyncEnumerable<TElement>
{
	private sealed class BufferedAsyncEnumerable : IAsyncEnumerable<TElement>
	{
		[CompilerGenerated]
		private sealed class _003CGetAsyncEnumerator_003Ed__1 : IAsyncEnumerator<TElement>, IAsyncDisposable, IValueTaskSource<bool>, IValueTaskSource, IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncIteratorMethodBuilder _003C_003Et__builder;

			public ManualResetValueTaskSourceCore<bool> _003C_003Ev__promiseOfValueOrEnd;

			private TElement _003C_003E2__current;

			private bool _003C_003Ew__disposeMode;

			public BufferedAsyncEnumerable _003C_003E4__this;

			private List<TElement>.Enumerator _003C_003E7__wrap1;

			TElement IAsyncEnumerator<TElement>.Current
			{
				[DebuggerHidden]
				get
				{
					return default;
				}
			}

			[DebuggerHidden]
			public _003CGetAsyncEnumerator_003Ed__1(int _003C_003E1__state)
			{
			}

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}

			[DebuggerHidden]
			ValueTask<bool> IAsyncEnumerator<TElement>.MoveNextAsync()
			{
				return default;
			}

			[DebuggerHidden]
			bool IValueTaskSource<bool>.GetResult(short token)
			{
				return false;
			}

			[DebuggerHidden]
			ValueTaskSourceStatus IValueTaskSource<bool>.GetStatus(short token)
			{
				return ValueTaskSourceStatus.Pending;
			}

			[DebuggerHidden]
			void IValueTaskSource<bool>.OnCompleted(Action<object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags)
			{
			}

			[DebuggerHidden]
			void IValueTaskSource.GetResult(short token)
			{
			}

			[DebuggerHidden]
			ValueTaskSourceStatus IValueTaskSource.GetStatus(short token)
			{
				return ValueTaskSourceStatus.Pending;
			}

			[DebuggerHidden]
			void IValueTaskSource.OnCompleted(Action<object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags)
			{
			}

			[DebuggerHidden]
			ValueTask IAsyncDisposable.DisposeAsync()
			{
				return default;
			}
		}

		public readonly List<TElement> _buffer;

		[AsyncIteratorStateMachine(typeof(IAsyncEnumerableOfTConverter<, >.BufferedAsyncEnumerable._003CGetAsyncEnumerator_003Ed__1))]
		public IAsyncEnumerator<TElement> GetAsyncEnumerator(CancellationToken _)
		{
			return null;
		}
	}

	internal override bool SupportsCreateObjectDelegate => false;

	internal override bool OnTryRead(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, scoped ref ReadStack state, out TAsyncEnumerable value)
	{
		value = default;
		return false;
	}

	protected override void Add(in TElement value, ref ReadStack state)
	{
	}

	protected override void CreateCollection(ref Utf8JsonReader reader, scoped ref ReadStack state, JsonSerializerOptions options)
	{
	}

	internal override bool OnTryWrite(Utf8JsonWriter writer, TAsyncEnumerable value, JsonSerializerOptions options, ref WriteStack state)
	{
		return false;
	}

	protected override bool OnWriteResume(Utf8JsonWriter writer, TAsyncEnumerable value, JsonSerializerOptions options, ref WriteStack state)
	{
		return false;
	}
}
