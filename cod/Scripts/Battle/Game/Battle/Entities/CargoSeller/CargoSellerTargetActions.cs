using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Codex.Models;
using Game.Global.Localization;
using Game.Global.Notification;
using Game.Global.PlayerPrefsFile;
using Models.References.CargoSeller;
using Network.Connections;
using UI;
using UnityEngine.Localization;

namespace Game.Battle.Entities.CargoSeller
{
	public class CargoSellerTargetActions
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CBuyCargo_003Ed__14 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CargoSellerTargetActions _003C_003E4__this;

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

		private readonly IRoomConnections _roomConnections;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly GlobalModel _globalModel;

		private readonly LocationCargoSellerDescription _locationCargoSellerDescription;

		private readonly InputActions _inputActions;

		private readonly GlobalLocalizationKeys _globalLocalizationKeys;

		private readonly BuyCargoLocalization _buyCargoLocalization;

		private readonly ClientCodexModel _clientCodexModel;

		private readonly PlayerPrefsModel _playerPrefsModel;

		private bool _isRequesting;

		[CompilerGenerated]
		private readonly TargetAction _003CBuy_003Ek__BackingField;

		public TargetAction Buy
		{
			[CompilerGenerated]
			get
			{
				return _003CBuy_003Ek__BackingField;
			}
		}

		public CargoSellerTargetActions(IRoomConnections roomConnections, BattleScreenContent battleScreenContent, BattleModel battleModel, GlobalModel globalModel, LocationCargoSellerDescription locationCargoSellerDescription, Text<long> tip, InputActions inputActions, GlobalLocalizationKeys globalLocalizationKeys)
		{
		}

		private void UnavailableAction(LocalizedString localizedString, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}

		private void TriggerAction()
		{
		}

		private void OpenDialog()
		{
		}

		[AsyncStateMachine(typeof(_003CBuyCargo_003Ed__14))]
		private void BuyCargo()
		{
		}

		private void CloseDialog()
		{
		}
	}
}
