using System.Collections.Generic;
using Core.Pool;
using Core.Updater;

namespace Game.Global.SettingsDialog
{
	public class NullifyBindingPairInteractableUpdater : UpdaterPoolItem, IUpdater
	{
		private List<InputActionBindingPair> _inputActionBindingPairs;

		public NullifyBindingPairInteractableUpdater Init(List<InputActionBindingPair> inputActionBindingPairs)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
