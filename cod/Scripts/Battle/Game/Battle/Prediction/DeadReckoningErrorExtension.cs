using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Game.Battle.Prediction.References;
using Models.Timeline.Data.Internal;

namespace Game.Battle.Prediction
{
	public static class DeadReckoningErrorExtension
	{
		public static DeadReckoningErrorType CalculateErrorType([In][IsReadOnly] ref Vector3 lastPosition, [In][IsReadOnly] ref Quaternion lastOrientation, [In][IsReadOnly] ref Vector3 lastLinearVelocity, [In][IsReadOnly] ref Vector3 lastAngularVelocity, [In][IsReadOnly] ref Vector3 newPosition, [In][IsReadOnly] ref Quaternion newOrientation, [In][IsReadOnly] ref Vector3 newLinearVelocity, [In][IsReadOnly] ref Vector3 newAngularVelocity)
		{
			return DeadReckoningErrorType.Small;
		}

		public static DeadReckoningErrorType CalculateErrorType([In][IsReadOnly] ref PhysicsBodyTimelineData lastData, [In][IsReadOnly] ref PhysicsBodyTimelineData newData)
		{
			return DeadReckoningErrorType.Small;
		}

		public static DeadReckoningErrorType CalculateErrorTypeForVelocities([In][IsReadOnly] ref Vector3 lastLinearVelocity, [In][IsReadOnly] ref Vector3 lastAngularVelocity, [In][IsReadOnly] ref Vector3 newLinearVelocity, [In][IsReadOnly] ref Vector3 newAngularVelocity)
		{
			return DeadReckoningErrorType.Small;
		}

		public static void ConvertErrorToErrorValues([In][IsReadOnly] ref Vector3 positionError, [In][IsReadOnly] ref Quaternion orientationError, [In][IsReadOnly] ref Vector3 linearVelocityError, [In][IsReadOnly] ref Vector3 angularVelocityError, out float positionErrorValue, out float orientationErrorValue, out float linearVelocityErrorValue, out float angularVelocityErrorValue)
		{
			positionErrorValue = default(float);
			orientationErrorValue = default(float);
			linearVelocityErrorValue = default(float);
			angularVelocityErrorValue = default(float);
		}
	}
}
