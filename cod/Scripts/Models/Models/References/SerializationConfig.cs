using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References
{
	[BinarySerializable]
	public class SerializationConfig
	{
		[CompilerGenerated]
		private readonly int _003CMaxWeaponAmmoCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxArmorAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxStackSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxCumulativePoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxDurability_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CTransactionsMaxOrdersCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CTransactionOrderIdMaxLength_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxOfAmmoAndArmor_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxItemPayload_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CInboxMaxCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CInboxIdMaxLength_003Ek__BackingField;

		public int MaxWeaponAmmoCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxWeaponAmmoCount_003Ek__BackingField;
			}
		}

		public int MaxArmorAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxArmorAmount_003Ek__BackingField;
			}
		}

		public int MaxStackSize
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxStackSize_003Ek__BackingField;
			}
		}

		public int MaxCumulativePoints
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxCumulativePoints_003Ek__BackingField;
			}
		}

		public int MaxDurability
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxDurability_003Ek__BackingField;
			}
		}

		public int TransactionsMaxOrdersCount
		{
			[CompilerGenerated]
			get
			{
				return _003CTransactionsMaxOrdersCount_003Ek__BackingField;
			}
		}

		public int TransactionOrderIdMaxLength
		{
			[CompilerGenerated]
			get
			{
				return _003CTransactionOrderIdMaxLength_003Ek__BackingField;
			}
		}

		public int MaxOfAmmoAndArmor
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxOfAmmoAndArmor_003Ek__BackingField;
			}
		}

		public int MaxItemPayload
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxItemPayload_003Ek__BackingField;
			}
		}

		public int InboxMaxCount
		{
			[CompilerGenerated]
			get
			{
				return _003CInboxMaxCount_003Ek__BackingField;
			}
		}

		public int InboxIdMaxLength
		{
			[CompilerGenerated]
			get
			{
				return _003CInboxIdMaxLength_003Ek__BackingField;
			}
		}

		public SerializationConfig(int maxWeaponAmmoCount, int maxArmorAmount, int maxStackSize, int maxCumulativePoints, int maxDurability, int transactionsMaxOrdersCount, int transactionOrderIdMaxLength)
		{
		}
	}
}
