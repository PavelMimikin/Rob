using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Inventory
{
	public class ItemActionTypeDescription : EnumItem
	{
		private static readonly Enum<ItemActionTypeDescription> _enum;

		[CompilerGenerated]
		private static readonly ItemActionTypeDescription _003CUse_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ItemActionTypeDescription _003CUseAutoRepeat_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ItemActionTypeDescription _003CThrowHold_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ItemActionTypeDescription _003CThrow_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ItemActionTypeDescription _003CResetThrow_003Ek__BackingField;

		public static ReadOnlyEnum<ItemActionTypeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public bool IsUseAction
		{
			get
			{
				return false;
			}
		}

		public bool IsThrowAction
		{
			get
			{
				return false;
			}
		}

		public static ItemActionTypeDescription Use
		{
			[CompilerGenerated]
			get
			{
				return _003CUse_003Ek__BackingField;
			}
		}

		public static ItemActionTypeDescription UseAutoRepeat
		{
			[CompilerGenerated]
			get
			{
				return _003CUseAutoRepeat_003Ek__BackingField;
			}
		}

		public static ItemActionTypeDescription ThrowHold
		{
			[CompilerGenerated]
			get
			{
				return _003CThrowHold_003Ek__BackingField;
			}
		}

		public static ItemActionTypeDescription Throw
		{
			[CompilerGenerated]
			get
			{
				return _003CThrow_003Ek__BackingField;
			}
		}

		public static ItemActionTypeDescription ResetThrow
		{
			[CompilerGenerated]
			get
			{
				return _003CResetThrow_003Ek__BackingField;
			}
		}

		private ItemActionTypeDescription(string id)
			: base(null, 0)
		{
		}
	}
}
