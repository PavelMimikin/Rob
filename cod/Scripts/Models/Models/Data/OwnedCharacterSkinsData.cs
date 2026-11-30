using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Set;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.References.Character.Customizer;

namespace Models.Data
{
	public class OwnedCharacterSkinsData : CompositeData
	{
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

		private static SetData<T> Build<T>(int capacity, ReadOnlyEnum<T> @enum) where T : class, IEnumItem
		{
			return null;
		}
	}
}
