using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Sentry.Internal.Extensions;

internal static class HttpClientExtensions
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CReadAsJsonAsync_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<JsonElement> _003C_003Et__builder;

		public HttpContent content;

		public CancellationToken cancellationToken;

		private ConfiguredTaskAwaitable<Stream>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private Stream _003C_003E7__wrap1;

		private ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter _003C_003Eu__2;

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

	[AsyncStateMachine(typeof(_003CReadAsJsonAsync_003Ed__0))]
	public static Task<JsonElement> ReadAsJsonAsync(this HttpContent content, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	public static JsonElement ReadAsJson(this HttpContent content)
	{
		return default;
	}

	public static string ReadAsString(this HttpContent content)
	{
		return null;
	}
}
