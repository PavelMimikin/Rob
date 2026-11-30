using Models.References.Location;

namespace Models.Models.LocationBounds
{
	public class LocationBoundsModel
	{
		private readonly int _minX;

		private readonly int _maxX;

		private readonly int _minY;

		private readonly int _maxY;

		private readonly int _minZ;

		private readonly int _maxZ;

		public int MinX
		{
			get
			{
				return 0;
			}
		}

		public int MaxX
		{
			get
			{
				return 0;
			}
		}

		public int MinY
		{
			get
			{
				return 0;
			}
		}

		public int MaxY
		{
			get
			{
				return 0;
			}
		}

		public int MinZ
		{
			get
			{
				return 0;
			}
		}

		public int MaxZ
		{
			get
			{
				return 0;
			}
		}

		public LocationBoundsModel(LocationSpatialDescription locationSpatialProperties)
		{
		}

		public int GetX(float value)
		{
			return 0;
		}

		public int GetY(float value)
		{
			return 0;
		}

		public int GetZ(float value)
		{
			return 0;
		}

		private int Get(int min, int max, float value)
		{
			return 0;
		}
	}
}
