using Models.Models.PhysicsDebug.Data.Common;
using Models.References.Helicopter;

namespace Models.Models.PhysicsDebug.Data.Helicopter
{
	public class PhysicsDebugHelicopterTickData
	{
		public readonly HelicopterDescription Description;

		public readonly PhysicsDebugTimeOffsetData TimeOffsetData;

		public readonly PhysicsDebugDeadReckoningData DeadReckoningData;

		public readonly PhysicsDebugHelicopterWheelTickData[] Wheels;

		public readonly PhysicsDebugHelicopterSubTickData[] SubTicks;

		public PhysicsDebugHelicopterTickData(HelicopterDescription description)
		{
		}

		public void Clear()
		{
		}

		public PhysicsDebugHelicopterTickData Copy()
		{
			return null;
		}
	}
}
