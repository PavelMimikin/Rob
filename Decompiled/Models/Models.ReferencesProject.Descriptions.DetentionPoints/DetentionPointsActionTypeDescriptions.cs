using Framework.Replication.Enum;
using Models.References.DetentionPoints;

namespace Models.ReferencesProject.Descriptions.DetentionPoints;

public static class DetentionPointsActionTypeDescriptions
{
	private static readonly Enum<DetentionPointsActionTypeDescription> _enum;

	public static ReadOnlyEnum<DetentionPointsActionTypeDescription> Enum => null;

	public static DetentionPointsActionTypeDescription KnockdownCopWithArrestingState { get; }

	public static DetentionPointsActionTypeDescription KnockdownRobberWithSurrenderState { get; }

	public static DetentionPointsActionTypeDescription KnockdownRobber { get; }

	public static DetentionPointsActionTypeDescription KnockdownCitizenByCop { get; }

	public static DetentionPointsActionTypeDescription KnockdownCitizenByCitizen { get; }

	public static DetentionPointsActionTypeDescription KnockdownCopByCop { get; }

	public static DetentionPointsActionTypeDescription KnockdownCopByCitizen { get; }

	public static DetentionPointsActionTypeDescription BreakCollider { get; }

	public static DetentionPointsActionTypeDescription BlockEntitiesWithVehicle { get; }

	private static DetentionPointsActionTypeDescription New(string id, int detentionPoints)
	{
		return null;
	}
}
