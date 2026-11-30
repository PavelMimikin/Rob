using System;
using Models.References.Location;

namespace Models.Models.HoldingCellSpawnPoint
{
	public class HoldingCellSpawnPointModel
	{
		private readonly ReadOnlyMemory<OrientedPoint> _points;

		private int _nextIndex;

		public HoldingCellSpawnPointModel(ReadOnlyMemory<OrientedPoint> points)
		{
		}

		public OrientedPoint GetNextPoint()
		{
			return null;
		}
	}
}
