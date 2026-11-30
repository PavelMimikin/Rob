using System.Runtime.CompilerServices;

namespace UMX3rdParty.Clipper2Lib
{
	[NullableContext(1)]
	[Nullable(0)]
	public class Clipper64 : ClipperBase
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal new void AddPath(Path64 path, PathType polytype, bool isOpen = false)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public new void AddReuseableData(ReuseableDataContainer64 reuseableData)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal new void AddPaths(Paths64 paths, PathType polytype, bool isOpen = false)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AddSubject(Paths64 paths)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AddOpenSubject(Paths64 paths)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AddClip(Paths64 paths)
		{
		}

		public bool Execute(ClipType clipType, FillRule fillRule, Paths64 solutionClosed, Paths64 solutionOpen)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool Execute(ClipType clipType, FillRule fillRule, Paths64 solutionClosed)
		{
			return false;
		}

		public bool Execute(ClipType clipType, FillRule fillRule, PolyTree64 polytree, Paths64 openPaths)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool Execute(ClipType clipType, FillRule fillRule, PolyTree64 polytree)
		{
			return false;
		}
	}
}
