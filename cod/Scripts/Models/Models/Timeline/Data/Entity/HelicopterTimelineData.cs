using System.Numerics;
using Models.References.Vehicle.Water;

namespace Models.Timeline.Data.Entity
{
	public struct HelicopterTimelineData
	{
		public bool BodyTouchAnyBeforeSubTick;

		public Vector3 CenterOfMassPosition;

		public Quaternion CenterOfMassOrientation;

		public Vector3 LinearVelocity;

		public Vector3 AngularVelocity;

		public float FLSpringLength;

		public float FRSpringLength;

		public float BLSpringLength;

		public float BRSpringLength;

		public bool EngineActive;

		public long EngineStateChangeOverTs;

		public float ThrustInput;

		public VehicleWaterStateDescription WaterState;

		public int SleepCounter;
	}
}
