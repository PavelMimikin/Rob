using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Battle.Emotion.Updaters;
using Game.Battle.Emotion.Views;
using Inputs;
using UnityEngine.InputSystem;

namespace Game.Battle.Emotion.InputHandlers
{
	public class EmotionKeyboardInputHandler : IInputHandler
	{
		[CompilerGenerated]
		private readonly ValueTuple<InputMask, IUpdater>[] _003CHandlers_003Ek__BackingField;

		public ValueTuple<InputMask, IUpdater>[] Handlers
		{
			[CompilerGenerated]
			get
			{
				return _003CHandlers_003Ek__BackingField;
			}
		}

		public InputHandlerPriority Priority
		{
			get
			{
				return InputHandlerPriority.Common;
			}
		}

		public EmotionKeyboardInputHandler(InputActions.BattleActions inputActionsBattle, KeyboardEmotionDialogView keyboardEmotionDialogView, EmotionButtonActions emotionButtonActions, SectorInputModel sectorInputModel, InputAction[] emotionActions, int defaultSectorAmount)
		{
		}
	}
}
