using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Emotion;
using Models.References.Helicopter;
using Models.References.Weapon;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Achievement
{
	[BinarySerializable]
	public class AchievementDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CAmountRequired_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CDiscardedOnRealmLeave_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsSharedWithPartyMembers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<CarDescription>> _003CLazyCarRewards_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<HelicopterDescription>> _003CLazyHelicopterRewards_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<WeaponSkinDescription>> _003CLazyWeaponSkinRewards_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<EmotionDescription>> _003CLazyEmotionRewards_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<CharacterBodyDescription>> _003CLazyBodyRewards_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<CharacterFBodyDescription>> _003CLazyFBodyRewards_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<CharacterBagDescription>> _003CLazyBagRewards_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<CharacterMaskDescription>> _003CLazyMaskRewards_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<CharacterKeychainDescription>> _003CLazyKeychainRewards_003Ek__BackingField;

		public int AmountRequired
		{
			[CompilerGenerated]
			get
			{
				return _003CAmountRequired_003Ek__BackingField;
			}
		}

		public bool DiscardedOnRealmLeave
		{
			[CompilerGenerated]
			get
			{
				return _003CDiscardedOnRealmLeave_003Ek__BackingField;
			}
		}

		public bool IsSharedWithPartyMembers
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSharedWithPartyMembers_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyList<CarDescription>> LazyCarRewards
		{
			[CompilerGenerated]
			get
			{
				return _003CLazyCarRewards_003Ek__BackingField;
			}
		}

		public IReadOnlyList<CarDescription> CarRewards
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyList<HelicopterDescription>> LazyHelicopterRewards
		{
			[CompilerGenerated]
			get
			{
				return _003CLazyHelicopterRewards_003Ek__BackingField;
			}
		}

		public IReadOnlyList<HelicopterDescription> HelicopterRewards
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyList<WeaponSkinDescription>> LazyWeaponSkinRewards
		{
			[CompilerGenerated]
			get
			{
				return _003CLazyWeaponSkinRewards_003Ek__BackingField;
			}
		}

		public IReadOnlyList<WeaponSkinDescription> WeaponSkinRewards
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyList<EmotionDescription>> LazyEmotionRewards
		{
			[CompilerGenerated]
			get
			{
				return _003CLazyEmotionRewards_003Ek__BackingField;
			}
		}

		public IReadOnlyList<EmotionDescription> EmotionRewards
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyList<CharacterBodyDescription>> LazyBodyRewards
		{
			[CompilerGenerated]
			get
			{
				return _003CLazyBodyRewards_003Ek__BackingField;
			}
		}

		public IReadOnlyList<CharacterBodyDescription> BodyRewards
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyList<CharacterFBodyDescription>> LazyFBodyRewards
		{
			[CompilerGenerated]
			get
			{
				return _003CLazyFBodyRewards_003Ek__BackingField;
			}
		}

		public IReadOnlyList<CharacterFBodyDescription> FBodyRewards
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyList<CharacterBagDescription>> LazyBagRewards
		{
			[CompilerGenerated]
			get
			{
				return _003CLazyBagRewards_003Ek__BackingField;
			}
		}

		public IReadOnlyList<CharacterBagDescription> BagRewards
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyList<CharacterMaskDescription>> LazyMaskRewards
		{
			[CompilerGenerated]
			get
			{
				return _003CLazyMaskRewards_003Ek__BackingField;
			}
		}

		public IReadOnlyList<CharacterMaskDescription> MaskRewards
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyList<CharacterKeychainDescription>> LazyKeychainRewards
		{
			[CompilerGenerated]
			get
			{
				return _003CLazyKeychainRewards_003Ek__BackingField;
			}
		}

		public IReadOnlyList<CharacterKeychainDescription> KeychainRewards
		{
			get
			{
				return null;
			}
		}

		public AchievementDescription(string id, int index, int amountRequired, bool discardedOnRealmLeave, bool isSharedWithPartyMembers, Lazy<IReadOnlyList<CarDescription>> lazyCarRewards, Lazy<IReadOnlyList<HelicopterDescription>> lazyHelicopterRewards, Lazy<IReadOnlyList<WeaponSkinDescription>> lazyWeaponSkinRewards, Lazy<IReadOnlyList<EmotionDescription>> lazyEmotionRewards, Lazy<IReadOnlyList<CharacterBodyDescription>> lazyBodyRewards, Lazy<IReadOnlyList<CharacterFBodyDescription>> lazyFBodyRewards, Lazy<IReadOnlyList<CharacterBagDescription>> lazyBagRewards, Lazy<IReadOnlyList<CharacterMaskDescription>> lazyMaskRewards, Lazy<IReadOnlyList<CharacterKeychainDescription>> lazyKeychainRewards)
			: base(null, 0)
		{
		}
	}
}
