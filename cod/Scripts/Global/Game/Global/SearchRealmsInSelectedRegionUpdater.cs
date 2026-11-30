using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Framework.Core.Now;
using Game.Shared.Models;
using Models.Models.RealmsListSerializer;
using Network.Connection;

namespace Game.Global
{
	public class SearchRealmsInSelectedRegionUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CRefreshRegionRealms_003Ed__13 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public SearchRealmsInSelectedRegionUpdater _003C_003E4__this;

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

		private RegionRealmsListItem[] _resultContainer;

		private readonly RealmsInfoModel _realmsInfoModel;

		private readonly string _region;

		private readonly RegionRealms _regionRealms;

		private readonly RegionUserExpiringResourcesModel _expiringResources;

		private readonly IRoomConnection _regionUserRoomConnection;

		private readonly SwitchRealmDialogModel _switchRealmDialog;

		private readonly PersonalNotificationModel _personalNotification;

		private readonly SwitchRealmLocalization _switchRealmLocalization;

		private readonly INow _now;

		private bool _isRequesting;

		public SearchRealmsInSelectedRegionUpdater(GlobalModel globalModel, IRoomConnection regionUserRoomConnection, SwitchRealmDialogModel switchRealmDialog, SwitchRealmLocalization switchRealmLocalization, INow now)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CRefreshRegionRealms_003Ed__13))]
		private void RefreshRegionRealms()
		{
		}
	}
}
