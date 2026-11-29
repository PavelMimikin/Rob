using System;
using System.Collections.Generic;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.Models.PrimitiveModel;
using Models.References.Roulette;

namespace Models.Models.Roulette;

public class RouletteModel
{
	public const int MaxAmountPerChip = 4095;

	private readonly RouletteData _data;

	private readonly Dictionary<int, HashSet<RouletteBetDescription>> _betsByCharacter;

	public LocationRouletteDescription Description => null;

	public IPrimitiveModel<RoulettePhaseDescription> Phase { get; }

	public IPrimitiveModel<long> PhaseEndTs { get; }

	public IPrimitiveModel<int> WinningNumber { get; }

	public int CharacterCount => 0;

	public IEnumerable<int> CharacterIds => null;

	public RouletteModel(RouletteData data)
	{
	}

	public void AddBet(RouletteBetDescription betDescription, int characterId, RouletteChipDescription chip, int amount)
	{
	}

	public void RevokeCharacterBet(RouletteBetDescription betDescription, int characterId)
	{
	}

	public void RevokeAllCharacterBets(int characterId)
	{
	}

	public bool TryGetBetValues(RouletteBetDescription betDescription, int characterId, Span<int> betValues)
	{
		return false;
	}

	public bool TryGetCharactersByBet(RouletteBetDescription betDescription, out Dictionary<int, LongData>.KeyCollection characterIds)
	{
		characterIds = null;
		return false;
	}

	public bool TryGetBetsByCharacter(int characterId, out HashSet<RouletteBetDescription> bets)
	{
		bets = null;
		return false;
	}

	public void RemoveBets(int characterId)
	{
	}

	public void ClearBets()
	{
	}

	private void GetOrCreateBetData(RouletteBetDescription betDescription, int characterId, out LongData characterBetData)
	{
		characterBetData = null;
	}

	private static long Encode(in Span<int> values)
	{
		return 0L;
	}

	private static void Decode(long data, Span<int> values)
	{
	}
}
