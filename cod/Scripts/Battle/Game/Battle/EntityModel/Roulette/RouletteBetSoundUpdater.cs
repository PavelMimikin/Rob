using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AK.Wwise;
using Core.Updater;
using Game.Global.SoundEmit;
using Models.References.Roulette;

namespace Game.Battle.EntityModel.Roulette
{
	public class RouletteBetSoundUpdater : IUpdater
	{
		private readonly RouletteEntityModel _entityModel;

		private readonly RouletteView _view;

		private readonly Event _applyBetSound;

		private readonly Event _revokeBetSound;

		private readonly SoundEmitter _soundEmitter;

		[TupleElementNames(new string[] { "betDescription", "count" })]
		private readonly Dictionary<int, ValueTuple<RouletteBetDescription, int>> _revokedBets;

		[TupleElementNames(new string[] { "betDescription", "characterId" })]
		private Dictionary<ValueTuple<RouletteBetDescription, int>, int> _betSums;

		[TupleElementNames(new string[] { "betDescription", "characterId" })]
		private Dictionary<ValueTuple<RouletteBetDescription, int>, int> _wasBetSums;

		private long _lastUpdateTickIndex;

		private RoulettePhaseDescription _wasPhase;

		public RouletteBetSoundUpdater(RouletteEntityModel entityModel, RouletteView view, Event applyBetSound, Event revokeBetSound, SoundEmitter soundEmitter)
		{
		}

		public void Update()
		{
		}

		private void PlayChangedBetSounds()
		{
		}

		private void AddRevokedBet(int characterId, RouletteBetDescription betDescription)
		{
		}

		private void CalculateBetSums([TupleElementNames(new string[] { "betDescription", "characterId" })] Dictionary<ValueTuple<RouletteBetDescription, int>, int> betSums)
		{
		}
	}
}
