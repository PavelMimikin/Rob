using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.SynchronizationContext;

namespace Framework.Http.HttpTransport
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class HttpTransport : IHttpTransport
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass11_0
		{
			[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1, 1, 1 })]
			public IDeferred<IEither<string, HttpResponse>> deferred;
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass11_1
		{
			[System.Runtime.CompilerServices.Nullable(0)]
			public HttpResponse httpResponse;

			[System.Runtime.CompilerServices.Nullable(0)]
			public _003C_003Ec__DisplayClass11_0 CS_0024_003C_003E8__locals1;

			internal void _003CSendAsync_003Eb__0()
			{
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendAsync_003Ed__11 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1, 1, 1 })]
			public IDeferred<IEither<string, HttpResponse>> deferred;

			[System.Runtime.CompilerServices.Nullable(0)]
			public HttpTransport _003C_003E4__this;

			[System.Runtime.CompilerServices.Nullable(0)]
			public HttpRequestMessage message;

			[System.Runtime.CompilerServices.Nullable(0)]
			private _003C_003Ec__DisplayClass11_1 _003C_003E8__1;

			[System.Runtime.CompilerServices.Nullable(0)]
			private _003C_003Ec__DisplayClass11_0 _003C_003E8__2;

			[System.Runtime.CompilerServices.Nullable(0)]
			private HttpResponseMessage _003Cresponse_003E5__2;

			[System.Runtime.CompilerServices.Nullable(0)]
			private HttpContent _003Ccontent_003E5__3;

			[System.Runtime.CompilerServices.Nullable(0)]
			private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

			[System.Runtime.CompilerServices.Nullable(0)]
			private ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter _003C_003Eu__2;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine([System.Runtime.CompilerServices.Nullable(0)] IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine([System.Runtime.CompilerServices.Nullable(0)] IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly HashSet<string> _contentHeaderNames;

		private readonly IActionQueue _queue;

		private readonly HttpClient _httpClient;

		public HttpTransport(IActionQueue queue, TimeSpan timeout)
		{
		}

		public IAwaiter<IEither<string, HttpResponse>> Send(HttpMethod method, Uri uri)
		{
			return null;
		}

		public IAwaiter<IEither<string, HttpResponse>> Send(HttpMethod method, Uri uri, [TupleElementNames(new string[] { "Key", "Value" })][System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0, 1, 1 })] ValueTuple<string, string>[] headers)
		{
			return null;
		}

		public IAwaiter<IEither<string, HttpResponse>> Send(HttpMethod method, Uri uri, [TupleElementNames(new string[] { "Key", "Value" })][System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0, 1, 1 })] ValueTuple<string, string>[] headers, byte[] content)
		{
			return null;
		}

		private HttpRequestMessage BuildRequest(HttpMethod method, Uri uri)
		{
			return null;
		}

		private void AddHeaders(HttpRequestMessage message, [TupleElementNames(new string[] { "Key", "Value" })][System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0, 1, 1 })] ValueTuple<string, string>[] headers)
		{
		}

		private void SetContent(HttpRequestMessage message, byte[] content)
		{
		}

		private IAwaiter<IEither<string, HttpResponse>> Send(HttpRequestMessage request)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CSendAsync_003Ed__11))]
		private void SendAsync(HttpRequestMessage message, IDeferred<IEither<string, HttpResponse>> deferred)
		{
		}

		private void Enqueue(Action command)
		{
		}
	}
}
