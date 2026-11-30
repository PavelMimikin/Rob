using ClientCore.Time;
using Core.Updater;
using Models.HitBox.Data;
using Models.Models.BattleCharacter;
using Models.Models.Content;
using Models.Models.HitBoxId;
using Models.Models.HitBoxes;
using Models.Models.VehicleTransform;
using Models.Physics.PhysicsBodies;
using Models.References;
using Models.References.Character;
using Models.Timeline;
using Models.Timeline.Data.Internal;

namespace Game.Battle.HitBoxes
{
	public class HitBoxesUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly ContentCacheModel _contentCache;

		private readonly TimeModel _time;

		private readonly HitBoxesModel _hitBoxesModel;

		private readonly BattleModeDescription _battleMode;

		private const int _battleCharacterStartCapacity = 32;

		private const long _tickPeriod = 50L;

		private BattleCharacterModel[] _battleCharacterModels;

		private long[] _battleCharactersNow;

		private readonly HitBoxCharactersData _hitBoxCharactersData;

		private long _oldSimulatedTickIndex;

		public HitBoxesUpdater(IBattleEntitiesModel battleEntitiesModel, ContentCacheModel contentCache, TimeModel time, HitBoxesModel hitBoxesModel, BattleModeDescription battleMode)
		{
		}

		public void Update()
		{
		}

		private void RebuildHitBoxes(long simulatedTickIndex, float dt)
		{
		}

		private void UpdateHitBoxesInfo(long tickIndex)
		{
		}

		private void ClearHitBoxes(HitBoxesData hitBoxesData, long tickIndex)
		{
		}

		private void UpdatePlayersHitBoxes(HitBoxesData hitBoxesData, SkeletonConfig skeletonDescription, SkeletonHitBoxConfig hitBoxDescription, float dt)
		{
		}

		private void UpdateSkeletons(SkeletonConfig skeletonDescription, int battleCharactersCount, float dt)
		{
		}

		private int GetAllBattleCharacters()
		{
			return 0;
		}

		private int RemoveBattleCharactersWithoutHitBoxAccess(int oldBattleCharactersCount)
		{
			return 0;
		}

		private void UpdateVelocity(BattleCharacterModel model, float dt)
		{
		}

		private void UpdateCharactersHitBoxes(HitBoxesData hitBoxesData, SkeletonConfig skeletonDescription, SkeletonHitBoxConfig hitBoxDescription, int battleCharactersCount)
		{
		}

		private void CalculateHitBoxesInputData(int battleCharactersCount)
		{
		}

		private void UpdateHitBoxIdModel(int battleCharactersCount)
		{
		}

		private int AddPlayerBattleCharacterModel(int oldBattleCharactersCount)
		{
			return 0;
		}

		private int AddOtherBattleCharacterModels(int oldBattleCharactersCount)
		{
			return 0;
		}

		private int AddBattleCharacterModel(BattleCharacterModel battleCharacterModel, long now, int oldBattleCharactersCount)
		{
			return 0;
		}

		private int RemoveBattleCharacterModel(int index, int oldBattleCharactersCount)
		{
			return 0;
		}

		private void UpdateVehiclesHitBoxes(HitBoxesData hitBoxesData)
		{
		}

		private void UpdateVehicleHitBox<T>(HitBoxesData hitBoxesData, PhysicsBodyId bodyId, TransformHitBoxDescription hitBoxDescription, HitBoxIdModel hitBoxIdModel, TimelineSnapshotsData<T> snapshots, TimelineExtrapolationsData<T> extrapolations, TimelineDelegates.Interpolation<T> interpolation, TimelineDelegates.CastToPhysicsBodyData<T> castToPhysicsBodyData, VehicleTransformModel vehicleTransform) where T : struct
		{
		}
	}
}
