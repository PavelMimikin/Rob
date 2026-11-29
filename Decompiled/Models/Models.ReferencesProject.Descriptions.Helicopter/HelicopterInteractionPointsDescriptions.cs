using System.Numerics;
using Framework.Replication.Enum;
using Models.References.Helicopter;
using Models.References.Interact;

namespace Models.ReferencesProject.Descriptions.Helicopter;

public static class HelicopterInteractionPointsDescriptions
{
	private static Enum<HelicopterInteractionPointsDescription> _enum;

	public static HelicopterInteractionPointsDescription RomanovR22_1 { get; }

	public static HelicopterInteractionPointsDescription RomanovR8_1 { get; }

	public static HelicopterInteractionPointsDescription RomanovR8_2 { get; }

	public static HelicopterInteractionPointsDescription RomanovR8_3 { get; }

	public static HelicopterInteractionPointsDescription RomanovR8_4 { get; }

	public static HelicopterInteractionPointsDescription RomanovR8_5 { get; }

	private static Enum<HelicopterInteractionPointsDescription> EnumInstance => null;

	public static ReadOnlyEnum<HelicopterInteractionPointsDescription> Enum => null;

	private static HelicopterInteractionPointsDescription New(string id, Vector3 localInteractPoint, InteractDescription interactDescription, Vector3 trunkLocalInteractPoint, InteractDescription trunkInteractDescription)
	{
		return null;
	}
}
