using System;
using System.Runtime.CompilerServices;
using Models.Models.BattlePass;

namespace Game.Global.BattlePass
{
	[IsReadOnly]
	public struct BattlePassRewardId : IEquatable<BattlePassRewardId>
	{
		[CompilerGenerated]
		private readonly BattlePassRewardType _003CType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CIndex_003Ek__BackingField;

		public BattlePassRewardType Type
		{
			[CompilerGenerated]
			get
			{
				return _003CType_003Ek__BackingField;
			}
		}

		public int Index
		{
			[CompilerGenerated]
			get
			{
				return _003CIndex_003Ek__BackingField;
			}
		}

		public BattlePassRewardId(BattlePassRewardType type, int index)
		{
			_003CType_003Ek__BackingField = BattlePassRewardType.Free;
			_003CIndex_003Ek__BackingField = 0;
		}

		public bool Equals(BattlePassRewardId other)
		{
			return false;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator ==(BattlePassRewardId left, BattlePassRewardId right)
		{
			return false;
		}

		public static bool operator !=(BattlePassRewardId left, BattlePassRewardId right)
		{
			return false;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
