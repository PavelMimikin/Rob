using System.Numerics;
using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Building.Views;
using Models.Models.LootObjectModel;

namespace Game.Battle.Entities.Building.Updaters
{
	public class LootObjectViewTakeUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private LootObjectView _view;

		private ILootObjectModel _lootObjectModel;

		private bool _isTaken;

		public LootObjectViewTakeUpdater Init(LootObjectView view, ILootObjectModel lootObjectModel, Vector3 lootObjectPosition, Quaternion lootObjectOrientation)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		public void Stop()
		{
		}

		void IStoppedUpdater.Update()
		{
		}
	}
}
