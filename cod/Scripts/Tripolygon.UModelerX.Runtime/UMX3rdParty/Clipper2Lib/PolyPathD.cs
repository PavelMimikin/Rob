using System.Runtime.CompilerServices;

namespace UMX3rdParty.Clipper2Lib
{
	[NullableContext(2)]
	[Nullable(0)]
	public class PolyPathD : PolyPathBase
	{
		internal double Scale { get; set; }

		public PathD Polygon { get; private set; }

		[IndexerName("Child")]
		[Nullable(1)]
		public PolyPathD this[int index]
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		public PolyPathD(PolyPathBase parent = null)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(1)]
		public override PolyPathBase AddChild(Path64 p)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(1)]
		public PolyPathBase AddChild(PathD p)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public double Area()
		{
			return 0.0;
		}
	}
}
