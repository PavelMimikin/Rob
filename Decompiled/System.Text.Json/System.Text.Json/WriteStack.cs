using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Pipelines;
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

	public PipeWriter PipeWriter;

	public ReferenceResolver ReferenceResolver;

	public bool SupportContinuation;

	public bool SupportAsync;

	public string NewReferenceId;

	public object PolymorphicTypeDiscriminator;

	public PolymorphicTypeResolver PolymorphicTypeResolver;

	public readonly int CurrentDepth => 0;

	public readonly bool IsContinuation => false;

	public readonly bool CurrentContainsMetadata => false;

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

	public readonly void DisposePendingDisposablesOnException()
	{
	}

	public string PropertyPath()
	{
		return null;
	}
}
