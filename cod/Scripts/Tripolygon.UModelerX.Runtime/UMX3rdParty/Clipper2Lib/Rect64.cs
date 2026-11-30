using System.Runtime.CompilerServices;

namespace UMX3rdParty.Clipper2Lib
{
	public struct Rect64
	{
		public long left;

		public long top;

		public long right;

		public long bottom;

		public long Width
		{
			[IsReadOnly]
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public long Height
		{
			[IsReadOnly]
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public Rect64(long l, long t, long r, long b)
		{
			left = 0L;
			top = 0L;
			right = 0L;
			bottom = 0L;
		}

		public Rect64(bool isValid)
		{
			left = 0L;
			top = 0L;
			right = 0L;
			bottom = 0L;
		}

		public Rect64(Rect64 rec)
		{
			left = 0L;
			top = 0L;
			right = 0L;
			bottom = 0L;
		}

		[IsReadOnly]
		public bool IsEmpty()
		{
			return false;
		}

		[IsReadOnly]
		public bool IsValid()
		{
			return false;
		}

		[IsReadOnly]
		public Point64 MidPoint()
		{
			return default(Point64);
		}

		[IsReadOnly]
		public bool Contains(Point64 pt)
		{
			return false;
		}

		[IsReadOnly]
		public bool Contains(Rect64 rec)
		{
			return false;
		}

		[IsReadOnly]
		public bool Intersects(Rect64 rec)
		{
			return false;
		}

		[IsReadOnly]
		[NullableContext(1)]
		public Path64 AsPath()
		{
			return null;
		}
	}
}
