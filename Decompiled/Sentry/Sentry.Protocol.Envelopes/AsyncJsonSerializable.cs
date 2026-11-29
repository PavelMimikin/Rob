using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Sentry.Extensibility;

namespace Sentry.Protocol.Envelopes;

internal sealed class AsyncJsonSerializable : ISerializable
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSerializeAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public AsyncJsonSerializable _003C_003E4__this;

		public Stream stream;

		public IDiagnosticLogger logger;

		public CancellationToken cancellationToken;

		private ConfiguredTaskAwaitable<ISentryJsonSerializable>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredAsyncDisposable _003C_003E7__wrap1;

		private object _003C_003E7__wrap2;

		private int _003C_003E7__wrap3;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

		private ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter _003C_003Eu__3;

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

	public Task<ISentryJsonSerializable> Source { get; }

	public static AsyncJsonSerializable CreateFrom<T>(Task<T> source) where T : notnull, ISentryJsonSerializable
	{
		return null;
	}

	private AsyncJsonSerializable(Task<ISentryJsonSerializable> source)
	{
	}

	[AsyncStateMachine(typeof(_003CSerializeAsync_003Ed__5))]
	public Task SerializeAsync(Stream stream, IDiagnosticLogger? logger, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	public void Serialize(Stream stream, IDiagnosticLogger? logger)
	{
	}
}
