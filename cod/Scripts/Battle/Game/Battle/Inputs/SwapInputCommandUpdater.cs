using Core.Updater;
using Models.Models.ItemActionProcess;
using Models.Prediction.BattleInput;

namespace Game.Battle.Inputs
{
	public class SwapInputCommandUpdater : IUpdater
	{
		private readonly InputModel _sprintInputModel;

		private readonly InputModel _aimInputModel;

		private readonly InputModel _crouchInputModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly InputIntentionModel _sprintIntentionModel;

		private bool _oldSprintTriggered;

		private bool _oldSprintIntention;

		public SwapInputCommandUpdater(InputModel sprintInputModel, InputModel aimInputModel, InputModel crouchInputModel, IBattleEntitiesModel battleEntitiesModel, BattleInputModel battleInputModel, InputIntentionModel sprintIntentionModel)
		{
		}

		public void Update()
		{
		}

		private bool CheckSprintAvailable(ItemActionProcessModel itemActionProcess)
		{
			return false;
		}
	}
}
