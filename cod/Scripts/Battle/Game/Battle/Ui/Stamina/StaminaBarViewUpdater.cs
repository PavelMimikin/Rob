using Core.Updater;
using Framework.Core.Now;
using Models.Models.BattleCharacterStamina;

namespace Game.Battle.Ui.Stamina
{
	public class StaminaBarViewUpdater : IUpdater
	{
		private readonly BattleCharacterStaminaModel _model;

		private readonly INow _now;

		private readonly StaminaBarView _view;

		private int _lastStaminaAmount;

		public StaminaBarViewUpdater(BattleCharacterStaminaModel model, INow now, StaminaBarView view, BattleStaminaViewDescription battleStaminaViewDescription)
		{
		}

		public void Update()
		{
		}
	}
}
