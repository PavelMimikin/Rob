using Core.Updater;
using Game.Shared.Models;

namespace Game.Battle.Entities.Player.Talks.Updaters;

internal class KeyboardMouseTalkVariantViewUpdater : IUpdater
{
	private readonly TalkInternalModel _model;

	private readonly GlobalUISoundModel _uiSoundModel;

	private readonly TalkDialogView _view;

	private readonly IUpdater _updaters;

	private (int Selected, int Variants) _data;

	public KeyboardMouseTalkVariantViewUpdater(TalkInternalModel model, GlobalUISoundModel uiSoundModel, TalkDialogView view)
	{
	}

	public void Update()
	{
	}
}
