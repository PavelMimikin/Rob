using System.Collections.Generic;
using Framework.Core.Now;
using Game.Battle.Target;
using Game.Targets;
using UnityEngine.Localization;

namespace Game.Battle.Entities.LocationDefenseBlock
{
	public class LocationDefenseBlockProvider : TargetActionsProvider
	{
		private readonly LocationDefenseBlockActions _actions;

		private readonly BattleModel _battleModel;

		private readonly LocationDefenseBlockEntityModel _entityModel;

		private readonly LocalizationKeys _localizationKeys;

		private readonly INow _now;

		private readonly LocalizedString _raidNoDecoderNotification;

		public LocationDefenseBlockProvider(LocationDefenseBlockActions actions, BattleModel battleModel, LocationDefenseBlockEntityModel entityModel, LocalizationKeys localizationKeys)
		{
		}

		protected internal override void FillTargetActions(List<ITargetAction> actions)
		{
		}
	}
}
