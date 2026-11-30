using System.Collections.Generic;
using System.Numerics;
using Core;
using Core.Updater;
using Game.Battle.EntityModel.Plot;
using Game.Global;
using Game.Global.Settings;
using Models.Models.LocationPlotSpots;
using Models.Models.Settlement;
using Models.References.Location;
using Utils.Geometry;
using Utils.Grass.Scripts;
using Utils.Grass.Scripts.Editor;
using Utils.SkySystem;

namespace Game.Battle
{
	public class GrassUpdater : IUpdater
	{
		private readonly GrassRenderer _grassRenderer;

		private readonly GrassConfig _grassConfig;

		private readonly SkyController _skyController;

		private readonly ScopesLoadingModel _scopesLoadingModel;

		private readonly PrototypesSettingsViewDescriptions _prototypesSettingsViewDescriptions;

		private readonly SettlementModel _settlementModel;

		private readonly LocationPlotSpotsModel _locationPlotSpotsModel;

		private readonly LocationPlotsViewsModel _locationPlotsViewsModel;

		private readonly bool _tryUseRendererIndirect;

		private readonly bool _hasDynamicCullingRects;

		private readonly InBattleSettingsModel _inBattleSettingsModel;

		private readonly List<OrientedBoundingRect> _dynamicCullingRects;

		private bool _isInitialized;

		private bool _needDisable;

		private bool _canUseGrass;

		public GrassUpdater(GrassRenderer grassRenderer, GrassConfig grassConfig, SkyController skyController, ScopesLoadingModel scopesLoadingModel, InBattleSettingsModel inBattleSettingsModel, PrototypesSettingsViewDescriptions prototypesSettingsViewDescriptions, SettlementModel settlementModel, LocationPlotSpotsModel locationPlotSpotsModel, LocationDescription locationDescription, LocationPlotsViewsModel locationPlotsViewsModel, bool tryUseRendererIndirect, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdatePlotsGrassCulling()
		{
		}

		private void AddObbs(Vector3 position, Quaternion orientation, List<OrientedBoundingBoxData> obbDatas)
		{
		}

		private void UpdateGrass()
		{
		}

		private bool IsSettingsValid()
		{
			return false;
		}

		private bool IsGrassDataValid()
		{
			return false;
		}

		private void Load()
		{
		}

		private void Unload()
		{
		}

		private void Disable()
		{
		}
	}
}
