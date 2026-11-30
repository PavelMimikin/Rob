using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Inputs;

namespace Game.Battle.Entities.Player.Talks
{
	internal class KeyboardMouseTalkDialogInputHandler : IInputHandler
	{
		private readonly TalkInternalModel _model;

		private readonly TalkDialogModel _dialogModel;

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
}
