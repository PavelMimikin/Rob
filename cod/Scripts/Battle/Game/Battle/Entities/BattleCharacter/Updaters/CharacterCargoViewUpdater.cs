using Content;
using Content.Disposable;
using Core;
using Game.Battle.EntityModel.Cargo;
using Game.Global;
using Models.Models.CharacterCargo;
using Models.References.Cargo;
using UnityEngine;
using Utils.LightProbesManager;

namespace Game.Battle.Entities.BattleCharacter.Updaters
{
	public class CharacterCargoViewUpdater : LODUpdater
	{
		private readonly CharacterCargoModel _cargoModel;

		private readonly Transform _parentRight;

		private readonly Transform _parentLeft;

		private readonly CargoViewDescriptions _cargoViewDescriptions;

		private readonly CompositeSharedMaterialsProvider _materialsProvider;

		private readonly ScopesLoadingModel _scopesLoadingModel;

		private CargoDescription _oldCargo;

		private IDisposableContent<CargoHandView> _viewRight;

		private IDisposableContent<CargoHandView> _viewLeft;

		private CargoViewDescription _cargoViewDescription;

		private bool _isInitialized;

		public CharacterCargoViewUpdater(CharacterCargoModel cargoModel, Transform parentRight, Transform parentLeft, IRegisterDisposable registerDisposable, ScopesLoadingModel scopesLoadingModel, CargoViewDescriptions cargoViewDescriptions, CompositeSharedMaterialsProvider materialsProvider)
		{
		}

		protected override void InnerUpdate()
		{
		}

		private void CreateCargo()
		{
		}

		private void SetupCargoView(ref IDisposableContent<CargoHandView> cargo, Transform parent, IComponentInstantiateContent<CargoHandView> template)
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}

		private void Dispose()
		{
		}

		private void DisposeCargoView(ref IDisposableContent<CargoHandView> cargoView)
		{
		}
	}
}
