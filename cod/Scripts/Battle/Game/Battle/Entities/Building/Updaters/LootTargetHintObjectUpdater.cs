using Core.Pool;
using Core.Updater;
using Framework.Core.Collections;
using Game.Battle.TargetHint;
using Game.Targets;
using Models.Models.AccessEntity;
using Models.Models.LootObjectModel;
using Models.References.Access;
using Models.References.Location;

namespace Game.Battle.Entities.Building.Updaters
{
	public class LootTargetHintObjectUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private TargetHintObjectsModel _targetHintObjectsModel;

		private ILootObjectModel _lootObjectModel;

		private ITargetObject _targetObject;

		private bool _isVisible;

		private ComputedLocationDescription _location;

		private ReadOnly.Dictionary<int, AccessEntityModel> _accessEntities;

		private LocationAccessEntityDescription _accessEntityDescription;

		private IBattleEntitiesModel _battleEntitiesModel;

		public LootTargetHintObjectUpdater Init(ITargetObject targetObject, BattleModel battleModel, ILootObjectModel lootObjectModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private bool GetIsVisible()
		{
			return false;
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
