using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ClientCore.Http;
using ClientCore.UrlSelectors;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Http.HttpTransport;
using Game.Global.Analytics;
using Game.Global.Models;
using Network.Config;

namespace Game.Start
{
	public class ConfigProvider : IConfigProvider
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003C_003CProvide_003Eb__9_0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<HttpFail, HttpResponse>> _003C_003Et__builder;

			public ConfigProvider _003C_003E4__this;

			private string _003Curl_003E5__2;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CProvide_003Ed__9 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<StartGameError, GameConfig>> _003C_003Et__builder;

			public ConfigProvider _003C_003E4__this;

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

		private const int _configDownloadAttemptsCount = 3;

		private readonly IHttpTransport _httpTransport;

		private readonly ConfigParser _configParser;

		private readonly ConnectGameLoggerModel _connectGameLoggerModel;

		private readonly AnalyticsGlobalModel _analyticsGlobalModel;

		private readonly IUrlSelector _urlSelector;

		private readonly int _maxAttempts;

		private int _attempts;

		public ConfigProvider(List<string> urls, IHttpTransport httpTransport, ConnectGameLoggerModel connectGameLoggerModel, AnalyticsGlobalModel analyticsGlobalModel)
		{
		}

		[AsyncStateMachine(typeof(_003CProvide_003Ed__9))]
		public IAwaiter<IEither<StartGameError, GameConfig>> Provide()
		{
			return null;
		}

		private bool CheckCondition()
		{
			return false;
		}

		private IEither<HttpFail, HttpResponse> DownloadFailed(HttpFail httpFail)
		{
			return null;
		}
	}
}
