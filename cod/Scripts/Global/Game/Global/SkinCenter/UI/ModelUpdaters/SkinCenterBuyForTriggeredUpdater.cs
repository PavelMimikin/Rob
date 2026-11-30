using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Core.Updater;
using Framework.Core.Now;
using Framework.Ecs.Message;
using Game.Common;
using Game.Global.Localization;
using Game.Global.ModalDialog;
using Game.Global.Offers;
using Game.Global.Payments;
using Game.Global.ProcessingDialog;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UI.SkinCenter;
using Game.Shared.Models;
using Network.Connection;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.UI.ModelUpdaters
{
	public class SkinCenterBuyForTriggeredUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CBuyCoins_003Ed__28 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public int needCryptoCoins;

			public SkinCenterBuyForTriggeredUpdater _003C_003E4__this;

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
		private struct _003COnBuySkinMessage_003Ed__25 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public SkinCenterBuyForTriggeredUpdater _003C_003E4__this;

			public ITemporaryIdentified skin;

			public IMessage message;

			private TaskAwaiter _003C_003Eu__1;

			private object _003C_003Eu__2;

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

		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		private readonly ICoinsReadonlyModel _cryptoCoinsModel;

		private readonly ICoinsReadonlyModel _coinsModel;

		private readonly IRoomConnection _buySkinRoom;

		private readonly IRoomConnection _buyCryptoRoom;

		private readonly GlobalLocalizationKeys _localizationKeys;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _soundModel;

		private readonly ModalDialogModel _modalDialogModel;

		private readonly IPaymentsProcessor _paymentsProcessor;

		private readonly PaymentsModel _paymentsModel;

		private readonly CryptoCoinsPackViewDescriptions _viewDescriptions;

		private readonly SkinCenterShopPacksModel _shopPacksModel;

		private readonly INow _now;

		private readonly bool _isBattlePassAvailable;

		private readonly bool _canBuyCrypto;

		private readonly LocalizedString _cantBuyCryptoReason;

		private readonly ProcessingScreenModel _processingScreenModel;

		private readonly InputActions.BattleActions _inputActions;

		private bool _isInProgress;

		public SkinCenterBuyForTriggeredUpdater(GlobalModel globalModel, IRoomConnection buySkinRoom, IRoomConnection buyCryptoRoom, GlobalScreenContent content, bool canBuyCrypto, LocalizedString cantBuyCryptoReason, ICoinsReadonlyModel cryptoCoinsModel, ICoinsReadonlyModel coinsModel, SkinCenterShopPacksModel shopPacksModel, INow now, bool isBattlePassAvailable, InputActions.BattleActions inputActions)
		{
		}

		public void Update()
		{
		}

		private void OnBuyFor()
		{
		}

		private void OnCharacterBuy(CharacterTabDescription characterTab, ITemporaryIdentified skin)
		{
		}

		[AsyncStateMachine(typeof(_003COnBuySkinMessage_003Ed__25))]
		private void OnBuySkinMessage(ITemporaryIdentified skin, IMessage message)
		{
		}

		private bool TryGoToBattlePassReward(ITemporaryIdentified skin)
		{
			return false;
		}

		private bool TryGoToPack(ITemporaryIdentified skin)
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003CBuyCoins_003Ed__28))]
		private Task BuyCoins(int needCryptoCoins)
		{
			return null;
		}
	}
}
