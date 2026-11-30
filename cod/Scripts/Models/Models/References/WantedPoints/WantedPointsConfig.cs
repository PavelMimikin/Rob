using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.Battle;
using References.Attributes;

namespace Models.References.WantedPoints
{
	[BinarySerializable]
	public class WantedPointsConfig
	{
		[CompilerGenerated]
		private readonly int _003CMaxPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CNpcKillPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<PlayerRoleDescription, int>> _003CPointsByKilledPlayersRolesLazy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CKilledByCopSalaryReward_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CKilledByCopEquipCostPercentReward_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CArrestRobberReward_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CArrestRobberCharacterCostModifier_003Ek__BackingField;

		public int MaxPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxPoints_003Ek__BackingField;
			}
		}

		public int NpcKillPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CNpcKillPoints_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyDictionary<PlayerRoleDescription, int>> PointsByKilledPlayersRolesLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CPointsByKilledPlayersRolesLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<PlayerRoleDescription, int> PointsByKilledPlayersRoles
		{
			get
			{
				return null;
			}
		}

		public int KilledByCopSalaryReward
		{
			[CompilerGenerated]
			get
			{
				return _003CKilledByCopSalaryReward_003Ek__BackingField;
			}
		}

		public float KilledByCopEquipCostPercentReward
		{
			[CompilerGenerated]
			get
			{
				return _003CKilledByCopEquipCostPercentReward_003Ek__BackingField;
			}
		}

		public int ArrestRobberReward
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestRobberReward_003Ek__BackingField;
			}
		}

		public float ArrestRobberCharacterCostModifier
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestRobberCharacterCostModifier_003Ek__BackingField;
			}
		}

		public WantedPointsConfig(int maxPoints, int npcKillPoints, Lazy<IReadOnlyDictionary<PlayerRoleDescription, int>> pointsByKilledPlayersRolesLazy, int killedByCopSalaryReward, float killedByCopEquipCostPercentReward, int arrestRobberReward, float arrestRobberCharacterCostModifier)
		{
		}
	}
}
