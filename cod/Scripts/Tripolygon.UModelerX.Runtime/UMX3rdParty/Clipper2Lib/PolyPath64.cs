using System.Runtime.CompilerServices;

namespace UMX3rdParty.Clipper2Lib
{
	[NullableContext(2)]
	[Nullable(0)]
	public class PolyPath64 : PolyPathBase
	{
		public Path64 Polygon { get; private set; }

		[Nullable(1)]
		public PolyPath64 this[int index]
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		public PolyPath64(PolyPathBase parent = null)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(1)]
		public override PolyPathBase AddChild(Path64 p)
		{
			return null;
		}

		[NullableContext(1)]
		public PolyPath64 Child(int index)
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
