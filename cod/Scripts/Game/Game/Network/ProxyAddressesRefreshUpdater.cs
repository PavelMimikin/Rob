using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Start;
using Models.Models.RegionUserBattleRoom;
using Network.Connection;

namespace Game.Network
{
	public class ProxyAddressesRefreshUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CRefresh_003Ed__7 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ProxyAddressesRefreshUpdater _003C_003E4__this;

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

		private readonly ProxyConfigProvider _proxyConfigProvider;

		private readonly List<string> _proxyConfigUrls;

		private readonly ProxyAddressesModel _proxyAddressesModel;

		private readonly RegionUserBattleRoomModel _battleRoomModel;

		private bool _wasInBattle;

		public ProxyAddressesRefreshUpdater(ProxyConfigProvider proxyConfigProvider, List<string> proxyConfigUrls, ProxyAddressesModel proxyAddressesModel, RegionUserBattleRoomModel battleRoomModel)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CRefresh_003Ed__7))]
		private void Refresh()
		{
		}
	}
}
