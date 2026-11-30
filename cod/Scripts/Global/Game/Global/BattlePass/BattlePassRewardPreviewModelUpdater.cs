using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UI.SkinCenter;
using Models.References.BattlePass;

namespace Game.Global.BattlePass
{
	public class BattlePassRewardPreviewModelUpdater : IUpdater
	{
		private const string _cryptoCoinsId = "battlePassCryptoCoins";

		private const string _inventoryItemId = "battlePassInventoryItem";

		private readonly SkinCenterDialogModel _dialogModel;

		private readonly INow _now;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly SkinCenterShopPackPreviewModel _previewModel;

		private readonly SkinCenterTemporaryModel _temporaryModel;

		private bool _wasActive;

		private BattlePassRewardId? _lastReward;

		public BattlePassRewardPreviewModelUpdater(SkinCenterDialogModel dialogModel, INow now, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}

		private void AddPremiumReward(BattlePassPremiumRewardDescription reward)
		{
		}

		private void AddCharacterItem(CharacterTabDescription characterTab, string id, string oppositeSexId)
		{
		}

		private void DressOppositeSexBeforeSwitch(CharacterTabDescription sexCharacterTab, string oppositeSexId)
		{
		}

		private CharacterTabDescription GetPreviewCharacterTab(CharacterTabDescription characterTab, string id)
		{
			return null;
		}

		private void AddItem(SkinCenterTab itemTab, string id, ITemporaryIdentified ownershipModel)
		{
		}
	}
}
