using System.Collections.Generic;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Battle.Entities.Plot.Builder;
using Game.Battle.Sounds;
using Game.Global;
using Game.Locations;
using Models.Models.PlotOutbuildingSlot;
using Models.Models.PlotSlot;
using Models.References.Builder;
using UnityEngine;
using Utils.MinimapRenderer;

namespace Game.Battle.EntityModel.Plot.Builder
{
	public class PlotOutbuildingViewUpdater : IUpdater
	{
		private readonly ScopesLoadingModel _outbuildingsLoadingModel;

		private readonly GlobalModel _globalModel;

		private readonly OutbuildingSlotDescription _slotDescription;

		private readonly PlotOutbuildingSlotModel _slotModel;

		private readonly PlotOutbuildingViewDescriptions _plotOutbuildingViewDescriptions;

		private readonly IRegisterDisposable _registerDisposable;

		private readonly Vector3 _position;

		private readonly Quaternion _orientation;

		private readonly MapMeshView _mapMeshView;

		private readonly MinimapRenderersModel _minimapRenderersModel;

		private readonly LocationPlotsViewsModel _plotsViewModel;

		private readonly PlotSlotModel _plotSlotModel;

		private readonly LocationSoundsModel _locationSoundsModel;

		private readonly RenderersCullingRoomsViewModel _renderersCullingRoomsViewModel;

		private readonly List<IUpdater> _updaters;

		private IDisposableContent<PlotOutbuildingView> _viewContent;

		private OutbuildingDescription _description;

		private IDisposableContent<Renderer> _mapDispose;

		private Renderer _plotMapRenderer;

		private PlotOutbuildingViewDescription _outbuildingViewDescription;

		private IRegisterDisposable _methLaboratoryDispose;

		public PlotOutbuildingViewUpdater(GlobalModel globalModel, OutbuildingSlotDescription slotDescription, PlotOutbuildingSlotModel slotModel, PlotOutbuildingViewDescriptions plotOutbuildingViewDescriptions, IRegisterDisposable registerDisposable, Vector3 position, Quaternion orientation, MapMeshView mapMeshView, MinimapRenderersModel minimapRenderersModel, LocationPlotsViewsModel plotsViewModel, PlotSlotModel plotSlotModel, LocationSoundsModel locationSoundsModel, RenderersCullingRoomsViewModel renderersCullingRoomsViewModel)
		{
		}

		public void Update()
		{
		}

		private void GenerateViews()
		{
		}

		private void Dispose()
		{
		}
	}
}
