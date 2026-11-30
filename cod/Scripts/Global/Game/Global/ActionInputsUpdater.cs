using System;
using Core.Updater;
using UnityEngine.InputSystem;

namespace Game.Global
{
	public class ActionInputsUpdater : IUpdater
	{
		private readonly Action<int> _action;

		private readonly InputAction[] _inputs;

		public ActionInputsUpdater(Action<int> action, InputAction[] inputs)
		{
		}

		public void Update()
		{
		}
	}
}
