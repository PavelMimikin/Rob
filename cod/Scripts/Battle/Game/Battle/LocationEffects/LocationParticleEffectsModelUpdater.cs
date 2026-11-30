using System;
using System.Collections.Generic;
using Core.Updater;
using Game.Battle.ParticleEffect;
using Game.Locations;
using Models.Models.LocationPlotSpots;
using Models.Models.Settlement;
using Models.References.Location;
using UnityEngine;

namespace Game.Battle.LocationEffects
{
	public class LocationParticleEffectsModelUpdater : IUpdater
	{
		private readonly SettlementModel _settlementModel;

		private readonly ParticleEffectsModel _particleEffectsModel;

		private readonly LocationPlotSpotsModel _locationPlotSpotsModel;

		private readonly LocationDescription _locationDescription;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private readonly Dictionary<int, List<ValueTuple<ParticleEffectDescription, Matrix4x4>>> _particlesBySpot;

		private readonly Dictionary<int, List<int>> _activePlotsParticles;

		private bool _inited;

		public LocationParticleEffectsModelUpdater(SettlementModel settlementModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel)
		{
		}

		public void Update()
		{
		}

		private void InitBySpotsPresetIndex()
		{
		}

		private void AddParticleToModel(ParticleEffectView particleEffectView)
		{
		}

		private void RemoveLocationParticlesFromSpot(int spotIndex)
		{
		}

		private void AddLocationParticlesToSpot(int spotIndex, List<ValueTuple<ParticleEffectDescription, Matrix4x4>> particleEffectViews)
		{
		}
	}
}
