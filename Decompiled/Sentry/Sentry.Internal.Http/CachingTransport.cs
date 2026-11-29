using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Sentry.Extensibility;
using Sentry.Protocol.Envelopes;

namespace Sentry.Internal.Http;

internal class CachingTransport : ITransport, IDisposable
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCachedTransportBackgroundTaskAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public CachingTransport _003C_003E4__this;

		private object _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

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
	private struct _003CDisposeAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncValueTaskMethodBuilder _003C_003Et__builder;

		public CachingTransport _003C_003E4__this;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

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
	private struct _003CInnerProcessCacheAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public CachingTransport _003C_003E4__this;

		public CancellationToken cancellation;

		public string file;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private Stream _003C_003E7__wrap1;

		private Envelope _003Cenvelope_003E5__3;

		private ConfiguredTaskAwaitable<Envelope>.ConfiguredTaskAwaiter _003C_003Eu__2;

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
	private struct _003CProcessCacheAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public CachingTransport _003C_003E4__this;

		public CancellationToken cancellation;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<string?>.ConfiguredTaskAwaiter _003C_003Eu__2;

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
	private struct _003CSendEnvelopeAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public CachingTransport _003C_003E4__this;

		public Envelope envelope;

		public CancellationToken cancellationToken;

		private ClientReport _003CclientReport_003E5__2;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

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
	private struct _003CStoreToCacheAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public CachingTransport _003C_003E4__this;

		public Envelope envelope;

		public CancellationToken cancellationToken;

		private string _003CenvelopeFilePath_003E5__2;

		private IDisposable _003ClockClaim_003E5__3;

		private ConfiguredTaskAwaitable<IDisposable>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private Stream _003C_003E7__wrap3;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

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
	private struct _003CTryPrepareNextCacheFileAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		public CachingTransport _003C_003E4__this;

		public CancellationToken cancellationToken;

		private ConfiguredTaskAwaitable<IDisposable>.ConfiguredTaskAwaiter _003C_003Eu__1;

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

	private const string EnvelopeFileExt = "envelope";

	private const string ProcessingFolder = "__processing";

	private readonly ITransport _innerTransport;

	private readonly SentryOptions _options;

	private readonly bool _failStorage;

	private readonly string _isolatedCacheDirectoryPath;

	private readonly int _keepCount;

	private readonly string _processingDirectoryPath;

	private readonly Signal _workerSignal;

	private readonly Signal _processingSignal;

	private readonly SentryLock _cacheDirectoryLock;

	private readonly CancellationTokenSource _workerCts;

	private Task _worker;

	private ManualResetEventSlim? _initCacheResetEvent;

	private ManualResetEventSlim? _preInitCacheResetEvent;

	private readonly IFileSystem _fileSystem;

	internal ITransport InnerTransport => null;

	public static CachingTransport Create(ITransport innerTransport, SentryOptions options, bool startWorker = true, bool failStorage = false)
	{
		return null;
	}

	private CachingTransport(ITransport innerTransport, SentryOptions options, bool failStorage)
	{
	}

	private void Initialize(bool startWorker)
	{
	}

	[AsyncStateMachine(typeof(_003CCachedTransportBackgroundTaskAsync_003Ed__21))]
	private Task CachedTransportBackgroundTaskAsync()
	{
		return null;
	}

	private void MoveUnprocessedFilesBackToCache()
	{
	}

	private void EnsureFreeSpaceInCache()
	{
	}

	private IEnumerable<string> GetCacheFilePaths()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CProcessCacheAsync_003Ed__25))]
	private Task ProcessCacheAsync(CancellationToken cancellation)
	{
		return null;
	}

	private static bool IsNetworkUnavailableError(Exception exception)
	{
		return false;
	}

	private static bool IsRejectedByServer(Exception ex)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CInnerProcessCacheAsync_003Ed__28))]
	private Task InnerProcessCacheAsync(string file, CancellationToken cancellation)
	{
		return null;
	}

	private void LogFailureWithDiscard(string file, Exception ex)
	{
	}

	[AsyncStateMachine(typeof(_003CTryPrepareNextCacheFileAsync_003Ed__30))]
	private Task<string> TryPrepareNextCacheFileAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CStoreToCacheAsync_003Ed__31))]
	private Task StoreToCacheAsync(Envelope envelope, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	internal int GetCacheLength()
	{
		return 0;
	}

	[AsyncStateMachine(typeof(_003CSendEnvelopeAsync_003Ed__33))]
	public Task SendEnvelopeAsync(Envelope envelope, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	public Task StopWorkerAsync()
	{
		return null;
	}

	public Task FlushAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CDisposeAsync_003Ed__36))]
	public ValueTask DisposeAsync()
	{
		return default;
	}

	public void Dispose()
	{
	}
}
