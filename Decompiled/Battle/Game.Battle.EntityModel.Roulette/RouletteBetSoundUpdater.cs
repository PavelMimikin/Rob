using System.Collections.Generic;
using AK.Wwise;
using Core.Updater;
using Game.Global.SoundEmit;
using Models.References.Roulette;

namespace Game.Battle.EntityModel.Roulette;

public class RouletteBetSoundUpdater : IUpdater
{
	private readonly RouletteEntityModel _entityModel;

	private readonly RouletteView _view;

	private readonly Event _applyBetSound;

	private readonly Event _revokeBetSound;

	private readonly SoundEmitter _soundEmitter;

	private readonly Dictionary<int, (RouletteBetDescription betDescription, int count)> _revokedBets;

	private Dictionary<(RouletteBetDescription betDescription, int characterId), int> _betSums;

	private Dictionary<(RouletteBetDescription betDescription, int characterId), int> _wasBetSums;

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

	private void CalculateBetSums(Dictionary<(RouletteBetDescription betDescription, int characterId), int> betSums)
	{
	}
}
