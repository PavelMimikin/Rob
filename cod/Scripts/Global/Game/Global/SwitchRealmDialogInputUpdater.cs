using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Global.ModalDialog;
using Game.Shared;
using Game.Shared.Models;
using Game.Steam;
using Game.UI;
using Inputs;
using Network.Connection;
using UI;

namespace Game.Global
{
	public class SwitchRealmDialogInputUpdater : IInputHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSearchRealm_003Ed__14 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public SwitchRealmDialogInputUpdater _003C_003E4__this;

			private int _003Crealm_003E5__2;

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

		private readonly GlobalModel _globalModel;

		private readonly SwitchRealmDialogModel _switchRealmDialog;

		private readonly ModalInputFieldModel _realmInputModel;

		private readonly NetworkStatusModel _networkStatusModel;

		private readonly GlobalUISoundModel _soundModel;

		private readonly IRoomConnection _regionUserRoom;

		private readonly RealmsInfoModel _realmsInfo;

		private readonly SwitchRealmViewDescription _switchRealmViewDescription;

		private readonly Action _searchRealm;

		private readonly RegionUserExpiringResourcesModel _regionUserExpiringResourcesModel;

		[CompilerGenerated]
		private readonly ValueTuple<InputMask, IUpdater>[] _003CHandlers_003Ek__BackingField;

		public ValueTuple<InputMask, IUpdater>[] Handlers
		{
			[CompilerGenerated]
			get
			{
				return _003CHandlers_003Ek__BackingField;
			}
		}

		public InputHandlerPriority Priority
		{
			get
			{
				return InputHandlerPriority.Common;
			}
		}

		public SwitchRealmDialogInputUpdater(GlobalModel globalModel, SwitchRealmViewDescription switchRealmViewDescription, SwitchRealmDialogView view, CompositeButtonView closeButton, SwitchRealmDialogModel switchRealmDialog, ModalInputFieldModel realmIdInputModel, InputActions actions, GlobalUISoundModel soundModel, IRoomConnection regionUserRoom, ClickableItemsModel<RealmEntry> realmEntries, ClickableItemsModel<RealmEntry> toolTipRealmEntries, PointerItemsModel<SteamFriend> friendTooltipItems, PointerItemsModel<List<SteamFriend>> moreFriendsTooltipItems, RealmsInfoModel realmsInfo, RegionUserExpiringResourcesModel regionUserExpiringResourcesModel, NetworkStatusModel networkStatusModel, UpdaterPool updaterPool, IRegisterDisposable disposable)
		{
		}

		private void OnSwitchRealmConfirmClicked()
		{
		}

		private void OnSearchButtonClicked()
		{
		}

		private void OnRefreshButtonClicked()
		{
		}

		[AsyncStateMachine(typeof(_003CSearchRealm_003Ed__14))]
		private void SearchRealm()
		{
		}

		private void OnRealmEntryClicked(RealmEntry entry)
		{
		}

		private void CloseDialog()
		{
		}
	}
}
