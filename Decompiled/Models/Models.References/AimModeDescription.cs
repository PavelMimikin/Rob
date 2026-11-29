using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References;

public class AimModeDescription : EnumItem
{
	private static readonly Enum<AimModeDescription> _enum;

	public static ReadOnlyEnum<AimModeDescription> Enum => null;

	public bool ShouldUseLeftShoulderForCameraWhenAiming { get; }

	public static AimModeDescription Default => null;

	public static AimModeDescription ThirdPerson { get; }

	public static AimModeDescription FirstPerson { get; }

	private AimModeDescription(string id, bool shouldUseLeftShoulderForCameraWhenAiming)
		: base(null, 0)
	{
	}
}
