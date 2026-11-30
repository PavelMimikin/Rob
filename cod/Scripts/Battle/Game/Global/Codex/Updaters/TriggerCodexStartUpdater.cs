using System;
using Core.Updater;
using Game.Global.Codex.Models;
using Models.References;

namespace Game.Global.Codex.Updaters
{
	public class TriggerCodexStartUpdater : IUpdater
	{
		private bool _wasTriggered;

		private readonly ClientCodexModel _clientCodexModel;

		private readonly Func<bool> _check;

		private readonly CodexDescription _codexDescription;

		public TriggerCodexStartUpdater(ClientCodexModel clientCodexModel, CodexDescription description, Func<bool> check)
		{
		}

		public void Update()
		{
		}
	}
}
