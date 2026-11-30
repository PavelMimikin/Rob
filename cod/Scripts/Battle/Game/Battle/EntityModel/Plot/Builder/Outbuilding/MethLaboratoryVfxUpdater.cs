using Content.Disposable;
using Core;
using Core.Updater;
using Game.Global;
using Models.Models.PlotOutbuildingSlot;
using Models.References.CargoProductionWorkbench;
using UnityEngine;

namespace Game.Battle.EntityModel.Plot.Builder.Outbuilding
{
	internal class MethLaboratoryVfxUpdater : IUpdater
	{
		private readonly PlotOutbuildingSlotModel _slotModel;

		private readonly PlotOutbuildingViewDescriptions _viewDescriptions;

		private readonly Transform _parent;

		private readonly ScopesLoadingModel _scopesLoadingModel;

		private IDisposableContent<ParticleSystem> _content;

		private CargoProductionWorkbenchRecipeDescription _description;

		private bool _isContentLoading;

		private bool _needDispose;

		public MethLaboratoryVfxUpdater(PlotOutbuildingSlotModel slotModel, PlotOutbuildingViewDescriptions viewDescriptions, MethLaboratoryView view, GlobalModel globalModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private bool IsContentLoaded(CargoProductionWorkbenchRecipeDescription description)
		{
			return false;
		}

		private void TryAddToLoad(CargoProductionWorkbenchRecipeDescription description)
		{
		}

		private void Create(CargoProductionWorkbenchRecipeDescription description)
		{
		}

		private void Dispose()
		{
		}
	}
}
