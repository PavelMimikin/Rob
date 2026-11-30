using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Sentry.Extensibility;
using Sentry.Infrastructure;
using Sentry.Protocol.Envelopes;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class SerializableExtensions
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSerializeToStringAsync_003Ed__0 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			[Nullable(0)]
			public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

			[Nullable(0)]
			public ISystemClock clock;

			[Nullable(0)]
			public ISerializable serializable;

			[Nullable(0)]
			public IDiagnosticLogger logger;

			public CancellationToken cancellationToken;

			[Nullable(0)]
			private MemoryStream _003Cstream_003E5__2;

			[Nullable(0)]
			private MemoryStream _003C_003E7__wrap2;

			[Nullable(0)]
			private StreamReader _003Creader_003E5__4;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

			[Nullable(0)]
			private ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter _003C_003Eu__2;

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

		[AsyncStateMachine(typeof(_003CSerializeToStringAsync_003Ed__0))]
		public static Task<string> SerializeToStringAsync(this ISerializable serializable, IDiagnosticLogger logger, [Nullable(2)] ISystemClock clock = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		public static string SerializeToString(this ISerializable serializable, IDiagnosticLogger logger, [Nullable(2)] ISystemClock clock = null)
		{
			return null;
		}
	}
}
