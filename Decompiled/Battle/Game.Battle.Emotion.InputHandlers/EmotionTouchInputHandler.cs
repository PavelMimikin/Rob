using Core.Updater;
using Game.Battle.Emotion.Updaters;
using Game.Battle.Emotion.Views;
using Inputs;

namespace Game.Battle.Emotion.InputHandlers;

public class EmotionTouchInputHandler : IInputHandler
{
	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public EmotionTouchInputHandler(TouchEmotionDialogView emotionDialogView, EmotionButtonActions emotionButtonActions, SectorInputModel sectorInputModel, int defaultSectorAmount)
	{
	}
}
