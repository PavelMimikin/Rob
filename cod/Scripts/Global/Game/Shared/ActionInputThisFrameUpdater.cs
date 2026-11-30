using System;
using Core.Updater;
using UnityEngine.InputSystem;

namespace Game.Shared
{
	public class ActionInputThisFrameUpdater : IUpdater
	{
		private readonly Action _action;

		private readonly InputAction _input;

		public ActionInputThisFrameUpdater(Action action, InputAction input)
		{
		}

		public void Update()
		{
		}
	}
}
