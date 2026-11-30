using System;
using Core.Updater;
using UnityEngine.InputSystem;

namespace Game.Global
{
	public class ActionReleasedInputUpdater : IUpdater
	{
		private readonly Action _action;

		private readonly InputAction _input;

		public ActionReleasedInputUpdater(Action action, InputAction input)
		{
		}

		public void Update()
		{
		}
	}
}
