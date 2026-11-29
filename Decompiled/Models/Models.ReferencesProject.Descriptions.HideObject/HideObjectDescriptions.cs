using System.Numerics;
using Framework.Replication.Enum;
using Models.References.HideObject;

namespace Models.ReferencesProject.Descriptions.HideObject;

public static class HideObjectDescriptions
{
	private static readonly Enum<HideObjectDescription> _enum;

	public static ReadOnlyEnum<HideObjectDescription> Enum => null;

	public static HideObjectDescription Box0 { get; }

	public static HideObjectDescription CupboardHide_01 { get; }

	public static HideObjectDescription CupboardHide_02 { get; }

	public static HideObjectDescription CupboardHide_03 { get; }

	public static HideObjectDescription Toilet_01 { get; }

	private static HideObjectDescription New(string id, long hideTime, long checkTime, Vector3 hideOutPosition, Vector3 hideInPosition)
	{
		return null;
	}
}
