using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Helicopter;
using Models.References.Inventory;
using Models.References.Weapon;

namespace Models.Models.Mail
{
	public class MailAttachments
	{
		[CompilerGenerated]
		private readonly int _003CCryptoCoinsAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCoinsAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCashAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<CharacterBodyDescription> _003CBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<CharacterFBodyDescription> _003CFBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<CharacterBagDescription> _003CBags_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<CharacterMaskDescription> _003CMasks_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<CharacterKeychainDescription> _003CKeychains_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<CarDescription> _003CCars_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<HelicopterDescription> _003CHelicopters_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<WeaponSkinDescription> _003CWeaponSkins_003Ek__BackingField;

		[TupleElementNames(new string[] { "Item", "Amount" })]
		[CompilerGenerated]
		private readonly List<ValueTuple<InventoryItemDescription, int>> _003CItems_003Ek__BackingField;

		public int CryptoCoinsAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoinsAmount_003Ek__BackingField;
			}
		}

		public int CoinsAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CCoinsAmount_003Ek__BackingField;
			}
		}

		public int CashAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CCashAmount_003Ek__BackingField;
			}
		}

		public HashSet<CharacterBodyDescription> Bodies
		{
			[CompilerGenerated]
			get
			{
				return _003CBodies_003Ek__BackingField;
			}
		}

		public HashSet<CharacterFBodyDescription> FBodies
		{
			[CompilerGenerated]
			get
			{
				return _003CFBodies_003Ek__BackingField;
			}
		}

		public HashSet<CharacterBagDescription> Bags
		{
			[CompilerGenerated]
			get
			{
				return _003CBags_003Ek__BackingField;
			}
		}

		public HashSet<CharacterMaskDescription> Masks
		{
			[CompilerGenerated]
			get
			{
				return _003CMasks_003Ek__BackingField;
			}
		}

		public HashSet<CharacterKeychainDescription> Keychains
		{
			[CompilerGenerated]
			get
			{
				return _003CKeychains_003Ek__BackingField;
			}
		}

		public HashSet<CarDescription> Cars
		{
			[CompilerGenerated]
			get
			{
				return _003CCars_003Ek__BackingField;
			}
		}

		public HashSet<HelicopterDescription> Helicopters
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopters_003Ek__BackingField;
			}
		}

		public HashSet<WeaponSkinDescription> WeaponSkins
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponSkins_003Ek__BackingField;
			}
		}

		[TupleElementNames(new string[] { "Item", "Amount" })]
		public List<ValueTuple<InventoryItemDescription, int>> Items
		{
			[CompilerGenerated]
			get
			{
				return _003CItems_003Ek__BackingField;
			}
		}

		public MailAttachments(int cryptoCoinsAmount, int coinsAmount, int cashAmount, HashSet<CharacterBodyDescription> bodies, HashSet<CharacterFBodyDescription> fBodies, HashSet<CharacterBagDescription> bags, HashSet<CharacterMaskDescription> masks, HashSet<CharacterKeychainDescription> keychains, HashSet<CarDescription> cars, HashSet<HelicopterDescription> helicopters, HashSet<WeaponSkinDescription> weaponSkins, [TupleElementNames(new string[] { "Item", "Amount" })] List<ValueTuple<InventoryItemDescription, int>> items)
		{
		}
	}
}
