using Core.Updater;
using Utils.UiState;

namespace Game.Battle
{
	public class CharacterStateUiUpdater : IUpdater
	{
		private enum CharacterVariantState
		{
			Idle = 0,
			Dead = 1,
			InVehicleDriver = 2,
			InVehiclePassenger = 3,
			InsideHideObject = 4,
			Arrested = 5,
			ArrestedProcess = 6,
			Knockout = 7,
			IsSwimming = 8
		}

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly StateElementBase _uiStateGroup;

		private CharacterVariantState _oldState;

		public CharacterStateUiUpdater(IBattleEntitiesModel battleEntitiesModel, StateElementBase uiStateGroup)
		{
		}

		public void Update()
		{
		}

		private CharacterVariantState GetState()
		{
			return CharacterVariantState.Idle;
		}
	}
}
