using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core;
using Framework.Core.Now;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.LocationEvents;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Codex.Models;
using Game.Global.Localization;
using Game.Global.ModalDialog;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Models.InteractEntity;
using Models.References.CashWithdrawal;
using Network.Connection;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.CashWithdrawal
{
	public class CashWithdrawalTargetActions
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CCashWithdrawalConfirm_003Ed__24 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CashWithdrawalTargetActions _003C_003E4__this;

			public int cash;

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

		[CompilerGenerated]
		private readonly TargetAction _003CWithdrawalCashAction_003Ek__BackingField;

		private readonly LocationCashWithdrawalDescription _cashWithdrawal;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly ModalDialogModel _modalDialogModel;

		private readonly GlobalLocalizationKeys _globalLocalizationKeys;

		private readonly InventoryKeys _inventoryKeys;

		private readonly InputActions _inputActions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly LocationEventModel _locationEventModel;

		private readonly IRoomConnection _regionRoomConnection;

		private readonly INow _now;

		private readonly CashWithdrawalClientModel _cashWithdrawalModel;

		private readonly IInteractEntityModel _interactEntityModel;

		private readonly ClientCodexModel _clientCodexModel;

		private bool _isRequesting;

		private bool _isDisposed;

		private bool _isConfirm;

		public TargetAction WithdrawalCashAction
		{
			[CompilerGenerated]
			get
			{
				return _003CWithdrawalCashAction_003Ek__BackingField;
			}
		}

		public CashWithdrawalTargetActions(LocationCashWithdrawalDescription cashWithdrawal, GlobalModel globalModel, CashWithdrawalClientModel cashWithdrawalModel, GlobalLocalizationKeys globalLocalizationKeys, BattleScreenContent screenContent, IBattleEntitiesModel battleEntitiesModel, LocationEventModel locationEventModel, IRoomConnection regionRoomConnection, InputActions inputActions, IInteractEntityModel interactEntityModel, INow now, IRegisterDisposable registerDisposable)
		{
		}

		private void OnCashWithdrawalAction()
		{
		}

		private bool IsDialogValid()
		{
			return false;
		}

		private void OnUnavailableAction(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}

		[AsyncStateMachine(typeof(_003CCashWithdrawalConfirm_003Ed__24))]
		private void CashWithdrawalConfirm(int cash)
		{
		}

		private void OnClosedDialog()
		{
		}
	}
}
