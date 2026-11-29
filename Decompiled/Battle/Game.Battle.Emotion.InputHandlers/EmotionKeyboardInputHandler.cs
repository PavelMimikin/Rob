using Core.Updater;
using Game.Battle.Emotion.Updaters;
using Game.Battle.Emotion.Views;
using Inputs;
using UnityEngine.InputSystem;

namespace Game.Battle.Emotion.InputHandlers;

public class EmotionKeyboardInputHandler : IInputHandler
{
	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public EmotionKeyboardInputHandler(InputActions.BattleActions inputActionsBattle, KeyboardEmotionDialogView keyboardEmotionDialogView, EmotionButtonActions emotionButtonActions, SectorInputModel sectorInputModel, InputAction[] emotionActions, int defaultSectorAmount)
	{
	}
}
