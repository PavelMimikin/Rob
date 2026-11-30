using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Http.HttpTransport;
using Game.Global.Analytics;
using Game.Global.Models;
using Network.Config;

namespace Game.Start
{
	public class CommandLineConfigProvider : IConfigProvider
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CProvide_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<StartGameError, GameConfig>> _003C_003Et__builder;

			public CommandLineConfigProvider _003C_003E4__this;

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

		private readonly IConfigProvider _defaultConfig;

		private readonly IHttpTransport _httpTransport;

		private readonly ConnectGameLoggerModel _connectGameLoggerModel;

		private readonly AnalyticsGlobalModel _analyticsGlobalModel;

		public CommandLineConfigProvider(Options options, IHttpTransport httpTransport, ConnectGameLoggerModel connectGameLoggerModel, AnalyticsGlobalModel analyticsGlobalModel)
		{
		}

		[AsyncStateMachine(typeof(_003CProvide_003Ed__5))]
		public IAwaiter<IEither<StartGameError, GameConfig>> Provide()
		{
			return null;
		}

		private static List<string> ParseCommandLineConfigUrls()
		{
			return null;
		}
	}
}
