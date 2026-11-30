using System.Runtime.CompilerServices;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.Roulette
{
	public class RouletteTargetActions
	{
		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly RouletteEntityModel _entityModel;

		[CompilerGenerated]
		private readonly TargetAction _003CPlayAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CExchangeAction_003Ek__BackingField;

		public TargetAction PlayAction
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayAction_003Ek__BackingField;
			}
		}

		public TargetAction ExchangeAction
		{
			[CompilerGenerated]
			get
			{
				return _003CExchangeAction_003Ek__BackingField;
			}
		}

		public RouletteTargetActions(GlobalModel globalModel, BattleModel battleModel, RouletteEntityModel entityModel, BattleScreenContent battleScreenContent)
		{
		}

		private void TriggerPlay()
		{
		}

		private void TriggerExchange()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
