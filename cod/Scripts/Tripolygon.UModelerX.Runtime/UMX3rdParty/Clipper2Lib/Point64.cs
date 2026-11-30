using System.Runtime.CompilerServices;

namespace UMX3rdParty.Clipper2Lib
{
	public struct Point64
	{
		public long X;

		public long Y;

		public int vertexIndex;

		public Point64(Point64 pt)
		{
			X = 0L;
			Y = 0L;
			vertexIndex = 0;
		}

		public Point64(long x, long y, int vertexIndex = -1, int loopIndex = -1)
		{
			X = 0L;
			Y = 0L;
			this.vertexIndex = 0;
		}

		public Point64(double x, double y, int vertexIndex = -1, int loopIndex = -1)
		{
			X = 0L;
			Y = 0L;
			this.vertexIndex = 0;
		}

		public Point64(PointD pt)
		{
			X = 0L;
			Y = 0L;
			vertexIndex = 0;
		}

		public Point64(Point64 pt, double scale)
		{
			X = 0L;
			Y = 0L;
			vertexIndex = 0;
		}

		public Point64(PointD pt, double scale)
		{
			X = 0L;
			Y = 0L;
			vertexIndex = 0;
		}

		public static bool operator ==(Point64 lhs, Point64 rhs)
		{
			return false;
		}

		public static bool operator !=(Point64 lhs, Point64 rhs)
		{
			return false;
		}

		public static Point64 operator +(Point64 lhs, Point64 rhs)
		{
			return default(Point64);
		}

		public static Point64 operator -(Point64 lhs, Point64 rhs)
		{
			return default(Point64);
		}

		[IsReadOnly]
		[NullableContext(1)]
		public override string ToString()
		{
			return null;
		}

		[IsReadOnly]
		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		[IsReadOnly]
		public override int GetHashCode()
		{
			return 0;
		}
	}
}
