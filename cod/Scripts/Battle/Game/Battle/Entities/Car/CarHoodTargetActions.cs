using System.Runtime.CompilerServices;
using Game.Battle.Entities.Car.Models;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Codex.Models;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Models.SettlementHelperModel;
using Models.Models.WorldEntities;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Car
{
	public class CarHoodTargetActions : ICarUpgradesHolderTargetActions
	{
		private readonly int _vehicleId;

		private readonly CarUpgradesHolderOpenModel _carUpgradesHolderOpenModel;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly ISettlementHelperModel _settlementHelperModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly ClientCodexModel _clientCodexModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		[CompilerGenerated]
		private readonly TargetAction _003COpen_003Ek__BackingField;

		public TargetAction Open
		{
			[CompilerGenerated]
			get
			{
				return _003COpen_003Ek__BackingField;
			}
		}

		public CarHoodTargetActions(IBattleEntitiesModel battleEntitiesModel, BattleScreenContent battleScreenContent, BattleModel battleModel, GlobalModel globalModel, int vehicleId)
		{
		}

		private void OpenHood()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id)
		{
		}

		public bool HasAccess()
		{
			return false;
		}
	}
}
