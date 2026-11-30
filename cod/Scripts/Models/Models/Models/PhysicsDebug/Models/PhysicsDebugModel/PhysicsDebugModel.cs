using Models.Models.PhysicsDebug.Data;
using Models.Models.PhysicsDebug.Data.BattleCharacter;
using Models.Models.PhysicsDebug.Data.Car;
using Models.Models.PhysicsDebug.Data.Helicopter;
using Models.Models.PhysicsDebug.Data.KinematicObject;
using Models.References.Car;
using Models.References.Character;
using Models.References.Helicopter;

namespace Models.Models.PhysicsDebug.Models.PhysicsDebugModel
{
	public class PhysicsDebugModel : IPhysicsDebugModel
	{
		private readonly PhysicsDebugTickData _data;

		private int _subTickIndex;

		public PhysicsDebugCarTickData GetCarTickData(int entityId)
		{
			return null;
		}

		public PhysicsDebugCarSubTickData GetCarSubTickData(int entityId)
		{
			return null;
		}

		public void AddCar(int entityId, CarDescription description)
		{
		}

		public PhysicsDebugHelicopterTickData GetHelicopterTickData(int entityId)
		{
			return null;
		}

		public PhysicsDebugHelicopterSubTickData GetHelicopterSubTickData(int entityId)
		{
			return null;
		}

		public void AddHelicopter(int entityId, HelicopterDescription description)
		{
		}

		public PhysicsDebugBattleCharacterTickData GetBattleCharacterTickData(int entityId)
		{
			return null;
		}

		public PhysicsDebugBattleCharacterSubTickData GetBattleCharacterSubTickData(int entityId)
		{
			return null;
		}

		public void AddBattleCharacter(int entityId, BattleCharacterConfig config)
		{
		}

		public PhysicsDebugKinematicObjectsControllerTickData GetKinematicObjectsControllerTickData(int entityId)
		{
			return null;
		}

		public PhysicsDebugKinematicObjectsControllerSubTickData GetKinematicObjectsControllerSubTickData(int entityId)
		{
			return null;
		}

		public void AddKinematicObjectsController(int entityId)
		{
		}

		public void Clear()
		{
		}

		public void StartNewTick(long tickIndex)
		{
		}

		public void StartNewSubTick()
		{
		}

		public PhysicsDebugTickData GetTickData()
		{
			return null;
		}
	}
}
