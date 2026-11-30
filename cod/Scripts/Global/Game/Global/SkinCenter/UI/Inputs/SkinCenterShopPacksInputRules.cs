using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Ecs.Message;
using Framework.Value.Values;
using Game.Global.Localization;
using Game.Global.ModalDialog.LayoutItems;
using Game.Global.Offers;
using Game.Global.PlayerPrefsFile;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.UI.SkinCenter;
using Models.Models.ShopPacks;
using Models.References.ShopPack;
using Network.Connection;
using UI;

namespace Game.Global.SkinCenter.UI.Inputs
{
	public class SkinCenterShopPacksInputRules
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CBuyCryptoCoins_003Ed__24 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public SkinCenterShopPacksInputRules _003C_003E4__this;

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
		private struct _003COnBuyPackConfirmed_003Ed__27 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public SkinCenterShopPacksInputRules _003C_003E4__this;

			public ShopPackDescription pack;

			public bool isFeatured;

			private HashSet<ShopPackItemDescription> _003CtoUnlock_003E5__2;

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

		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterShopPacksModel _shopPacksModel;

		private readonly GlobalModel _globalModel;

		private readonly ShopPackOwnershipModel _shopPackOwnership;

		private readonly ICoinsReadonlyModel _cryptoCoinsModel;

		private readonly ICoinsReadonlyModel _coinsModel;

		private readonly GlobalLocalizationKeys _localizationKeys;

		private readonly SkinCenterShopPacksViewDescriptions _viewDescriptions;

		private readonly CryptoCoinsPackViewDescriptions _cryptoCoinsPackViewDescriptions;

		private readonly IRoomConnection _roomConnection;

		private readonly IRoomConnection _buyCryptoRoomConnection;

		private readonly Text<string> _buyPackDescription;

		private readonly Text<string, Money> _buyPackPartsDescription;

		private readonly Text<Money> _buyPackButtonText;

		private readonly Text<string> _packPurchasedDescription;

		private readonly InputActions.BattleActions _inputActions;

		private bool _isInProgress;

		public SkinCenterShopPacksInputRules(SkinCenterDialogModel dialogModel, SkinCenterShopPacksModel shopPacksModel, GlobalModel globalModel, ShopPackOwnershipModel shopPackOwnership, ICoinsReadonlyModel cryptoCoinsModel, ICoinsReadonlyModel coinsModel, GlobalLocalizationKeys localizationKeys, SkinCenterShopPacksViewDescriptions viewDescriptions, CryptoCoinsPackViewDescriptions cryptoCoinsPackViewDescriptions, IRoomConnection roomConnection, IRoomConnection buyCryptoRoomConnection, InputActions.BattleActions inputActions)
		{
		}

		public void OnPackPreview()
		{
		}

		public void OnSexSwitch()
		{
		}

		public void OnArrowRight()
		{
		}

		public void OnArrowLeft()
		{
		}

		private void SwitchWeapon(int offset)
		{
		}

		public void OnBuyPack()
		{
		}

		[AsyncStateMachine(typeof(_003CBuyCryptoCoins_003Ed__24))]
		private void BuyCryptoCoins(int needCryptoCoins)
		{
		}

		private IText GetBuyPackDescription(ShopPackDescription pack)
		{
			return null;
		}

		private bool HasOwnedItems(ShopPackDescription pack)
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003COnBuyPackConfirmed_003Ed__27))]
		private void OnBuyPackConfirmed(ShopPackDescription pack, bool isFeatured)
		{
		}

		private static IMessage CreateBuyMessage(ShopPackDescription pack, bool isFeatured)
		{
			return null;
		}

		private void ReloadPacksIfPriceOutDated(IValue error)
		{
		}

		private void ShowPackPurchasedDialog(ShopPackDescription pack)
		{
		}

		private List<ModalLayoutItemModel> CreatePackPurchasedItems()
		{
			return null;
		}

		private void OnPackPurchasedDialogClosed()
		{
		}

		private void MarkPackContentsUnlocked(UnlockedSkinsPrefsModel unlockedSkinsPrefsModel, HashSet<ShopPackItemDescription> pack)
		{
		}

		private HashSet<ShopPackItemDescription> GatherNewContentDeliveredByPack(ShopPackDescription pack, ShopPackOwnershipModel ownership)
		{
			return null;
		}
	}
}
