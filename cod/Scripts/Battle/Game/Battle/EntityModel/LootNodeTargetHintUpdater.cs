using Core.Pool;
using Core.Updater;
using Game.Battle.TargetHint;
using Game.Targets;
using Models.Models.LootNode;

namespace Game.Battle.EntityModel
{
	public class LootNodeTargetHintUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private ITargetObject _targetObject;

		private TargetHintObjectsModel _targetHintObjectsModel;

		private LootNodeModel _lootNodeModel;

		private bool _isVisible;

		public LootNodeTargetHintUpdater Init(ITargetObject targetObject, TargetHintObjectsModel targetHintObjectsModel, LootNodeModel lootNodeModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateVisible(bool isVisible)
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
