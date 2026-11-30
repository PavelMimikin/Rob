using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ClientCore.Http;
using ClientCore.UrlSelectors;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;
using Framework.Http.HttpTransport;
using Game.Global.Analytics;
using Game.Global.Models;

namespace Game.Start
{
	public class ProxyConfigProvider
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CProvide_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<Unit, Dictionary<string, List<IPAddress>>>> _003C_003Et__builder;

			public ProxyConfigProvider _003C_003E4__this;

			public List<string> urls;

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

		private readonly ConnectGameLoggerModel _connectGameLoggerModel;

		private readonly AnalyticsGlobalModel _analyticsGlobalModel;

		private int _attempts;

		public ProxyConfigProvider(IHttpTransport httpTransport, ConnectGameLoggerModel connectGameLoggerModel, AnalyticsGlobalModel analyticsGlobalModel)
		{
		}

		[AsyncStateMachine(typeof(_003CProvide_003Ed__6))]
		public IAwaiter<IEither<Unit, Dictionary<string, List<IPAddress>>>> Provide(List<string> urls)
		{
			return null;
		}

		private bool CheckCondition()
		{
			return false;
		}

		private static Dictionary<string, List<IPAddress>> Parse(Dictionary<string, List<string>> hosts)
		{
			return null;
		}

		private IEither<HttpFail, HttpResponse> LeftDownloadConfig(HttpFail httpFail, IUrlSelector urlSelector)
		{
			return null;
		}
	}
}
