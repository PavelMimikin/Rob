using System.Collections.Generic;
using Models.Physics.PhysicsBodies;

namespace Models.Models.WorldModel.SafeZoneWorld.Data
{
	public class SafeZoneKnockedDownObstacleData
	{
		public readonly HashSet<PhysicsBodyId> BodyIds;

		public float[] CenterOfMassTransformMatrix;

		public float BoundingBoxLocalPositionX;

		public float BoundingBoxLocalPositionY;

		public float BoundingBoxLocalPositionZ;

		public float BoundingBoxSizeX;

		public float BoundingBoxSizeY;

		public float BoundingBoxSizeZ;
	}
}
