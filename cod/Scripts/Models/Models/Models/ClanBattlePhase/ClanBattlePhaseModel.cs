using Framework.Replication.Data.Primitive;
using Models.References.ClanBattle;

namespace Models.Models.ClanBattlePhase
{
	public class ClanBattlePhaseModel
	{
		private readonly IPrimitiveData<ClanBattlePhaseDescription> _phase;

		private readonly IPrimitiveData<long> _endTs;

		public ClanBattlePhaseDescription Phase
		{
			get
			{
				return null;
			}
		}

		public long EndTs
		{
			get
			{
				return 0L;
			}
		}

		public ClanBattlePhaseModel(IPrimitiveData<ClanBattlePhaseDescription> phase, IPrimitiveData<long> endTs)
		{
		}

		public void Set(ClanBattlePhaseDescription phaseDescription, long phaseEndTs)
		{
		}

		public void Clear()
		{
		}
	}
}
