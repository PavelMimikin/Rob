using System.Collections.Generic;
using Framework.Core.Collections;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Global.Inventory;
using Game.Targets;
using Models.Models.AccessEntity;
using Models.Models.LootObjectModel.Static;
using Models.References.Location;
using UI;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.AccessEntity
{
	public class AccessEntityTargetProvider : TargetActionsProvider
	{
		private readonly AccessEntityTargetActions _actions;

		private readonly AccessEntityModel _model;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly ComputedLocationDescription _location;

		private readonly ReadOnly.Dictionary<int, StaticLootObjectModel> _staticLootObjects;

		private readonly Text<LocalizedString> _needAccessItemNotification;

		public AccessEntityTargetProvider(AccessEntityTargetActions actions, AccessEntityModel model, BattleModel battleModel, UnavailableTargetActionsKeys unavailableKeys, InventoryItemViewDescriptions itemViewDescriptions)
		{
		}

		protected internal override void FillTargetActions(List<ITargetAction> actions)
		{
		}
	}
}
