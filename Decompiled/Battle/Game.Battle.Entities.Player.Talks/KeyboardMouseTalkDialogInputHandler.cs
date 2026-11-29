using Core.Updater;
using Inputs;

namespace Game.Battle.Entities.Player.Talks;

internal class KeyboardMouseTalkDialogInputHandler : IInputHandler
{
	private readonly TalkInternalModel _model;

	private readonly TalkDialogModel _dialogModel;

	private readonly TalkDialogView _view;

	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public KeyboardMouseTalkDialogInputHandler(TalkInternalModel model, TalkDialogModel dialogModel, BattleModel battleModel, InputActions inputActions, TalkDialogView view)
	{
	}

	private void SkipTalk()
	{
	}

	private void CloseTalk()
	{
	}
}
