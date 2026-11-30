using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Car
{
	public class CarMoveInputDescription : EnumItem
	{
		public const long CarDriverLookStateCooldown = 750L;

		private static readonly Enum<CarMoveInputDescription> _enum;

		[CompilerGenerated]
		private static readonly CarMoveInputDescription _003CForward_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarMoveInputDescription _003CBackward_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarMoveInputDescription _003CNeutral_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarMoveInputDescription _003CBurnout_003Ek__BackingField;

		public static ReadOnlyEnum<CarMoveInputDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static CarMoveInputDescription Forward
		{
			[CompilerGenerated]
			get
			{
				return _003CForward_003Ek__BackingField;
			}
		}

		public static CarMoveInputDescription Backward
		{
			[CompilerGenerated]
			get
			{
				return _003CBackward_003Ek__BackingField;
			}
		}

		public static CarMoveInputDescription Neutral
		{
			[CompilerGenerated]
			get
			{
				return _003CNeutral_003Ek__BackingField;
			}
		}

		public static CarMoveInputDescription Burnout
		{
			[CompilerGenerated]
			get
			{
				return _003CBurnout_003Ek__BackingField;
			}
		}

		private CarMoveInputDescription(string id)
			: base(null, 0)
		{
		}
	}
}
