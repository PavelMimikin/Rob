using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Framework.Utility.Sink;

namespace Analytics
{
	public class HttpSink : ISink, IDisposable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendAsync_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public HttpSink _003C_003E4__this;

			public byte[] message;

			private int _003CstartIndex_003E5__2;

			private string[] _003Cerrors_003E5__3;

			private int _003Ci_003E5__4;

			private int _003Cindex_003E5__5;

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
		private struct _003CTrySendAsync_003Ed__7 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

			public byte[] message;

			public HttpSink _003C_003E4__this;

			public Uri url;

			private HttpRequestMessage _003Crequest_003E5__2;

			private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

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

		private readonly HttpClient _httpClient;

		private readonly Uri[] _urls;

		private readonly string _mediaType;

		private int _startIndex;

		public HttpSink(IReadOnlyList<string> urls, string credentials, string mediaType)
		{
		}

		public ValueTask Write(ReadOnlyMemory<byte> message)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ValueTask);
		}

		[AsyncStateMachine(typeof(_003CSendAsync_003Ed__6))]
		private void SendAsync(byte[] message)
		{
		}

		[AsyncStateMachine(typeof(_003CTrySendAsync_003Ed__7))]
		private Task<string> TrySendAsync(Uri url, byte[] message)
		{
			return null;
		}

		public void Dispose()
		{
		}
	}
}
