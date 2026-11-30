using System.Collections.Generic;
using Models.Models.PhysicsDebug.Data.BattleCharacter;
using Models.Models.PhysicsDebug.Data.Car;
using Models.Models.PhysicsDebug.Data.Helicopter;
using Models.Models.PhysicsDebug.Data.KinematicObject;

namespace Models.Models.PhysicsDebug.Data
{
	public class PhysicsDebugTickData
	{
		public long TickIndex;

		public readonly Dictionary<int, PhysicsDebugCarTickData> Cars;

		public readonly Dictionary<int, PhysicsDebugHelicopterTickData> Helicopters;

		public readonly Dictionary<int, PhysicsDebugBattleCharacterTickData> BattleCharacters;

		public readonly Dictionary<int, PhysicsDebugKinematicObjectsControllerTickData> KinematicObjectsControllers;

		public void Clear()
		{
		}

		public PhysicsDebugTickData Copy()
		{
			return null;
		}
	}
}
