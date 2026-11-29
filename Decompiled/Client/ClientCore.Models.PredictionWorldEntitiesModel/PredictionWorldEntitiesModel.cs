using System.Collections.Generic;
using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.Car;
using Models.Models.Helicopter;
using Models.Models.WorldEntitiesSet;

namespace ClientCore.Models.PredictionWorldEntitiesModel;

public class PredictionWorldEntitiesModel : IPredictionWorldEntitiesModel
{
	private readonly Dictionary<int, BattleCharacterModel> _battleCharacters;

	private readonly Dictionary<int, BattleCharacterModel> _physicsPredictionBattleCharacters;

	private readonly Dictionary<int, CarModel> _cars;

	private readonly Dictionary<int, CarModel> _partialPredictionCars;

	private readonly Dictionary<int, HelicopterModel> _helicopters;

	private readonly Dictionary<int, HelicopterModel> _partialPredictionHelicopters;

	private readonly WorldEntitiesSetModel _anyPredictionEntities;

	private readonly WorldEntitiesSetModel _predictionEntities;

	private readonly WorldEntitiesSetModel _partialPredictionEntities;

	private readonly WorldEntitiesSetModel _physicsPredictionEntities;

	public ReadOnly.Dictionary<int, BattleCharacterModel> BattleCharacters { get; }

	public ReadOnly.Dictionary<int, BattleCharacterModel> PhysicsPredictionBattleCharacters { get; }

	public ReadOnly.Dictionary<int, CarModel> Cars { get; }

	public ReadOnly.Dictionary<int, CarModel> PartialPredictionCars { get; }

	public ReadOnly.Dictionary<int, HelicopterModel> Helicopters { get; }

	public ReadOnly.Dictionary<int, HelicopterModel> PartialPredictionHelicopters { get; }

	public IWorldEntitiesSetModel AnyPredictionEntities => null;

	public IWorldEntitiesSetModel PredictionEntities => null;

	public IWorldEntitiesSetModel PartialPredictionEntities => null;

	public IWorldEntitiesSetModel PhysicsPredictionEntities => null;

	public void AddBattleCharacter(int id, BattleCharacterModel model)
	{
	}

	public void RemoveBattleCharacter(int id)
	{
	}

	public void AddPhysicsPredictionBattleCharacter(int id, BattleCharacterModel model)
	{
	}

	public void RemovePhysicsPredictionBattleCharacter(int id)
	{
	}

	public void AddCar(int id, CarModel model)
	{
	}

	public void RemoveCar(int id)
	{
	}

	public void AddPartialPredictionCar(int id, CarModel model)
	{
	}

	public void RemovePartialPredictionCar(int id)
	{
	}

	public void AddHelicopter(int id, HelicopterModel model)
	{
	}

	public void RemoveHelicopter(int id)
	{
	}

	public void AddPartialPredictionHelicopter(int id, HelicopterModel model)
	{
	}

	public void RemovePartialPredictionHelicopter(int id)
	{
	}
}
