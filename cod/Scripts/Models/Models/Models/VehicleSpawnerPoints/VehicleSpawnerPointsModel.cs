using System;
using System.Collections.Generic;
using System.Numerics;
using Models.References.Location;

namespace Models.Models.VehicleSpawnerPoints
{
	public class VehicleSpawnerPointsModel
	{
		private readonly IReadOnlyList<OrientedPoint> _pointsTransforms;

		private int _pointIndex;

		public VehicleSpawnerPointsModel(IReadOnlyList<OrientedPoint> pointsTransforms)
		{
		}

		public ValueTuple<Vector3, Quaternion> GetPositionAndOrientation()
		{
			return default(ValueTuple<Vector3, Quaternion>);
		}
	}
}
