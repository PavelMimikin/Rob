using Core.Updater;
using Utils.UiState;

namespace Game.Battle;

public class CharacterStateUiUpdater : IUpdater
{
	private enum CharacterVariantState
	{
		Idle,
		Dead,
		InVehicleDriver,
		InVehiclePassenger,
		InsideHideObject,
		Arrested,
		ArrestedProcess,
		Knockout,
		IsSwimming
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
