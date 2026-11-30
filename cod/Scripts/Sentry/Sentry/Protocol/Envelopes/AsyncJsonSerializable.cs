using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Sentry.Extensibility;

namespace Sentry.Protocol.Envelopes
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class AsyncJsonSerializable : ISerializable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSerializeAsync_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Nullable(0)]
			public AsyncJsonSerializable _003C_003E4__this;

			[Nullable(0)]
			public Stream stream;

			[Nullable(0)]
			public IDiagnosticLogger logger;

			public CancellationToken cancellationToken;

			[Nullable(new byte[] { 0, 1 })]
			private ConfiguredTaskAwaitable<ISentryJsonSerializable>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private ConfiguredAsyncDisposable _003C_003E7__wrap1;

			[Nullable(0)]
			private object _003C_003E7__wrap2;

			private int _003C_003E7__wrap3;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

			private ConfiguredValueTaskAwaiter _003C_003Eu__3;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[CompilerGenerated]
		private readonly Task<ISentryJsonSerializable> _003CSource_003Ek__BackingField;

		public Task<ISentryJsonSerializable> Source
		{
			[CompilerGenerated]
			get
			{
				return _003CSource_003Ek__BackingField;
			}
		}

		public static AsyncJsonSerializable CreateFrom<T>(Task<T> source) where T : ISentryJsonSerializable
		{
			return null;
		}

		private AsyncJsonSerializable(Task<ISentryJsonSerializable> source)
		{
		}

		[AsyncStateMachine(typeof(_003CSerializeAsync_003Ed__5))]
		public Task SerializeAsync(Stream stream, [Nullable(2)] IDiagnosticLogger logger, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		public void Serialize(Stream stream, [Nullable(2)] IDiagnosticLogger logger)
		{
		}
	}
}
