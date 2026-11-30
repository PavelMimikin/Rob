using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Character
{
	public class CharacterControllerStateDescription : EnumItem
	{
		private static readonly Enum<CharacterControllerStateDescription> _enum;

		[CompilerGenerated]
		private static readonly CharacterControllerStateDescription _003CDisabled_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CharacterControllerStateDescription _003CFalling_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CharacterControllerStateDescription _003CGrounded_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CharacterControllerStateDescription _003CRising_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CharacterControllerStateDescription _003CSwimming_003Ek__BackingField;

		public static ReadOnlyEnum<CharacterControllerStateDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static CharacterControllerStateDescription Disabled
		{
			[CompilerGenerated]
			get
			{
				return _003CDisabled_003Ek__BackingField;
			}
		}

		public static CharacterControllerStateDescription Falling
		{
			[CompilerGenerated]
			get
			{
				return _003CFalling_003Ek__BackingField;
			}
		}

		public static CharacterControllerStateDescription Grounded
		{
			[CompilerGenerated]
			get
			{
				return _003CGrounded_003Ek__BackingField;
			}
		}

		public static CharacterControllerStateDescription Rising
		{
			[CompilerGenerated]
			get
			{
				return _003CRising_003Ek__BackingField;
			}
		}

		public static CharacterControllerStateDescription Swimming
		{
			[CompilerGenerated]
			get
			{
				return _003CSwimming_003Ek__BackingField;
			}
		}

		private CharacterControllerStateDescription(string id)
			: base(null, 0)
		{
		}
	}
}
