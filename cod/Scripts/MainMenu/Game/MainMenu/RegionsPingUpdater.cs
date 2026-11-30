using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Framework.Core.Now;
using Framework.Http.Dns;
using Framework.Http.Ping;
using Game.Global;

namespace Game.MainMenu
{
	public class RegionsPingUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CRefreshPing_003Ed__10 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public RegionInfo regionInfo;

			public RegionsPingUpdater _003C_003E4__this;

			public long now;

			private object _003C_003Eu__1;

			private IEnumerator<IPAddress> _003C_003E7__wrap1;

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

		private const int _refreshCooldown = 30000;

		private readonly GlobalModel _globalModel;

		private readonly MainMenuGlobalModel _mainMenuGlobalModel;

		private readonly IDns _dns;

		private readonly INow _now;

		private readonly IPing _unityPing;

		private bool _isRequesting;

		private bool _isInited;

		public RegionsPingUpdater(GlobalModel globalModel, IDns dns, INow now, IPing unityPing)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CRefreshPing_003Ed__10))]
		private void RefreshPing(RegionInfo regionInfo, long now)
		{
		}
	}
}
