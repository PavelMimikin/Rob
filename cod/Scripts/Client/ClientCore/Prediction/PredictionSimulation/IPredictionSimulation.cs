using Models.Models.BattleCharacter;
using Models.Models.Car;
using Models.Models.Helicopter;

namespace ClientCore.Prediction.PredictionSimulation
{
	public interface IPredictionSimulation
	{
		bool IsAnyPredictionEntity(int entityId);

		bool IsPredictionEntity(int entityId);

		bool IsPartialPredictionEntity(int entityId);

		bool IsPhysicsPredictionEntity(int entityId);

		bool ContainsReconciliationVehicles();

		void AddBattleCharacterAsPlayer(BattleCharacterModel model);

		void AddBattleCharacterWithPhysicsPrediction(BattleCharacterModel model);

		void AddCar(CarModel model);

		void AddCarWithPartialPrediction(CarModel model);

		void AddHelicopter(HelicopterModel model);

		void AddHelicopterWithPartialPrediction(HelicopterModel model);

		void Remove(int entityId);

		void Simulate(long tickIndex);
	}
}
