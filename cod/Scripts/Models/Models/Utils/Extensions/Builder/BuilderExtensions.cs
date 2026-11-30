using System.Collections.Generic;
using System.Numerics;
using Models.References.Builder;
using Models.References.Location;

namespace Models.Utils.Extensions.Builder
{
	public static class BuilderExtensions
	{
		public static OrientedPoint BuildOrientedPoint(PlotConstructionSlotDescription plotConstructionSlotDescription, Vector3 worldPosition, Quaternion worldOrientation)
		{
			return null;
		}

		public static OrientedPoint BuildOrientedPoint(OrientedPoint point, Vector3 worldPosition, Quaternion worldOrientation)
		{
			return null;
		}

		public static OrientedPoint BuildOrientedPoint(Vector3 position, Quaternion orientation, Vector3 worldPosition, Quaternion worldOrientation)
		{
			return null;
		}

		public static IReadOnlyList<Vector3> ToPositions(this IReadOnlyList<OrientedPoint> orientedPoints)
		{
			return null;
		}
	}
}
