using System.Numerics;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Battle.Entities.Plot.Builder;
using Game.Global;
using Game.Locations;
using Models.Models.PlotSlot;
using Models.References.Builder;
using Models.References.Plot;
using UnityEngine;
using Utils.MinimapRenderer;

namespace Game.Battle.EntityModel.Plot.Builder
{
	public class PlotCompoundWallViewUpdater : IUpdater
	{
		private readonly PlotSlotModel _plotSlotModel;

		private readonly PlotCompoundWallViewDescriptions _plotCompoundWallViewDescriptions;

		private readonly Vector3 _position;

		private readonly Quaternion _orientation;

		private readonly MapMeshView _mapMeshView;

		private readonly MinimapRenderersModel _minimapRenderersModel;

		private readonly LocationPlotsViewsModel _plotsViewModel;

		private readonly ScopesLoadingModel _scopesLoadingModel;

		private IDisposableContent<PlotCompoundWallView> _viewDisposableContent;

		private IDisposableContent<Renderer> _mapDisposableContent;

		private CompoundWallDescription _description;

		private Renderer _plotMapRenderer;

		private bool _isContentLoading;

		public PlotCompoundWallViewUpdater(BattleModel battleModel, GlobalModel globalModel, PlotSlotModel plotSlotModel, PlotCompoundWallViewDescriptions plotCompoundWallViewDescriptions, PlotSchemeDescription plotSchemeDescription, Vector3 plotPosition, Quaternion plotOrientation, MapMeshView mapMeshView, MinimapRenderersModel minimapRenderersModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private bool IsContentLoaded(CompoundWallDescription description)
		{
			return false;
		}

		private void TryAddToCompoundWallLoad(CompoundWallDescription description)
		{
		}

		private void CreatePlotCompoundWall(CompoundWallDescription description)
		{
		}

		private void Dispose()
		{
		}
	}
}
