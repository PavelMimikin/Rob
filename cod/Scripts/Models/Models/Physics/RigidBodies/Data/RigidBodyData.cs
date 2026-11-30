using System.Numerics;
using Models.Physics.Types;

namespace Models.Physics.RigidBodies.Data
{
	public struct RigidBodyData
	{
		public int Type;

		public bool Enabled;

		public int SleepCounter;

		public int SpatialStructId;

		public int SolverId;

		public int ChangedGroupId;

		public int IslandSourcesGroupId;

		public int AwakeGroupId;

		public int TerrainGroupId;

		public int ConstraintPointersId;

		public ShapeType ShapeType;

		public int ShapeId;

		public Vector3 Position;

		public Quaternion Orientation;

		public float InvMass;

		public Vector3 LocalInvInertiaTensorCol0;

		public Vector3 LocalInvInertiaTensorCol1;

		public Vector3 LocalInvInertiaTensorCol2;

		public Vector3 LinearVelocity;

		public Vector3 AngularVelocity;

		public Vector3 LinearVelocityCorrection;

		public Vector3 AngularVelocityCorrection;

		public bool ContainsWorldInvInertiaTensor;

		public Vector3 WorldInvInertiaTensorCol0;

		public Vector3 WorldInvInertiaTensorCol1;

		public Vector3 WorldInvInertiaTensorCol2;
	}
}
