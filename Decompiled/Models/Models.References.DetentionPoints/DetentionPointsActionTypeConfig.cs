using System;
using References.Attributes;

namespace Models.References.DetentionPoints;

[BinarySerializable]
public class DetentionPointsActionTypeConfig
{
	public Func<DetentionPointsActionTypeDescription> KnockdownCopWithArrestingStateFunc { get; }

	public DetentionPointsActionTypeDescription KnockdownCopWithArrestingState => null;

	public Func<DetentionPointsActionTypeDescription> KnockdownRobberWithSurrenderStateFunc { get; }

	public DetentionPointsActionTypeDescription KnockdownRobberWithSurrenderState => null;

	public Func<DetentionPointsActionTypeDescription> KnockdownRobberFunc { get; }

	public DetentionPointsActionTypeDescription KnockdownRobber => null;

	public Func<DetentionPointsActionTypeDescription> KnockdownCitizenByCopFunc { get; }

	public DetentionPointsActionTypeDescription KnockdownCitizenByCop => null;

	public Func<DetentionPointsActionTypeDescription> KnockdownCitizenByCitizenFunc { get; }

	public DetentionPointsActionTypeDescription KnockdownCitizenByCitizen => null;

	public Func<DetentionPointsActionTypeDescription> KnockdownCopByCopFunc { get; }

	public DetentionPointsActionTypeDescription KnockdownCopByCop => null;

	public Func<DetentionPointsActionTypeDescription> KnockdownCopByCitizenFunc { get; }

	public DetentionPointsActionTypeDescription KnockdownCopByCitizen => null;

	public Func<DetentionPointsActionTypeDescription> BreakColliderFunc { get; }

	public DetentionPointsActionTypeDescription BreakCollider => null;

	public Func<DetentionPointsActionTypeDescription> BlockEntitiesWithVehicleFunc { get; }

	public DetentionPointsActionTypeDescription BlockEntitiesWithVehicle => null;

	public DetentionPointsActionTypeConfig(Func<DetentionPointsActionTypeDescription> knockdownCopWithArrestingStateFunc, Func<DetentionPointsActionTypeDescription> knockdownRobberWithSurrenderStateFunc, Func<DetentionPointsActionTypeDescription> knockdownRobberFunc, Func<DetentionPointsActionTypeDescription> knockdownCitizenByCopFunc, Func<DetentionPointsActionTypeDescription> knockdownCitizenByCitizenFunc, Func<DetentionPointsActionTypeDescription> knockdownCopByCopFunc, Func<DetentionPointsActionTypeDescription> knockdownCopByCitizenFunc, Func<DetentionPointsActionTypeDescription> breakColliderFunc, Func<DetentionPointsActionTypeDescription> blockEntitiesWithVehicleFunc)
	{
	}
}
