using System.Collections.Generic;
using Core;
using Core.Updater;

namespace Game.Battle.Player
{
	public class CharactersInVehiclesModelUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly CharacterInVehiclesModel _charactersInVehiclesModel;

		private readonly List<int> _removeIds;

		public CharactersInVehiclesModelUpdater(IBattleEntitiesModel battleEntitiesModel, CharacterInVehiclesModel charactersInVehiclesModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
