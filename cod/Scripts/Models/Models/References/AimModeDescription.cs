using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References
{
	public class AimModeDescription : EnumItem
	{
		private static readonly Enum<AimModeDescription> _enum;

		[CompilerGenerated]
		private readonly bool _003CShouldUseLeftShoulderForCameraWhenAiming_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly AimModeDescription _003CThirdPerson_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly AimModeDescription _003CFirstPerson_003Ek__BackingField;

		public static ReadOnlyEnum<AimModeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public bool ShouldUseLeftShoulderForCameraWhenAiming
		{
			[CompilerGenerated]
			get
			{
				return _003CShouldUseLeftShoulderForCameraWhenAiming_003Ek__BackingField;
			}
		}

		public static AimModeDescription Default
		{
			get
			{
				return null;
			}
		}

		public static AimModeDescription ThirdPerson
		{
			[CompilerGenerated]
			get
			{
				return _003CThirdPerson_003Ek__BackingField;
			}
		}

		public static AimModeDescription FirstPerson
		{
			[CompilerGenerated]
			get
			{
				return _003CFirstPerson_003Ek__BackingField;
			}
		}

		private AimModeDescription(string id, bool shouldUseLeftShoulderForCameraWhenAiming)
			: base(null, 0)
		{
		}
	}
}
