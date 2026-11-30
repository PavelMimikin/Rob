using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.KinematicObject
{
	public class KinematicObjectMovementStateDescription : EnumItem
	{
		private static readonly Enum<KinematicObjectMovementStateDescription> _enum;

		[CompilerGenerated]
		private static readonly KinematicObjectMovementStateDescription _003CPoint1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly KinematicObjectMovementStateDescription _003CPoint2_003Ek__BackingField;

		public static ReadOnlyEnum<KinematicObjectMovementStateDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static KinematicObjectMovementStateDescription Point1
		{
			[CompilerGenerated]
			get
			{
				return _003CPoint1_003Ek__BackingField;
			}
		}

		public static KinematicObjectMovementStateDescription Point2
		{
			[CompilerGenerated]
			get
			{
				return _003CPoint2_003Ek__BackingField;
			}
		}

		private KinematicObjectMovementStateDescription(string id)
			: base(null, 0)
		{
		}
	}
}
