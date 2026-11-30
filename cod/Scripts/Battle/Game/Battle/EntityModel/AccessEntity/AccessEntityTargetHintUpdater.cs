using Core;
using Core.Updater;
using Framework.Core.Collections;
using Game.Battle.TargetHint;
using Game.Targets;
using Models.Models.AccessEntity;
using Models.Models.LootObjectModel.Static;
using Models.References.Location;

namespace Game.Battle.EntityModel.AccessEntity
{
	public class AccessEntityTargetHintUpdater : IStoppedUpdater
	{
		private readonly ITargetObject _targetObject;

		private readonly AccessEntityModel _accessEntityModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly TargetHintObjectsModel _targetHintObjectsModel;

		private readonly ComputedLocationDescription _location;

		private readonly ReadOnly.Dictionary<int, StaticLootObjectModel> _staticLootObjects;

		private bool _isVisible;

		public AccessEntityTargetHintUpdater(ITargetObject targetObject, AccessEntityModel accessEntityModel, BattleModel battleModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		public void Stop()
		{
		}

		private void UpdateVisible(bool isVisible)
		{
		}
	}
}
