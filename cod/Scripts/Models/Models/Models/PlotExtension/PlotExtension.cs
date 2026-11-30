using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Core.Collections;
using Models.MathUtils;
using Models.Models.BattleCharacter;
using Models.Models.EntityGrid;
using Models.Models.IPartyMemberAccessModel;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.Plot;
using Models.Models.Raycast;
using Models.Models.RegularGrids;
using Models.Models.SettlementHelperModel;
using Models.Models.Vehicle;
using Models.Models.WorldEntities;
using Models.Models.WorldModel.TeleportWorld;
using Models.Physics.PhysicsBodies;
using Models.Physics.Scene;
using Models.References;
using Models.References.Colliders;
using Models.References.Location;
using Models.RegularGrid;
using Models.Utils.RealmAssetsValues;

namespace Models.Models.PlotExtension
{
	public static class PlotExtension
	{
		private static readonly List<PhysicsBodyId> _bodyIds;

		private static readonly List<int> _characters;

		private static readonly List<int> _vehicles;

		private static readonly List<int> _gridSearchResult;

		private static readonly float _searchGroundHeight;

		private static readonly float _searchGroundRaycastLength;

		public static void TeleportCharactersAndVehiclesOut(AABB aabb, IReadOnlyList<OBB> obbs, IReadOnlyList<OrientedPoint> characterTeleportOutPoints, IReadOnlyList<OrientedPoint> vehicleTeleportOutPoints, WorldEntitiesModel worldEntitiesModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, RaycastModel raycastModel, PhysicsBodyId ignoreBodyId)
		{
		}

		public static void TeleportCharactersAndVehiclesOut(AABB aabb, IReadOnlyList<OBB> obbs, Vector3 characterTeleportOutPosition, IReadOnlyList<OrientedPoint> vehicleTeleportOutPoints, WorldEntitiesModel worldEntitiesModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, RaycastModel raycastModel, PhysicsBodyId ignoreBodyId)
		{
		}

		private static void FindEntitiesToTeleportOut(AABB aabb, IReadOnlyList<OBB> obbs, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> bodyIds, List<int> characters, List<int> vehicles)
		{
		}

		private static void TeleportVehiclesOut(IReadOnlyList<OrientedPoint> points, WorldEntitiesModel worldEntitiesModel, RaycastModel raycastModel, PhysicsData physicsData, List<int> vehicles)
		{
		}

		private static void TeleportCharactersOut(IReadOnlyList<OrientedPoint> points, WorldEntitiesModel worldEntitiesModel, RaycastModel raycastModel, PhysicsData physicsData, List<int> characters)
		{
		}

		private static void TeleportCharactersOut(Vector3 position, WorldEntitiesModel worldEntitiesModel, RaycastModel raycastModel, PhysicsData physicsData, List<int> characters)
		{
		}

		private static Vector3 GetTeleportPosition(RaycastModel raycastModel, PhysicsData physicsData, Vector3 position)
		{
			return default(Vector3);
		}

		public static bool IsVehicleInObbs(IReadOnlyList<OBB> obbs, VehicleModel vehicleModel)
		{
			return false;
		}

		public static BoxColliderDescription CreateBlockingCollider(IReadOnlyList<OBB> obbs)
		{
			return default(BoxColliderDescription);
		}

		public static BoxColliderDescription[] CreateBlockingColliders(IReadOnlyList<OBB> obbs)
		{
			return null;
		}

		private static BoxColliderDescription CreateBlockingCollider([In][IsReadOnly] ref OBB obb)
		{
			return default(BoxColliderDescription);
		}

		public static void TeleportLootsOut(AABB aabb, IReadOnlyList<OBB> obbs, IReadOnlyList<Vector3> teleportOutPoints, IRegularGrids grids, WorldEntitiesModel worldEntitiesModel, ReadOnly.Dictionary<int, EntityGridModel> entityGridModels, TeleportWorldModel teleportWorldModel, long now)
		{
		}

		public static bool IsCharacterInsideEnemyBase(BattleCharacterModel model, BattleModeDescription battleMode, WorldEntitiesModel worldEntitiesModel, IRegularGrids regularGrids, ISettlementHelperModel settlementHelperModel, global::Models.Models.IPartyMemberAccessModel.IPartyMemberAccessModel partyMemberAccessModel)
		{
			return false;
		}

		public static bool TryGetPlotByCharacterPosition(BattleCharacterModel battleCharacter, WorldEntitiesModel worldEntitiesModel, IRegularGrids grids, out PlotModel resultPlotModel)
		{
			resultPlotModel = null;
			return false;
		}

		public static bool IsEnemyOwnedPlot(int characterId, PlotModel plotModel, ISettlementHelperModel settlementHelperModel, global::Models.Models.IPartyMemberAccessModel.IPartyMemberAccessModel partyMemberAccessModel)
		{
			return false;
		}

		private static Vector3 GetLootTeleportOutPosition(int pointIndex, IReadOnlyList<Vector3> teleportOutPoints)
		{
			return default(Vector3);
		}

		private static void UpdateLootEntityGrid(int id, Vector3 position, IRegularGrid grid, ReadOnly.Dictionary<int, EntityGridModel> entityGridModels)
		{
		}

		public static void CalculateAssetsValues(RealmAssetsValuesCounter counter, PlotModel plotModel, WorldEntitiesModel worldEntitiesModel)
		{
		}

		public static OrientedPoint GetRentCarSpawnPoint(PlotModel plotModel)
		{
			return null;
		}

		public static OrientedPoint GetDefaultSpawnPoint(PlotModel plotModel)
		{
			return null;
		}

		public static OrientedPoint GetDefaultRespawnPoint(PlotModel plotModel)
		{
			return null;
		}

		public static bool CanEvict(int characterId, PlotModel plotModel, ISettlementHelperModel settlementHelperModel, global::Models.Models.IPartyMemberAccessModel.IPartyMemberAccessModel partyMemberAccessModel)
		{
			return false;
		}

		public static bool IsPlotBuildingsEmptyOrRaided(PlotModel plotModel)
		{
			return false;
		}
	}
}
