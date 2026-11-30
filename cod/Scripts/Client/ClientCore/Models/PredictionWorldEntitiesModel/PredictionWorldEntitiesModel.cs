using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.Car;
using Models.Models.Helicopter;
using Models.Models.WorldEntitiesSet;

namespace ClientCore.Models.PredictionWorldEntitiesModel
{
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

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, BattleCharacterModel> _003CBattleCharacters_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, BattleCharacterModel> _003CPhysicsPredictionBattleCharacters_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, CarModel> _003CCars_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, CarModel> _003CPartialPredictionCars_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, HelicopterModel> _003CHelicopters_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, HelicopterModel> _003CPartialPredictionHelicopters_003Ek__BackingField;

		public ReadOnly.Dictionary<int, BattleCharacterModel> BattleCharacters
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleCharacters_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, BattleCharacterModel> PhysicsPredictionBattleCharacters
		{
			[CompilerGenerated]
			get
			{
				return _003CPhysicsPredictionBattleCharacters_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, CarModel> Cars
		{
			[CompilerGenerated]
			get
			{
				return _003CCars_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, CarModel> PartialPredictionCars
		{
			[CompilerGenerated]
			get
			{
				return _003CPartialPredictionCars_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, HelicopterModel> Helicopters
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopters_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, HelicopterModel> PartialPredictionHelicopters
		{
			[CompilerGenerated]
			get
			{
				return _003CPartialPredictionHelicopters_003Ek__BackingField;
			}
		}

		public IWorldEntitiesSetModel AnyPredictionEntities
		{
			get
			{
				return null;
			}
		}

		public IWorldEntitiesSetModel PredictionEntities
		{
			get
			{
				return null;
			}
		}

		public IWorldEntitiesSetModel PartialPredictionEntities
		{
			get
			{
				return null;
			}
		}

		public IWorldEntitiesSetModel PhysicsPredictionEntities
		{
			get
			{
				return null;
			}
		}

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
}
