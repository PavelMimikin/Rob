using Core.Updater;
using Game.Battle.Ui;
using Models.Models.WeaponSpreadArgs;

namespace Game.Battle.EntityModel.Player
{
	public class PlayerShotUiUpdater : IUpdater
	{
		private readonly HitMarkerModel _hitMarkerModel;

		private readonly AimPointerView _aimPointerView;

		private readonly WeaponSpreadArgsModel _spreadArgsModel;

		public PlayerShotUiUpdater(HitMarkerModel hitMarkerModel, AimPointerView aimPointerView, WeaponSpreadArgsModel spreadArgsModel)
		{
		}

		public void Update()
		{
		}
	}
}
