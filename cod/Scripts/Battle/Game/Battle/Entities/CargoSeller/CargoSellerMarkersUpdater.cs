using Core;
using Core.Updater;
using Game.Battle.EntityModel.CargoSeller;
using Game.Battle.Markers.Markers3D.Models;
using Models.References.CargoSeller;

namespace Game.Battle.Entities.CargoSeller
{
	public class CargoSellerMarkersUpdater : IUpdater
	{
		private readonly Marker3DIconModel _marker3DModel;

		private readonly CargoSellerView _cargoSellerView;

		public CargoSellerMarkersUpdater(BattleModel battleModel, LocationCargoSellerDescription locationCargoSellerDescription, CargoSellerView cargoSellerView, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
