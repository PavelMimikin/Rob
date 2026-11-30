using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Framework.Core.Now;
using Framework.Ecs.Message;
using Framework.Value.Values;
using Game.Common;
using Game.Global.ModalDialog.LayoutItems;
using Game.Global.SkinCenter;
using Game.Global.SkinCenter.ViewDescriptions;
using Models.Models.BattlePass;
using Models.References.BattlePass;
using Models.References.Character.Customizer;
using Network.Connection;
using UI;
using UnityEngine.Localization;

namespace Game.Global.BattlePass
{
	public class BattlePassPurchaseRules
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass27_0
		{
			public BattlePassPurchaseRules _003C_003E4__this;

			public BattlePassDescription battlePass;

			internal void _003COnBuyPremiumPlusConfirmed_003Eb__0()
			{
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CBuyCryptoCoins_003Ed__25 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public BattlePassPurchaseRules _003C_003E4__this;

			public int needCryptoCoins;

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
		private struct _003COnBuyPremiumConfirmed_003Ed__26 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public BattlePassPurchaseRules _003C_003E4__this;

			public BattlePassDescription battlePass;

			private List<BattlePassPremiumRewardDescription> _003Crewards_003E5__2;

			private TaskAwaiter<bool> _003C_003Eu__1;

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
		private struct _003COnBuyPremiumPlusConfirmed_003Ed__27 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public BattlePassPurchaseRules _003C_003E4__this;

			public BattlePassDescription battlePass;

			private _003C_003Ec__DisplayClass27_0 _003C_003E8__1;

			private List<BattlePassPremiumRewardDescription> _003Crewards_003E5__2;

			private TaskAwaiter<bool> _003C_003Eu__1;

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
		private struct _003CSendCryptoCoinsPurchase_003Ed__29 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			public BattlePassPurchaseRules _003C_003E4__this;

			public Message message;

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
		private struct _003CSendItemRewardPurchase_003Ed__36 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public BattlePassPurchaseRules _003C_003E4__this;

			public Message message;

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
		private struct _003CSendPremiumRewardPurchase_003Ed__37 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public BattlePassPurchaseRules _003C_003E4__this;

			public Message message;

			public BattlePassPremiumRewardDescription reward;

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

		public static readonly Func<LocalizedString> NoShopActionsRestriction;

		private readonly GlobalModel _globalModel;

		private readonly BattlePassModel _battlePassModel;

		private readonly BattlePassAwardsModel _battlePassAwards;

		private readonly Func<int> _getPoints;

		private readonly SkinCenterModel _skinCenterModel;

		private readonly ICoinsReadonlyModel _cryptoCoinsModel;

		private readonly ICoinsReadonlyModel _coinsModel;

		private readonly INow _now;

		private readonly IRoomConnection _roomConnection;

		private readonly IRoomConnection _buyCryptoRoomConnection;

		private readonly Func<bool> _canBuyItemRewards;

		private readonly Func<LocalizedString> _getShopActionsRestriction;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly BattlePassViewDescriptions _viewDescriptions;

		private readonly InputActions.BattleActions _inputActions;

		private readonly Text<Money> _buyButtonText;

		private bool _isInProgress;

		public BattlePassPurchaseRules(GlobalModel globalModel, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwards, Func<int> getPoints, SkinCenterModel skinCenterModel, ICoinsReadonlyModel cryptoCoinsModel, ICoinsReadonlyModel coinsModel, INow now, IRoomConnection roomConnection, IRoomConnection buyCryptoRoomConnection, Func<bool> canBuyItemRewards, Func<LocalizedString> getShopActionsRestriction, GlobalScreenContent globalScreenContent, InputActions.BattleActions inputActions)
		{
		}

		public void BuyPremium()
		{
		}

		public void BuyPremiumPlus()
		{
		}

		public bool IsSeasonActive()
		{
			return false;
		}

		public void BuyReward(BattlePassRewardId reward)
		{
		}

		private void ConfirmCryptoCoinsPurchase(BattlePassDescription battlePass, int price, Text title, Text description, Action onConfirmed)
		{
		}

		private bool IsActiveBattlePass(BattlePassDescription battlePass)
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003CBuyCryptoCoins_003Ed__25))]
		private void BuyCryptoCoins(int needCryptoCoins)
		{
		}

		[AsyncStateMachine(typeof(_003COnBuyPremiumConfirmed_003Ed__26))]
		private void OnBuyPremiumConfirmed(BattlePassDescription battlePass)
		{
		}

		[AsyncStateMachine(typeof(_003COnBuyPremiumPlusConfirmed_003Ed__27))]
		private void OnBuyPremiumPlusConfirmed(BattlePassDescription battlePass)
		{
		}

		private void AddNotClaimedStartingRewards(BattlePassDescription battlePass, List<BattlePassPremiumRewardDescription> rewards)
		{
		}

		[AsyncStateMachine(typeof(_003CSendCryptoCoinsPurchase_003Ed__29))]
		private Task<bool> SendCryptoCoinsPurchase(Message message)
		{
			return null;
		}

		private void BuyFreeReward(BattlePassDescription battlePass, int index)
		{
		}

		private void BuyRepeatableReward(BattlePassDescription battlePass)
		{
		}

		private void BuyPremiumReward(BattlePassDescription battlePass, int index)
		{
		}

		private void ClaimMainReward(BattlePassDescription battlePass)
		{
		}

		private bool TryShowShopActionsRestriction()
		{
			return false;
		}

		private Text GetNotification(BattlePassRewardRestriction restriction)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CSendItemRewardPurchase_003Ed__36))]
		private void SendItemRewardPurchase(Message message)
		{
		}

		[AsyncStateMachine(typeof(_003CSendPremiumRewardPurchase_003Ed__37))]
		private void SendPremiumRewardPurchase(Message message, BattlePassPremiumRewardDescription reward)
		{
		}

		private void ShowError(IValue error)
		{
		}

		private void ShowError(string notification)
		{
		}

		public void ShowRewardSkin(BattlePassRewardId reward)
		{
		}

		private void ShowMainRewardSkin(BattlePassDescription battlePass)
		{
		}

		private void ShowSkin(BattlePassPremiumRewardDescription reward)
		{
		}

		private void ShowPremiumRewardsReceived(List<BattlePassPremiumRewardDescription> rewards, Action onAccepted)
		{
		}

		private void ShowRewardsReceived(List<ModalLayoutItemModel> items, Action onAccepted)
		{
		}

		private ModalLayoutItemModel CreateItem(BattlePassPremiumRewardDescription reward)
		{
			return null;
		}

		private SkinCenterCellSizesViewDescription.CellDescription GetModalCell(BattlePassPremiumRewardDescription reward, CharacterSexDescription sex)
		{
			return null;
		}
	}
}
