using System.Numerics;
using Game.Battle.Prediction.References;
using Models.Timeline.Data.Internal;

namespace Game.Battle.Prediction;

public static class DeadReckoningErrorExtension
{
	public static DeadReckoningErrorType CalculateErrorType(in Vector3 lastPosition, in Quaternion lastOrientation, in Vector3 lastLinearVelocity, in Vector3 lastAngularVelocity, in Vector3 newPosition, in Quaternion newOrientation, in Vector3 newLinearVelocity, in Vector3 newAngularVelocity)
	{
		return DeadReckoningErrorType.Small;
	}

	public static DeadReckoningErrorType CalculateErrorType(in PhysicsBodyTimelineData lastData, in PhysicsBodyTimelineData newData)
	{
		return DeadReckoningErrorType.Small;
	}

	public static DeadReckoningErrorType CalculateErrorTypeForVelocities(in Vector3 lastLinearVelocity, in Vector3 lastAngularVelocity, in Vector3 newLinearVelocity, in Vector3 newAngularVelocity)
	{
		return DeadReckoningErrorType.Small;
	}

	public static void ConvertErrorToErrorValues(in Vector3 positionError, in Quaternion orientationError, in Vector3 linearVelocityError, in Vector3 angularVelocityError, out float positionErrorValue, out float orientationErrorValue, out float linearVelocityErrorValue, out float angularVelocityErrorValue)
	{
		positionErrorValue = default;
		orientationErrorValue = default;
		linearVelocityErrorValue = default;
		angularVelocityErrorValue = default;
	}
}
