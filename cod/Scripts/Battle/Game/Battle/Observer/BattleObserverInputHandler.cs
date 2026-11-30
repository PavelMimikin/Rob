using System;
using System.Runtime.CompilerServices;
using Core;
using Core.Updater;
using Inputs;

namespace Game.Battle.Observer
{
	public class BattleObserverInputHandler : IInputHandler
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

		public BattleObserverInputHandler(InputActions.ObserverActions inputActions, ObserverInputModel observerModel, CursorLockModel cursorLockModel, IRegisterDisposable registerDisposable)
		{
		}
	}
}
