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
using Models.References.Weapon;

namespace Models.Data.Mail
{
	public class MailAttachmentsData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CCryptoCoinsAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CCoinsAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CCashAmount_003Ek__BackingField;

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
		private readonly ListData<ItemToSendData> _003CItems_003Ek__BackingField;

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

		public ListData<ItemToSendData> Items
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
