using Core.Updater;
using Game.Battle.VendorTree.Models;
using Game.Common;
using Game.Global.PlayerPrefsFile;
using Models.Models.BattleCharacter;
using Models.Models.RegionUserSettlement;
using Models.Models.UnlockedVendorTreeNodes;
using Models.References.VendorTree;

namespace Game.Battle.VendorTree
{
	public class VendorTreeItemViewUpdater : IUpdater
	{
		private readonly VendorTreeDialogModel _model;

		private readonly PlayerPrefsModel _playerPrefsModel;

		private readonly RegionUserSettlementModel _settlementModel;

		private readonly UnlockedVendorTreeNodesModel _unlockedVendorTreeNodes;

		private readonly BattleCharacterModel _battleCharacterModel;

		private readonly VendorTreeNodeDescription _nodeDescription;

		private readonly VendorTreeNodeParams _nodeParams;

		private readonly VendorTreeItemView _view;

		private bool? _isSelected;

		private bool? _isNew;

		public VendorTreeItemViewUpdater(VendorTreeDialogModel model, PlayerPrefsModel playerPrefsModel, BattleCharacterModel battleCharacterModel, RegionUserSettlementModel settlementModel, VendorTreeNodeDescription nodeDescription, VendorTreeItemView view, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}

		private void UpdateNew(bool isSelected)
		{
		}

		private VendorTreeItemView.UnlockState GetState()
		{
			return VendorTreeItemView.UnlockState.Locked;
		}
	}
}
