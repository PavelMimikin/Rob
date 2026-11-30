using System;
using System.Runtime.CompilerServices;
using Models.References.Realm;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.ClanBattle
{
	[BinarySerializable]
	public class ClanConquestObjectTypeDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly float _003CLaunderingDirtyCashPerPeriodModifier_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CClanBattleBetMinAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCashReward_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<ClanBattleTierDescription> _003CClanBattleTierFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RealmVersionedBoolValues _003CIsEnabled_003Ek__BackingField;

		public float LaunderingDirtyCashPerPeriodModifier
		{
			[CompilerGenerated]
			get
			{
				return _003CLaunderingDirtyCashPerPeriodModifier_003Ek__BackingField;
			}
		}

		public int ClanBattleBetMinAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleBetMinAmount_003Ek__BackingField;
			}
		}

		public int CashReward
		{
			[CompilerGenerated]
			get
			{
				return _003CCashReward_003Ek__BackingField;
			}
		}

		public Func<ClanBattleTierDescription> ClanBattleTierFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleTierFunc_003Ek__BackingField;
			}
		}

		public ClanBattleTierDescription ClanBattleTier
		{
			get
			{
				return null;
			}
		}

		public RealmVersionedBoolValues IsEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003CIsEnabled_003Ek__BackingField;
			}
		}

		public ClanConquestObjectTypeDescription(string id, int index, float launderingDirtyCashPerPeriodModifier, int clanBattleBetMinAmount, int cashReward, Func<ClanBattleTierDescription> clanBattleTierFunc, RealmVersionedBoolValues isEnabled)
			: base(null, 0)
		{
		}
	}
}
