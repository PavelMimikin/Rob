using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Models.KinematicObject;
using Models.Models.PhysicsScene;

namespace Models.Utils.Extensions.Kinematic.KinematicObject
{
	public static class KinematicObjectExtensions
	{
		public static void AwakeNonStaticContacts(KinematicObjectModel kinematicObject, PhysicsSceneModel physicsSceneModel)
		{
		}

		public static bool Warp(KinematicObjectModel kinematicObject, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, PhysicsSceneModel physicsSceneModel)
		{
			return false;
		}

		public static bool Move(KinematicObjectModel kinematicObject, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, PhysicsSceneModel physicsSceneModel, float dt)
		{
			return false;
		}

		public static void WarpColliders(KinematicObjectModel kinematicObject, PhysicsSceneModel physicsSceneModel)
		{
		}
	}
}
