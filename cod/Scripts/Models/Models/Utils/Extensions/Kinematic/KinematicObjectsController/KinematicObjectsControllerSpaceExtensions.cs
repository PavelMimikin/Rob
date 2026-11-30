using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.MathUtils;
using Models.References.Interact;
using Models.References.KinematicObject;

namespace Models.Utils.Extensions.Kinematic.KinematicObjectsController
{
	public static class KinematicObjectsControllerSpaceExtensions
	{
		public static KinematicObjectsControllerDescription RecalculateFromPlotSpaceToLocationSpace(KinematicObjectsControllerDescription plotDescription, [In][IsReadOnly] ref Vector3 plotPosition, [In][IsReadOnly] ref Quaternion plotOrientation)
		{
			return null;
		}

		private static InteractDescription DistantInteractDescriptionToLocationSpace(InteractDescription plotInteractDescription, [In][IsReadOnly] ref Vector3 plotPosition, [In][IsReadOnly] ref Quaternion plotOrientation)
		{
			return null;
		}

		private static OBB[] DistantAreasToOBBArray(IReadOnlyList<OBB> distantAreas, [In][IsReadOnly] ref Vector3 plotPosition, [In][IsReadOnly] ref Quaternion plotOrientation)
		{
			return null;
		}
	}
}
