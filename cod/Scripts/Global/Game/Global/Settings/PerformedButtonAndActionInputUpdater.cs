using System;
using Core.Updater;
using UI;
using UnityEngine.InputSystem;

namespace Game.Global.Settings
{
	public class PerformedButtonAndActionInputUpdater : IUpdater
	{
		private readonly Action _action;

		private readonly HoldPointerButtonView _pointerButtonView;

		private readonly InputAction _closeAction;

		public PerformedButtonAndActionInputUpdater(Action action, HoldPointerButtonView pointerButtonView, InputAction closeAction)
		{
		}

		public void Update()
		{
		}
	}
}
