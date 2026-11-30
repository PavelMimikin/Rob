using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Inputs;

namespace Game.Battle.Entities.Player.Talks
{
	internal class TouchTalkDialogInputHandler : IInputHandler
	{
		private readonly TalkInternalModel _model;

		private readonly TalkDialogView _view;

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

		public TouchTalkDialogInputHandler(TalkInternalModel model, TalkDialogModel dialogModel, BattleModel battleModel, TalkDialogView view)
		{
		}

		private void SkipTalk()
		{
		}
	}
}
