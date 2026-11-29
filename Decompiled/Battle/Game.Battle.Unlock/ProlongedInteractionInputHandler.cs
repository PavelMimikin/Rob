using Core.Updater;
using Game.Battle.Entities.DeferredOpen;
using Game.Battle.Entities.Player.ProlongedActions;
using Inputs;
using Models.Prediction.BattleInput;

namespace Game.Battle.Unlock;

public class ProlongedInteractionInputHandler : IInputHandler
{
	private readonly BattleInputModel _battleInputModel;

	private readonly ProlongedActionProcessModel _prolongedActionProcessModel;

	private readonly DeferredOpenModel _deferredOpenModel;

	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public ProlongedInteractionInputHandler(InputActions.BattleActions actions, BattleModel battleModel)
	{
	}

	private void Interrupt()
	{
	}
}
