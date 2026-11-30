using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.List;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.Set;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Helicopter;
using Models.References.Mail;
using Models.References.Weapon;

namespace Models.Data.Mail
{
	public class MailData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<MailDescription> _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CReceivedTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsRead_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsCoinsClaimed_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsCryptoCoinsClaimed_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CCryptoCoinsAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CCoinsAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CCashAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CClaimedCashAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<CharacterBodyDescription> _003CBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<CharacterFBodyDescription> _003CFBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<CharacterBagDescription> _003CBags_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<CharacterMaskDescription> _003CMasks_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<CharacterKeychainDescription> _003CKeychains_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<CarDescription> _003CCars_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<HelicopterDescription> _003CHelicopters_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<WeaponSkinDescription> _003CWeaponSkins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ListData<MailAttachmentItemData> _003CItems_003Ek__BackingField;

		public IPrimitiveData<MailDescription> Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ReceivedTs
		{
			[CompilerGenerated]
			get
			{
				return _003CReceivedTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsRead
		{
			[CompilerGenerated]
			get
			{
				return _003CIsRead_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsCoinsClaimed
		{
			[CompilerGenerated]
			get
			{
				return _003CIsCoinsClaimed_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsCryptoCoinsClaimed
		{
			[CompilerGenerated]
			get
			{
				return _003CIsCryptoCoinsClaimed_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> CryptoCoinsAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoinsAmount_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> CoinsAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CCoinsAmount_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> CashAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CCashAmount_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> ClaimedCashAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CClaimedCashAmount_003Ek__BackingField;
			}
		}

		public SetData<CharacterBodyDescription> Bodies
		{
			[CompilerGenerated]
			get
			{
				return _003CBodies_003Ek__BackingField;
			}
		}

		public SetData<CharacterFBodyDescription> FBodies
		{
			[CompilerGenerated]
			get
			{
				return _003CFBodies_003Ek__BackingField;
			}
		}

		public SetData<CharacterBagDescription> Bags
		{
			[CompilerGenerated]
			get
			{
				return _003CBags_003Ek__BackingField;
			}
		}

		public SetData<CharacterMaskDescription> Masks
		{
			[CompilerGenerated]
			get
			{
				return _003CMasks_003Ek__BackingField;
			}
		}

		public SetData<CharacterKeychainDescription> Keychains
		{
			[CompilerGenerated]
			get
			{
				return _003CKeychains_003Ek__BackingField;
			}
		}

		public SetData<CarDescription> Cars
		{
			[CompilerGenerated]
			get
			{
				return _003CCars_003Ek__BackingField;
			}
		}

		public SetData<HelicopterDescription> Helicopters
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopters_003Ek__BackingField;
			}
		}

		public SetData<WeaponSkinDescription> WeaponSkins
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponSkins_003Ek__BackingField;
			}
		}

		public ListData<MailAttachmentItemData> Items
		{
			[CompilerGenerated]
			get
			{
				return _003CItems_003Ek__BackingField;
			}
		}

		private static SetData<T> BuildSkinsSetData<T>(int capacity, ReadOnlyEnum<T> @enum) where T : class, IEnumItem
		{
			return null;
		}
	}
}
