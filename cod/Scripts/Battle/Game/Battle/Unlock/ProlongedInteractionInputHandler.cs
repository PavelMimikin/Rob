using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Battle.Entities.DeferredOpen;
using Game.Battle.Entities.Player.ProlongedActions;
using Inputs;
using Models.Prediction.BattleInput;

namespace Game.Battle.Unlock
{
	public class ProlongedInteractionInputHandler : IInputHandler
	{
		private readonly BattleInputModel _battleInputModel;

		private readonly ProlongedActionProcessModel _prolongedActionProcessModel;

		private readonly DeferredOpenModel _deferredOpenModel;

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

		public ProlongedInteractionInputHandler(InputActions.BattleActions actions, BattleModel battleModel)
		{
		}

		private void Interrupt()
		{
		}
	}
}
