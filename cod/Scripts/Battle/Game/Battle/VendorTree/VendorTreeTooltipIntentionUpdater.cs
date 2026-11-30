using System.Collections.Generic;
using Content.Disposable;
using Core.Updater;
using Game.Battle.VendorTree.Models;
using Models.Models.BattleCharacter;
using Models.References.VendorTree;

namespace Game.Battle.VendorTree
{
	public class VendorTreeTooltipIntentionUpdater : IUpdater
	{
		private readonly VendorTreeDialogModel _model;

		private readonly BattleCharacterModel _battleCharacterModel;

		private VendorTreeNodeDescription _selectionNode;

		private bool _isSelectionNodeLockedByImprisonmentYears;

		private readonly Dictionary<VendorTreeNodeDescription, IDisposableContent<VendorTreeItemView>> _nodeContents;

		public VendorTreeTooltipIntentionUpdater(VendorTreeDialogModel model, BattleCharacterModel battleCharacterModel, VendorTreeViewContext viewContext)
		{
		}

		public void Update()
		{
		}
	}
}
