using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DevToDev.Core.Internal.Backends.Json;
using DevToDev.Core.Internal.Backends.Responses;
using DevToDev.Core.Internal.Backends.Responses.Certificate;
using DevToDev.Core.Internal.Backends.Responses.Config;
using DevToDev.Core.Internal.Backends.Responses.ReceiptValidation;
using DevToDev.Core.Internal.Backends.Responses.Report;
using DevToDev.Core.Internal.Networks;

namespace DevToDev.Core.Internal.Backends
{
	internal sealed class Backend : IBackend
	{
		private enum ResponseAction
		{
			Proceed = 0,
			Retry = 1,
			NoInternet = 2
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CRequestCertificate_003Ed__10 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<BaseCertificateResponse> _003C_003Et__builder;

			public string certificateId;

			public Backend _003C_003E4__this;

			private ConfiguredTaskAwaitable<Response>.ConfiguredTaskAwaiter _003C_003Eu__1;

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
		private struct _003CExecuteWithHostFallback_003Ed__16<T> : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

			public Backend _003C_003E4__this;

			public Action<IRequestBuilder> requestBuilder;

			public string requestBuilderError;

			public Func<T> fallbackResult;

			public Func<Response, T> handleResponse;

			private string _003CactiveHost_003E5__2;

			private ConfiguredTaskAwaitable<Response>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private ConfiguredTaskAwaitable<T>.ConfiguredTaskAwaiter _003C_003Eu__2;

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
		private struct _003CRetryOnNextHost_003Ed__17<T> : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

			public Backend _003C_003E4__this;

			public string failedHost;

			public string requestBuilderError;

			public Action<IRequestBuilder> requestBuilder;

			public Func<Response, T> handleResponse;

			public Func<T> fallbackResult;

			public string responseError;

			private ConfiguredTaskAwaitable<T>.ConfiguredTaskAwaiter _003C_003Eu__1;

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

		private const int LEGAL_REASONS_STATUS_CODE = 451;

		private readonly INetwork network;

		private readonly IHostResolver hostResolver;

		private readonly IJsonParser jsonParser;

		private readonly IContentBuilder contentBuilder;

		public Backend(INetwork network, IHostResolver hostResolver, IJsonParser jsonParser, IContentBuilder contentBuilder)
		{
		}

		public Task<BaseReportResult> SendReport(string appKey, Identifiers identifiers, Package package)
		{
			return null;
		}

		public Task<BaseConfig> RequestConfig(string appKey, Identifiers identifiers, Versions versions)
		{
			return null;
		}

		public Task<BaseResponse> RequestIdentification(string appKey, int attempt, Identifiers identifiers)
		{
			return null;
		}

		public Task<BaseReceiptValidationResponse> RequestReceiptValidation(string receipt, string certificate, string applicationId, string deviceId)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CRequestCertificate_003Ed__10))]
		public Task<BaseCertificateResponse> RequestCertificate(string certificateId)
		{
			return null;
		}

		public Task<BaseResponse> RequestABTestConfig(string appKey, Identifiers identifiers, Versions versions, BackendUserCard userCard)
		{
			return null;
		}

		public Task<BaseResponse> RequestABTestsInvolvedExperiments(string appKey, Identifiers identifiers, ABTestsSuitableExperiment[] suitableExperiments)
		{
			return null;
		}

		private static ResponseAction ClassifyResponse(Response response)
		{
			return ResponseAction.Proceed;
		}

		private static bool IsNoInternetMessage(string description)
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003CExecuteWithHostFallback_003Ed__16<>))]
		private Task<T> ExecuteWithHostFallback<T>(string requestBuilderError, Action<IRequestBuilder> requestBuilder, Func<Response, T> handleResponse, Func<T> fallbackResult)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CRetryOnNextHost_003Ed__17<>))]
		private Task<T> RetryOnNextHost<T>(string failedHost, string requestBuilderError, Action<IRequestBuilder> requestBuilder, Func<Response, T> handleResponse, Func<T> fallbackResult, string responseError)
		{
			return null;
		}
	}
}
