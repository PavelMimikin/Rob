using Framework.Replication.Enum;
using Models.References.SecurityPanel;

namespace Models.ReferencesProject.Descriptions.SecurityPanel;

public static class SecurityPanelDescriptions
{
	private static readonly Enum<SecurityPanelDescription> _enum;

	public static ReadOnlyEnum<SecurityPanelDescription> Enum => null;

	public static SecurityPanelDescription Panel0 { get; }

	public static SecurityPanelDescription CamControl_01 { get; }

	private static SecurityPanelDescription New(string id, long repairTime, long hackTime)
	{
		return null;
	}
}
