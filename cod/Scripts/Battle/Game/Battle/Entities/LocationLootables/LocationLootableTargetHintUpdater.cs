using Core.Pool;
using Core.Updater;
using Game.Battle.TargetHint;
using Game.Targets;
using Models.Models.LootObjectModel;

namespace Game.Battle.Entities.LocationLootables
{
	public class LocationLootableTargetHintUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private ITargetObject _targetObject;

		private TargetHintObjectsModel _targetHintObjectsModel;

		private ILootObjectModel _lootObjectModel;

		private bool _isVisible;

		public LocationLootableTargetHintUpdater Init(ITargetObject targetObject, TargetHintObjectsModel targetHintObjectsModel, ILootObjectModel lootObjectModel)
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

		private void UpdateVisible(bool isVisible)
		{
		}

		void IStoppedUpdater.Update()
		{
		}
	}
}
