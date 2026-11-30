using Content.Disposable;
using Core;
using Core.Updater;
using Game.Battle.EntityModel.Plot;
using Game.Common;
using Game.Global;
using Game.Locations;
using Game.Targets;
using Models.Models.ArchitectTable;
using Models.Models.PlotSlot;
using UnityEngine;
using Utils.MinimapRenderer;

namespace Game.Battle.Entities.Plot.Builder
{
	public class ArchitectTableUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly PlotEntityModel _plotEntityModel;

		private readonly PlotSlotModel _plotSlotModel;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly ITargetSubsystem _targetSubsystem;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private readonly IRegisterDisposable _registerDisposable;

		private readonly ArchitectTableModel _architectTableModel;

		private readonly ScopesLoadingModel _scopesLoadingModel;

		private readonly PlotSchemeViewDescription _plotSchemeViewDescription;

		private readonly MinimapRenderersModel _minimapRenderersModel;

		private PlotView _plotView;

		private Renderer _plotMapRenderer;

		private IDisposableContent<PlotView> _plotContent;

		private IDisposableContent<Renderer> _plotMapContent;

		private bool _isSet;

		private bool _isContentLoading;

		public ArchitectTableUpdater(GlobalModel globalModel, BattleModel battleModel, PlotEntityModel plotEntityModel, PlotSlotModel plotSlotModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, LocationScreenViewModel locationScreenViewModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void TryAddToArchitectTableLoad()
		{
		}

		private bool IsContentLoaded()
		{
			return false;
		}

		private void Create()
		{
		}

		private void ShowView()
		{
		}

		private void Dispose()
		{
		}
	}
}
