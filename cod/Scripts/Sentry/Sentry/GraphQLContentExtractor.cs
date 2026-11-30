using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading.Tasks;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class GraphQLContentExtractor
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CExtractContentAsync_003Ed__3 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			[Nullable(0)]
			public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

			[Nullable(0)]
			public HttpContent content;

			[Nullable(0)]
			public SentryOptions options;

			[Nullable(0)]
			private Stream _003CcontentStream_003E5__2;

			private long _003CoriginalPosition_003E5__3;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

			[Nullable(0)]
			private ConfiguredTaskAwaitable<Stream>.ConfiguredTaskAwaiter _003C_003Eu__2;

			[Nullable(0)]
			private StreamReader _003Creader_003E5__4;

			[Nullable(0)]
			private ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter _003C_003Eu__3;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CExtractRequestContentAsync_003Ed__0 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			[Nullable(0)]
			public AsyncTaskMethodBuilder<GraphQLRequestContent> _003C_003Et__builder;

			[Nullable(0)]
			public HttpRequestMessage request;

			[Nullable(0)]
			public SentryOptions options;

			[Nullable(new byte[] { 0, 2 })]
			private ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter _003C_003Eu__1;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CExtractResponseContentAsync_003Ed__1 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			[Nullable(0)]
			public AsyncTaskMethodBuilder<JsonElement?> _003C_003Et__builder;

			[Nullable(0)]
			public HttpResponseMessage response;

			[Nullable(0)]
			public SentryOptions options;

			[Nullable(new byte[] { 0, 2 })]
			private ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter _003C_003Eu__1;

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

		[AsyncStateMachine(typeof(_003CExtractRequestContentAsync_003Ed__0))]
		internal static Task<GraphQLRequestContent> ExtractRequestContentAsync(HttpRequestMessage request, [Nullable(2)] SentryOptions options)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CExtractResponseContentAsync_003Ed__1))]
		internal static Task<JsonElement?> ExtractResponseContentAsync(HttpResponseMessage response, [Nullable(2)] SentryOptions options)
		{
			return null;
		}

		[NullableContext(2)]
		private static void TrySeek(Stream stream, long position)
		{
		}

		[NullableContext(2)]
		[AsyncStateMachine(typeof(_003CExtractContentAsync_003Ed__3))]
		private static Task<string> ExtractContentAsync(HttpContent content, SentryOptions options)
		{
			return null;
		}
	}
}
