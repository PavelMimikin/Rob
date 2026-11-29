using System;
using System.Diagnostics;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Http.HttpTransport;
using UnityEngine.Networking;

namespace Framework.UnityHttp.HttpTransport;

public class UnityHttpTransport : IHttpTransport
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncBuilder<IEither<string, HttpResponse>> _003C_003Et__builder;

		public UnityWebRequest request;

		private UnityWebRequest _003C_003E7__wrap1;

		private object _003C_003Eu__1;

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

	private readonly TimeSpan _timeout;

	public UnityHttpTransport(TimeSpan timeout)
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

	private UnityWebRequest BuildRequest(HttpMethod method, Uri uri)
	{
		return null;
	}

	private void AddHeaders(UnityWebRequest request, (string Key, string Value)[] headers)
	{
	}

	private void SetContent(UnityWebRequest request, byte[] content)
	{
	}

	[AsyncStateMachine(typeof(_003CSendAsync_003Ed__8))]
	private IAwaiter<IEither<string, HttpResponse>> SendAsync(UnityWebRequest request)
	{
		return null;
	}
}
