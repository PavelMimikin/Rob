using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Battle.EntityModel.Cargo;
using Game.Battle.EntityModel.CargoExchanger;
using Game.Global;
using Models.Models.CargoExchanger;
using Models.References.Cargo;

namespace Game.Battle.Entities.CargoExchanger.Updaters
{
	public class CargoVisualAmountUpdater : IUpdater
	{
		private readonly CargoExchangerModel _cargoExchangerModel;

		private readonly CargoExchangerView _cargoExchangerView;

		private readonly CargoViewDescriptions _cargoViewDescriptions;

		private readonly ScopesLoadingModel _scopesLoadingModel;

		private readonly HashSet<int> _cargosToLoad;

		[TupleElementNames(new string[] { "cargoDescription", "disposableCargo" })]
		private readonly List<ValueTuple<CargoDescription, IDisposableContent<CargoView>>> _indexedCargoDescriptions;

		private int _cargoAmount;

		public CargoVisualAmountUpdater(CargoExchangerModel cargoExchangerModel, ScopesLoadingModel scopesLoadingModel, CargoViewDescriptions cargoViewDescriptions, CargoExchangerView cargoExchangerView, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void Dispose()
		{
		}
	}
}
