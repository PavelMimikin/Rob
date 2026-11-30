using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Battle.Emotion.Updaters;
using Game.Battle.Emotion.Views;
using Inputs;

namespace Game.Battle.Emotion.InputHandlers
{
	public class EmotionTouchInputHandler : IInputHandler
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

		public EmotionTouchInputHandler(TouchEmotionDialogView emotionDialogView, EmotionButtonActions emotionButtonActions, SectorInputModel sectorInputModel, int defaultSectorAmount)
		{
		}
	}
}
