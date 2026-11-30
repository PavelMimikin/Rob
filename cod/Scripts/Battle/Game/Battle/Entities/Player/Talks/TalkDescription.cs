using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Game.Battle.Entities.Player.Talks
{
	public class TalkDescription : EnumItem
	{
		private static readonly Enum<TalkDescription> _enum;

		[CompilerGenerated]
		private static readonly TalkDescription _003CNone_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TalkDescription _003CIgla_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TalkDescription _003CLenny_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TalkDescription _003COfficer_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TalkDescription _003CMiniMarket_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TalkDescription _003CGasStation_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TalkDescription _003CElectronicStore_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TalkDescription _003CPharmacy_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TalkDescription _003CCafe_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TalkDescription _003CEquipShop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TalkDescription _003CWeaponShop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TalkDescription _003CBank_003Ek__BackingField;

		public bool CanTalk
		{
			get
			{
				return false;
			}
		}

		public static TalkDescription None
		{
			[CompilerGenerated]
			get
			{
				return _003CNone_003Ek__BackingField;
			}
		}

		public static TalkDescription Igla
		{
			[CompilerGenerated]
			get
			{
				return _003CIgla_003Ek__BackingField;
			}
		}

		public static TalkDescription Lenny
		{
			[CompilerGenerated]
			get
			{
				return _003CLenny_003Ek__BackingField;
			}
		}

		public static TalkDescription Officer
		{
			[CompilerGenerated]
			get
			{
				return _003COfficer_003Ek__BackingField;
			}
		}

		public static TalkDescription MiniMarket
		{
			[CompilerGenerated]
			get
			{
				return _003CMiniMarket_003Ek__BackingField;
			}
		}

		public static TalkDescription GasStation
		{
			[CompilerGenerated]
			get
			{
				return _003CGasStation_003Ek__BackingField;
			}
		}

		public static TalkDescription ElectronicStore
		{
			[CompilerGenerated]
			get
			{
				return _003CElectronicStore_003Ek__BackingField;
			}
		}

		public static TalkDescription Pharmacy
		{
			[CompilerGenerated]
			get
			{
				return _003CPharmacy_003Ek__BackingField;
			}
		}

		public static TalkDescription Cafe
		{
			[CompilerGenerated]
			get
			{
				return _003CCafe_003Ek__BackingField;
			}
		}

		public static TalkDescription EquipShop
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipShop_003Ek__BackingField;
			}
		}

		public static TalkDescription WeaponShop
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponShop_003Ek__BackingField;
			}
		}

		public static TalkDescription Bank
		{
			[CompilerGenerated]
			get
			{
				return _003CBank_003Ek__BackingField;
			}
		}

		public static TalkDescription Get(string id)
		{
			return null;
		}

		private TalkDescription(string id)
			: base(null, 0)
		{
		}
	}
}
