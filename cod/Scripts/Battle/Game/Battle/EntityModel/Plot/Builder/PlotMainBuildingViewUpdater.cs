using System.Numerics;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Battle.Entities.Plot.Builder;
using Game.Battle.Sounds;
using Game.Global;
using Game.Locations;
using Models.Models.PlotSlot;
using Models.References.Builder;
using Models.References.Plot;
using UnityEngine;
using Utils.MinimapRenderer;

namespace Game.Battle.EntityModel.Plot.Builder
{
	public class PlotMainBuildingViewUpdater : IUpdater
	{
		private readonly PlotSlotModel _plotSlotModel;

		private readonly PlotMainBuildingViewDescriptions _plotMainBuildingViewDescriptions;

		private readonly Vector3 _position;

		private readonly Quaternion _orientation;

		private readonly MapMeshView _mapMeshView;

		private readonly MinimapRenderersModel _minimapRenderersModel;

		private readonly LocationPlotsViewsModel _plotsViewModel;

		private readonly ScopesLoadingModel _scopesLoadingModel;

		private readonly LocationSoundsModel _locationSoundsModel;

		private readonly RenderersCullingRoomsViewModel _renderersCullingRoomsViewModel;

		private IDisposableContent<PlotMainBuildingView> _viewContent;

		private MainBuildingDescription _description;

		private IDisposableContent<Renderer> _mapDispose;

		private Renderer _plotMapRenderer;

		private bool _isContentLoading;

		private bool _needDispose;

		public PlotMainBuildingViewUpdater(BattleModel battleModel, GlobalModel globalModel, PlotSlotModel plotSlotModel, PlotMainBuildingViewDescriptions plotMainBuildingViewDescriptions, PlotSchemeDescription plotSchemeDescription, Vector3 plotPosition, Quaternion plotOrientation, MapMeshView mapMeshView, MinimapRenderersModel minimapRenderersModel, RenderersCullingRoomsViewModel renderersCullingRoomsViewModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void TryAddToMainBuilderLoad(MainBuildingDescription description)
		{
		}

		private void CreateMainBuilder(MainBuildingDescription description)
		{
		}

		private bool IsContentLoaded(MainBuildingDescription description)
		{
			return false;
		}

		private void Dispose()
		{
		}
	}
}
