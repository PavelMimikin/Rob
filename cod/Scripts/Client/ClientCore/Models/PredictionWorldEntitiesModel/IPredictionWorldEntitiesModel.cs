using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.Car;
using Models.Models.Helicopter;
using Models.Models.WorldEntitiesSet;

namespace ClientCore.Models.PredictionWorldEntitiesModel
{
	public interface IPredictionWorldEntitiesModel
	{
		ReadOnly.Dictionary<int, BattleCharacterModel> BattleCharacters { get; }

		ReadOnly.Dictionary<int, BattleCharacterModel> PhysicsPredictionBattleCharacters { get; }

		ReadOnly.Dictionary<int, CarModel> Cars { get; }

		ReadOnly.Dictionary<int, CarModel> PartialPredictionCars { get; }

		ReadOnly.Dictionary<int, HelicopterModel> Helicopters { get; }

		ReadOnly.Dictionary<int, HelicopterModel> PartialPredictionHelicopters { get; }

		IWorldEntitiesSetModel AnyPredictionEntities { get; }

		IWorldEntitiesSetModel PredictionEntities { get; }

		IWorldEntitiesSetModel PartialPredictionEntities { get; }

		IWorldEntitiesSetModel PhysicsPredictionEntities { get; }

		void AddBattleCharacter(int id, BattleCharacterModel model);

		void RemoveBattleCharacter(int id);

		void AddPhysicsPredictionBattleCharacter(int id, BattleCharacterModel model);

		void RemovePhysicsPredictionBattleCharacter(int id);

		void AddCar(int id, CarModel model);

		void RemoveCar(int id);

		void AddPartialPredictionCar(int id, CarModel model);

		void RemovePartialPredictionCar(int id);

		void AddHelicopter(int id, HelicopterModel model);

		void RemoveHelicopter(int id);

		void AddPartialPredictionHelicopter(int id, HelicopterModel model);

		void RemovePartialPredictionHelicopter(int id);
	}
}
