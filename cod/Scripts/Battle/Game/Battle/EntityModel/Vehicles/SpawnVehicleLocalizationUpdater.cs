using Core.Updater;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Global.SkinCenter.ViewDescriptions;
using Models.Models.PlayerBattle;
using Models.Models.PrimitiveModel;
using Models.References.Battle;
using Models.References.Car;
using Models.References.Helicopter;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.Vehicles
{
	public class SpawnVehicleLocalizationUpdater : IUpdater
	{
		private readonly PlayerBattleModel _playerBattleModel;

		private readonly IPrimitiveModel<PlayerRoleDescription> _role;

		private readonly HintTipKeys _hintTipKeys;

		private readonly CarSkinViewDescriptions _carSkinViewDescriptions;

		private readonly HelicopterSkinViewDescriptions _helicopterSkinViewDescriptions;

		private LocalizedString _selectedCarName;

		private LocalizedString _selectedHelicopterName;

		public SpawnVehicleLocalizationUpdater(PlayerBattleModel playerBattleModel, IPrimitiveModel<PlayerRoleDescription> role, HintTipKeys hintTipKeys, CarSkinViewDescriptions carSkinViewDescriptions, HelicopterSkinViewDescriptions helicopterSkinViewDescriptions)
		{
		}

		public void Update()
		{
		}

		private void UpdateCarHint()
		{
		}

		private void UpdateHelicopterHint()
		{
		}

		private CarDescription GetSelectedCar()
		{
			return null;
		}

		private HelicopterDescription GetSelectedHelicopter()
		{
			return null;
		}
	}
}
