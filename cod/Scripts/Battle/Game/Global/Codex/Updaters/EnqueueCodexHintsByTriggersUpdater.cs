using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Battle.Codex;
using Game.Battle.Inventory;
using Game.Global.Codex.Models;
using Models.Models.CharacterCargo;
using Models.Models.UnlockedVendorTreeNodes;
using Models.References;
using Models.References.Cargo;
using Models.References.VendorTree;

namespace Game.Global.Codex.Updaters
{
	public class EnqueueCodexHintsByTriggersUpdater : IUpdater
	{
		private readonly ClientCodexModel _model;

		private readonly ChangedSlotsInventoryModel _changedSlotsModel;

		private readonly CodexTriggersViewDescriptions _viewDescriptions;

		private readonly CharacterCargoModel _cargoModel;

		private readonly UnlockedVendorTreeNodesModel _unlockedNodes;

		[TupleElementNames(new string[] { "Node", "Codex" })]
		private readonly List<ValueTuple<VendorTreeNodeDescription, CodexDescription>> _pendingVendorTreeTriggers;

		private CargoDescription _wasCargo;

		public EnqueueCodexHintsByTriggersUpdater(ClientCodexModel model, ChangedSlotsInventoryModel changedSlotsModel, CodexTriggersViewDescriptions viewDescriptions, CharacterCargoModel cargoModel, UnlockedVendorTreeNodesModel unlockedNodes)
		{
		}

		public void Update()
		{
		}
	}
}
