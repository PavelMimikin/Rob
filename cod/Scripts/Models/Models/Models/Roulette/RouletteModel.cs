using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.Models.PrimitiveModel;
using Models.References.Roulette;

namespace Models.Models.Roulette
{
	public class RouletteModel
	{
		public const int MaxAmountPerChip = 4095;

		private readonly RouletteData _data;

		private readonly Dictionary<int, HashSet<RouletteBetDescription>> _betsByCharacter;

		[CompilerGenerated]
		private readonly IPrimitiveModel<RoulettePhaseDescription> _003CPhase_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CPhaseEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CWinningNumber_003Ek__BackingField;

		public LocationRouletteDescription Description
		{
			get
			{
				return null;
			}
		}

		public IPrimitiveModel<RoulettePhaseDescription> Phase
		{
			[CompilerGenerated]
			get
			{
				return _003CPhase_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<long> PhaseEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CPhaseEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> WinningNumber
		{
			[CompilerGenerated]
			get
			{
				return _003CWinningNumber_003Ek__BackingField;
			}
		}

		public int CharacterCount
		{
			get
			{
				return 0;
			}
		}

		public IEnumerable<int> CharacterIds
		{
			get
			{
				return null;
			}
		}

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

		private static long Encode([In][IsReadOnly] ref Span<int> values)
		{
			return 0L;
		}

		private static void Decode(long data, Span<int> values)
		{
		}
	}
}
