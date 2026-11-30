using System.Collections.Generic;
using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Grenade.Models;
using Game.Battle.EntityModel;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Models.Models.CharacterSlotsModel;
using Models.Models.Grenade;
using Models.Models.GrenadeOwner;
using Models.Timeline.Data.Entity;
using Models.Timeline.Data.Internal;
using UnityEngine;

namespace Game.Battle.Entities.Grenade.Updaters
{
	public class GrenadeSynchronizePositionWithOwnerModelUpdater : UpdaterPoolItem, IUpdater
	{
		private GrenadeDrawTsModel _grenadeTsModel;

		private GrenadeSynchronizePositionWithOwnerModel _synchronizePosition;

		private IReadOnlyDictionary<int, BattleCharacterEntityView> _characterViews;

		private GrenadeViewDescriptions _grenadeViewDescriptions;

		private TimelineSnapshotsData<GrenadeTimelineData> _snapshots;

		private GrenadeOwnerModel _grenadeOwner;

		private IBattleEntitiesModel _battleEntitiesModel;

		private ICharacterSlotsModel _characterSlotsModel;

		private bool _isStarted;

		public GrenadeSynchronizePositionWithOwnerModelUpdater Init(GrenadeModel grenade, GrenadeClientModel client, IReadOnlyDictionary<int, BattleCharacterEntityView> characterViews, GrenadeViewDescriptions grenadeViewDescriptions, IBattleEntitiesModel battleEntitiesModel, ICharacterSlotsModel characterSlotsModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private bool IsCollisionHappened(long now, long syncEndTs, out long collisionTs)
		{
			collisionTs = default(long);
			return false;
		}

		private bool TryGetGrenadeOwnerWeaponParentPosition(long publicId, out Vector3 position)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			position = default(Vector3);
			return false;
		}

		private bool IsCharacterInVehicle(IEntityModel entityModel)
		{
			return false;
		}

		void IUpdater.Update()
		{
		}
	}
}
