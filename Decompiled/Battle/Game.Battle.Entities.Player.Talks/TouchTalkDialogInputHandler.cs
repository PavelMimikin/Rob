using Core.Updater;
using Inputs;

namespace Game.Battle.Entities.Player.Talks;

internal class TouchTalkDialogInputHandler : IInputHandler
{
	private readonly TalkInternalModel _model;

	private readonly TalkDialogView _view;

	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public TouchTalkDialogInputHandler(TalkInternalModel model, TalkDialogModel dialogModel, BattleModel battleModel, TalkDialogView view)
	{
	}

	private void SkipTalk()
	{
	}
}
