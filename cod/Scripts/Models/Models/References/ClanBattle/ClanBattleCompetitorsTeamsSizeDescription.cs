using System.Runtime.CompilerServices;
using Framework.Replication.EnumItem;
using References.Attributes;

namespace Models.References.ClanBattle
{
	[BinarySerializable]
	public class ClanBattleCompetitorsTeamsSizeDescription : EnumItem
	{
		[CompilerGenerated]
		private readonly int _003CAttackersTeamCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CDefendersTeamCapacity_003Ek__BackingField;

		public int AttackersTeamCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CAttackersTeamCapacity_003Ek__BackingField;
			}
		}

		public int DefendersTeamCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CDefendersTeamCapacity_003Ek__BackingField;
			}
		}

		public ClanBattleCompetitorsTeamsSizeDescription(string id, int index, int attackersTeamCapacity, int defendersTeamCapacity)
			: base(null, 0)
		{
		}
	}
}
