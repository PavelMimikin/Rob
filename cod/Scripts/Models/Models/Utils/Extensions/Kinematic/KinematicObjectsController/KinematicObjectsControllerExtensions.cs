using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Models.DamageZone;
using Models.Models.KinematicObject;
using Models.Models.KinematicObjectsController;
using Models.Models.KinematicObjectsControllerStateChangeCooldownModel;
using Models.Models.KinematicObjectsControllerStateModel;
using Models.Models.PhysicsScene;
using Models.References.KinematicObject;

namespace Models.Utils.Extensions.Kinematic.KinematicObjectsController
{
	public static class KinematicObjectsControllerExtensions
	{
		public static void InstantTransitionToState(KinematicObjectsControllerModel kinematicObjectsController, KinematicObjectMovementStateDescription state, PhysicsSceneModel physicsSceneModel, [MaybeNull] HashSet<int> movedEntities)
		{
		}

		public static void RevertMovementState(long now, KinematicObjectsControllerDescription description, IKinematicObjectsControllerStateModel state, IKinematicObjectsControllerStateChangeCooldownModel stateChangeCooldown, IReadOnlyList<KinematicObjectModel> kinematicObjects, IReadOnlyDictionary<int, DamageZoneModel> kinematicObjectIndexToDamageZone, PhysicsSceneModel physicsSceneModel)
		{
		}

		public static void Move(int entityId, long now, KinematicObjectsControllerDescription description, IReadOnlyList<KinematicObjectModel> kinematicObjects, IReadOnlyDictionary<int, DamageZoneModel> kinematicObjectIndexToDamageZone, KinematicObjectMovementStateDescription state, long stateTransitionEndTs, PhysicsSceneModel physicsSceneModel, [MaybeNull] HashSet<int> movedEntities, float dt)
		{
		}

		public static void ResetDataToDefault(KinematicObjectsControllerModel kinematicObjectsControllerModel)
		{
		}

		private static void AwakeDamageZonesNonStaticContacts(IReadOnlyDictionary<int, DamageZoneModel> kinematicObjectIndexToDamageZone, int kinematicObjectIndex, PhysicsSceneModel physicsSceneModel)
		{
		}

		private static void WarpDamageZone(IReadOnlyDictionary<int, DamageZoneModel> kinematicObjectIndexToDamageZone, int kinematicObjectIndex, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, PhysicsSceneModel physicsSceneModel)
		{
		}
	}
}
