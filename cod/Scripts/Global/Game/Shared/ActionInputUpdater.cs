using System;
using Core.Updater;
using UnityEngine.InputSystem;

namespace Game.Shared
{
	public class ActionInputUpdater : IUpdater
	{
		private readonly Action _action;

		private readonly InputAction _input;

		public ActionInputUpdater(Action action, InputAction input)
		{
		}

		public void Update()
		{
		}
	}
}
