using System.Runtime.CompilerServices;

namespace UMX3rdParty.Clipper2Lib
{
	public struct PointD
	{
		public double x;

		public double y;

		public int vertexIndex;

		public PointD(PointD pt)
		{
			x = 0.0;
			y = 0.0;
			vertexIndex = 0;
		}

		public PointD(Point64 pt)
		{
			x = 0.0;
			y = 0.0;
			vertexIndex = 0;
		}

		public PointD(PointD pt, double scale)
		{
			x = 0.0;
			y = 0.0;
			vertexIndex = 0;
		}

		public PointD(Point64 pt, double scale)
		{
			x = 0.0;
			y = 0.0;
			vertexIndex = 0;
		}

		public PointD(long x, long y)
		{
			this.x = 0.0;
			this.y = 0.0;
			vertexIndex = 0;
		}

		public PointD(double x, double y, int index = -1)
		{
			this.x = 0.0;
			this.y = 0.0;
			vertexIndex = 0;
		}

		[IsReadOnly]
		[NullableContext(1)]
		public string ToString(int precision = 2)
		{
			return null;
		}

		public static bool operator ==(PointD lhs, PointD rhs)
		{
			return false;
		}

		public static bool operator !=(PointD lhs, PointD rhs)
		{
			return false;
		}

		[IsReadOnly]
		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public void Negate()
		{
		}

		[IsReadOnly]
		public override int GetHashCode()
		{
			return 0;
		}
	}
}
