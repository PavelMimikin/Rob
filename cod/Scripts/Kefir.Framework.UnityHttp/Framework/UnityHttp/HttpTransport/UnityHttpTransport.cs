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

namespace Framework.UnityHttp.HttpTransport
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class UnityHttpTransport : IHttpTransport
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendAsync_003Ed__8 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 0, 1, 1 })]
			public AsyncBuilder<IEither<string, HttpResponse>> _003C_003Et__builder;

			[System.Runtime.CompilerServices.Nullable(0)]
			public UnityWebRequest request;

			[System.Runtime.CompilerServices.Nullable(0)]
			private UnityWebRequest _003C_003E7__wrap1;

			[System.Runtime.CompilerServices.Nullable(0)]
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
			private void SetStateMachine([System.Runtime.CompilerServices.Nullable(0)] IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine([System.Runtime.CompilerServices.Nullable(0)] IAsyncStateMachine stateMachine)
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

		public IAwaiter<IEither<string, HttpResponse>> Send(HttpMethod method, Uri uri, [TupleElementNames(new string[] { "Key", "Value" })][System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0, 1, 1 })] ValueTuple<string, string>[] headers)
		{
			return null;
		}

		public IAwaiter<IEither<string, HttpResponse>> Send(HttpMethod method, Uri uri, [TupleElementNames(new string[] { "Key", "Value" })][System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0, 1, 1 })] ValueTuple<string, string>[] headers, byte[] content)
		{
			return null;
		}

		private UnityWebRequest BuildRequest(HttpMethod method, Uri uri)
		{
			return null;
		}

		private void AddHeaders(UnityWebRequest request, [TupleElementNames(new string[] { "Key", "Value" })][System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0, 1, 1 })] ValueTuple<string, string>[] headers)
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
}
