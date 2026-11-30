using Core.Pool;
using Core.Updater;
using Game.Global.Inventory.Reveal.Models;
using UnityEngine.InputSystem;

namespace Game.Battle.Inventory
{
	public class TakeAllDisableInputUpdater : UpdaterPoolItem, IUpdater
	{
		private BusySlotsModel _busySlots;

		private IRevealContainerModel _revealContainerModel;

		private InputAction _takeAll;

		private bool _isEnabled;

		public TakeAllDisableInputUpdater Init(InputAction takeAll, BusySlotsModel busySlots, IRevealContainerModel revealContainerModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void SetEnabled(bool isEnabled)
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
