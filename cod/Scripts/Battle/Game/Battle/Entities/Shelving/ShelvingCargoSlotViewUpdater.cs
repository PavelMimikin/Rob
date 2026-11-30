using Content.Disposable;
using Core;
using Core.Updater;
using Game.Battle.EntityModel.Cargo;
using Game.Global;
using Models.Models.CargoInventorySlot;
using Models.References.Cargo;
using UnityEngine;

namespace Game.Battle.Entities.Shelving
{
	public class ShelvingCargoSlotViewUpdater : IUpdater
	{
		private readonly CargoInventorySlotModel _slot;

		private readonly CargoViewDescriptions _cargoViewDescriptions;

		private readonly Vector3 _localPosition;

		private readonly Quaternion _localRotation;

		private readonly Transform _parent;

		private readonly ScopesLoadingModel _scopesLoadingModel;

		private IDisposableContent<CargoView> _cargoOnShelving;

		private CargoDescription _cargo;

		private CargoViewDescription _cargoViewDescription;

		private bool _isInitialized;

		public ShelvingCargoSlotViewUpdater(ScopesLoadingModel scopesLoadingModel, CargoInventorySlotModel slot, CargoViewDescriptions cargoViewDescriptions, Vector3 localPosition, Quaternion localRotation, Transform parent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void CreateCargo()
		{
		}

		private void ClearCargo()
		{
		}

		private void Dispose()
		{
		}
	}
}
