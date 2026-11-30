using System;
using Core.Updater;
using UnityEngine.InputSystem;

namespace Game.Global
{
	public class PerformedActionInputUpdater : IUpdater
	{
		private readonly Action _action;

		private readonly InputAction _input;

		public PerformedActionInputUpdater(Action action, InputAction input)
		{
		}

		public void Update()
		{
		}
	}
}
