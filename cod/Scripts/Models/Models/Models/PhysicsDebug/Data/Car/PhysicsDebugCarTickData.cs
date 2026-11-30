using Models.Models.PhysicsDebug.Data.Common;
using Models.References.Car;

namespace Models.Models.PhysicsDebug.Data.Car
{
	public class PhysicsDebugCarTickData
	{
		public readonly CarDescription Description;

		public readonly PhysicsDebugTimeOffsetData TimeOffsetData;

		public readonly PhysicsDebugDeadReckoningData DeadReckoningData;

		public readonly PhysicsDebugCarWheelTickData[] Wheels;

		public readonly PhysicsDebugCarSubTickData[] SubTicks;

		public PhysicsDebugCarTickData(CarDescription description)
		{
		}

		public void Clear()
		{
		}

		public PhysicsDebugCarTickData Copy()
		{
			return null;
		}
	}
}
