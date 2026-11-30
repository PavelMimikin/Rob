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
	public interface IPhysicsDebugModel
	{
		PhysicsDebugCarTickData GetCarTickData(int entityId);

		PhysicsDebugCarSubTickData GetCarSubTickData(int entityId);

		void AddCar(int entityId, CarDescription description);

		PhysicsDebugHelicopterTickData GetHelicopterTickData(int entityId);

		PhysicsDebugHelicopterSubTickData GetHelicopterSubTickData(int entityId);

		void AddHelicopter(int entityId, HelicopterDescription description);

		PhysicsDebugBattleCharacterTickData GetBattleCharacterTickData(int entityId);

		PhysicsDebugBattleCharacterSubTickData GetBattleCharacterSubTickData(int entityId);

		void AddBattleCharacter(int entityId, BattleCharacterConfig config);

		PhysicsDebugKinematicObjectsControllerTickData GetKinematicObjectsControllerTickData(int entityId);

		PhysicsDebugKinematicObjectsControllerSubTickData GetKinematicObjectsControllerSubTickData(int entityId);

		void AddKinematicObjectsController(int entityId);

		void Clear();

		void StartNewTick(long tickIndex);

		void StartNewSubTick();

		PhysicsDebugTickData GetTickData();
	}
}
