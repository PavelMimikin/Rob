using Core.Updater;
using Game.Battle.Cars.Parking;
using UnityEngine.InputSystem;

namespace Game.Battle
{
	public class ScrollInputUpdater : IUpdater
	{
		private readonly SelectedScrollModel _scroll;

		private readonly InputAction _lootNext;

		private readonly InputAction _lootPrev;

		public ScrollInputUpdater(SelectedScrollModel scroll, InputAction lootNext, InputAction lootPrev)
		{
		}

		public void Update()
		{
		}
	}
}
