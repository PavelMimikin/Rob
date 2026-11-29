using System.Collections.Generic;
using System.Numerics;
using Models.MathUtils;
using Models.References.Interact;
using Models.References.KinematicObject;

namespace Models.Utils.Extensions.Kinematic.KinematicObjectsController;

public static class KinematicObjectsControllerSpaceExtensions
{
	public static KinematicObjectsControllerDescription RecalculateFromPlotSpaceToLocationSpace(KinematicObjectsControllerDescription plotDescription, in Vector3 plotPosition, in Quaternion plotOrientation)
	{
		return null;
	}

	private static InteractDescription DistantInteractDescriptionToLocationSpace(InteractDescription plotInteractDescription, in Vector3 plotPosition, in Quaternion plotOrientation)
	{
		return null;
	}

	private static OBB[] DistantAreasToOBBArray(IReadOnlyList<OBB> distantAreas, in Vector3 plotPosition, in Quaternion plotOrientation)
	{
		return null;
	}
}
