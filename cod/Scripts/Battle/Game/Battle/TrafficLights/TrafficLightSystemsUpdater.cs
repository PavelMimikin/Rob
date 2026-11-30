using System.Collections.Generic;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Models.RegularGrid;
using UnityEngine;

namespace Game.Battle.TrafficLights
{
	public class TrafficLightSystemsUpdater : IUpdater
	{
		private struct TrafficLightItem
		{
			public TrafficLightSystemType SystemType;

			public TrafficLightType Type;

			public Material Material;

			public TrafficLightItem(TrafficLightSystemType systemType, TrafficLightType type, Material material)
			{
				SystemType = TrafficLightSystemType.Forward;
				Type = TrafficLightType.Vehicle;
				Material = null;
			}
		}

		private readonly Models.RegularGrid.RegularGrid _regularGrid;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly TrafficLightViewDescriptions _trafficLightViewDescriptions;

		private readonly float _radius;

		private readonly INow _serverNow;

		private readonly Dictionary<int, TrafficLightItem> _items;

		private readonly List<TrafficLightTypedMaterial> _clonedTypedMaterials;

		private readonly List<int> _updaterIds;

		private int _cellX;

		private int _cellY;

		private TrafficLightSignalType _forwardLightSignal;

		private TrafficLightSignalType _oncomingLightSignal;

		public TrafficLightSystemsUpdater(Models.RegularGrid.RegularGrid regularGrid, IBattleEntitiesModel battleEntitiesModel, List<TrafficLightSystem> trafficLightSystems, TrafficLightViewDescriptions trafficLightViewDescriptions, float radius, INow serverNow, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void GetCurrentTrafficLightSignal(out TrafficLightSignalType forward, out TrafficLightSignalType oncoming)
		{
			forward = default(TrafficLightSignalType);
			oncoming = default(TrafficLightSignalType);
		}

		private TrafficLightSignalType GetTrafficLightSignalTypeByTime(long time)
		{
			return TrafficLightSignalType.PermitMove;
		}

		private void UpdateMaterials(TrafficLightSignalType forwardLightSignal, TrafficLightSignalType oncomingLightSignal)
		{
		}
	}
}
