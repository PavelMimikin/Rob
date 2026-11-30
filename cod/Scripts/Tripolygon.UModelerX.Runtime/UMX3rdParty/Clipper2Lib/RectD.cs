using System.Runtime.CompilerServices;

namespace UMX3rdParty.Clipper2Lib
{
	public struct RectD
	{
		public double left;

		public double top;

		public double right;

		public double bottom;

		public double Width
		{
			[IsReadOnly]
			get
			{
				return 0.0;
			}
			set
			{
			}
		}

		public double Height
		{
			[IsReadOnly]
			get
			{
				return 0.0;
			}
			set
			{
			}
		}

		public RectD(double l, double t, double r, double b)
		{
			left = 0.0;
			top = 0.0;
			right = 0.0;
			bottom = 0.0;
		}

		public RectD(RectD rec)
		{
			left = 0.0;
			top = 0.0;
			right = 0.0;
			bottom = 0.0;
		}

		public RectD(bool isValid)
		{
			left = 0.0;
			top = 0.0;
			right = 0.0;
			bottom = 0.0;
		}

		[IsReadOnly]
		public bool IsEmpty()
		{
			return false;
		}

		[IsReadOnly]
		public PointD MidPoint()
		{
			return default(PointD);
		}

		[IsReadOnly]
		public bool Contains(PointD pt)
		{
			return false;
		}

		[IsReadOnly]
		public bool Contains(RectD rec)
		{
			return false;
		}

		[IsReadOnly]
		public bool Intersects(RectD rec)
		{
			return false;
		}

		[IsReadOnly]
		[NullableContext(1)]
		public PathD AsPath()
		{
			return null;
		}
	}
}
