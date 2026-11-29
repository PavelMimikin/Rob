using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.SynchronizationContext;

namespace Framework.Http.HttpTransport;

public class HttpTransport : IHttpTransport
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass11_0
	{
		public IDeferred<IEither<string, HttpResponse>> deferred;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass11_1
	{
		public HttpResponse httpResponse;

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

		public IDeferred<IEither<string, HttpResponse>> deferred;

		public HttpTransport _003C_003E4__this;

		public HttpRequestMessage message;

		private _003C_003Ec__DisplayClass11_1 _003C_003E8__1;

		private _003C_003Ec__DisplayClass11_0 _003C_003E8__2;

		private HttpResponseMessage _003Cresponse_003E5__2;

		private HttpContent _003Ccontent_003E5__3;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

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
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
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

	public IAwaiter<IEither<string, HttpResponse>> Send(HttpMethod method, Uri uri, (string Key, string Value)[] headers)
	{
		return null;
	}

	public IAwaiter<IEither<string, HttpResponse>> Send(HttpMethod method, Uri uri, (string Key, string Value)[] headers, byte[] content)
	{
		return null;
	}

	private HttpRequestMessage BuildRequest(HttpMethod method, Uri uri)
	{
		return null;
	}

	private void AddHeaders(HttpRequestMessage message, (string Key, string Value)[] headers)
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
