using Core.Updater;
using Framework.Core.Now;
using Models.Models.BattleCharacter;
using Models.Models.BattleCharacterStamina;
using Models.Models.BattleCharacterStateModel;

namespace Game.Battle.Ui.Stamina
{
	public class StaminaVisibilityViewUpdater : IUpdater
	{
		private readonly BattleCharacterStaminaModel _model;

		private readonly IBattleCharacterStateModel _stateModel;

		private readonly INow _now;

		private readonly StaminaBarView _view;

		private readonly BattleStaminaViewDescription _battleStaminaViewDescription;

		private int _lastStaminaAmount;

		private long _tsToHide;

		private float _alpha;

		public StaminaVisibilityViewUpdater(BattleCharacterModel serverModel, BattleCharacterStaminaModel model, INow now, StaminaBarView view, BattleStaminaViewDescription battleStaminaViewDescription)
		{
		}

		public void Update()
		{
		}

		private void SetAlpha(float alpha)
		{
		}
	}
}
