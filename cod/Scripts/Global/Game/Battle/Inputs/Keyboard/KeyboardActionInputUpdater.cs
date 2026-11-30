using Core.Updater;
using UnityEngine.InputSystem;

namespace Game.Battle.Inputs.Keyboard
{
	public class KeyboardActionInputUpdater : IUpdater
	{
		private readonly InputModel _inputModel;

		private readonly InputAction _action;

		public KeyboardActionInputUpdater(InputModel inputModel, InputAction action)
		{
		}

		public void Update()
		{
		}
	}
}
