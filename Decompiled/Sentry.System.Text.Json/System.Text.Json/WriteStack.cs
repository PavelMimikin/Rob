using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using System.Threading.Tasks;

namespace System.Text.Json;

[StructLayout(LayoutKind.Auto)]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
internal struct WriteStack
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDisposeCompletedAsyncDisposables_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncValueTaskMethodBuilder _003C_003Et__builder;

		public WriteStack _003C_003E4__this;

		private Exception _003Cexception_003E5__2;

		private List<IAsyncDisposable>.Enumerator _003C_003E7__wrap2;

		private ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter _003C_003Eu__1;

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
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDisposePendingDisposablesOnExceptionAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncValueTaskMethodBuilder _003C_003Et__builder;

		public WriteStack _003C_003E4__this;

		private int _003CstackSize_003E5__2;

		private ConfiguredValueTaskAwaitable<Exception>.ConfiguredValueTaskAwaiter _003C_003Eu__1;

		private int _003Ci_003E5__3;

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
	}

	public WriteStackFrame Current;

	private WriteStackFrame[] _stack;

	private int _count;

	private int _continuationCount;

	private byte _indexOffset;

	public CancellationToken CancellationToken;

	public bool SuppressFlush;

	public Task PendingTask;

	public List<IAsyncDisposable> CompletedAsyncDisposables;

	public int FlushThreshold;

	public ReferenceResolver ReferenceResolver;

	public bool SupportContinuation;

	public bool SupportAsync;

	public string NewReferenceId;

	public object PolymorphicTypeDiscriminator;

	public PolymorphicTypeResolver PolymorphicTypeResolver;

	public readonly int CurrentDepth => 0;

	public readonly ref WriteStackFrame Parent
	{
		get
		{
			throw null;
		}
	}

	public readonly bool IsContinuation => false;

	public readonly bool CurrentContainsMetadata => false;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string DebuggerDisplay => null;

	private void EnsurePushCapacity()
	{
	}

	internal void Initialize(JsonTypeInfo jsonTypeInfo, object rootValueBoxed = null, bool supportContinuation = false, bool supportAsync = false)
	{
	}

	public readonly JsonTypeInfo PeekNestedJsonTypeInfo()
	{
		return null;
	}

	public void Push()
	{
	}

	public void Pop(bool success)
	{
	}

	public void AddCompletedAsyncDisposable(IAsyncDisposable asyncDisposable)
	{
	}

	[AsyncStateMachine(typeof(_003CDisposeCompletedAsyncDisposables_003Ed__30))]
	public ValueTask DisposeCompletedAsyncDisposables()
	{
		return default;
	}

	public void DisposePendingDisposablesOnException()
	{
	}

	[AsyncStateMachine(typeof(_003CDisposePendingDisposablesOnExceptionAsync_003Ed__32))]
	public ValueTask DisposePendingDisposablesOnExceptionAsync()
	{
		return default;
	}

	public string PropertyPath()
	{
		return null;
	}
}
