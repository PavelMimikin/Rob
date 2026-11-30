using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace UMX3rdParty.Clipper2Lib
{
	[NullableContext(1)]
	[Nullable(0)]
	public static class Clipper
	{
		private static Rect64 invalidRect64;

		private static RectD invalidRectD;

		public static Rect64 InvalidRect64
		{
			get
			{
				return default(Rect64);
			}
		}

		public static RectD InvalidRectD
		{
			get
			{
				return default(RectD);
			}
		}

		public static Paths64 Intersect(Paths64 subject, Paths64 clip, FillRule fillRule)
		{
			return null;
		}

		public static PathsD Intersect(PathsD subject, PathsD clip, FillRule fillRule, int precision = 2)
		{
			return null;
		}

		public static Paths64 Union(Paths64 subject, FillRule fillRule)
		{
			return null;
		}

		public static Paths64 Union(Paths64 subject, Paths64 clip, FillRule fillRule)
		{
			return null;
		}

		public static PathsD Union(PathsD subject, FillRule fillRule)
		{
			return null;
		}

		public static PathsD Union(PathsD subject, PathsD clip, FillRule fillRule, int precision = 2)
		{
			return null;
		}

		public static Paths64 Difference(Paths64 subject, Paths64 clip, FillRule fillRule)
		{
			return null;
		}

		public static PathsD Difference(PathsD subject, PathsD clip, FillRule fillRule, int precision = 2)
		{
			return null;
		}

		public static Paths64 Xor(Paths64 subject, Paths64 clip, FillRule fillRule)
		{
			return null;
		}

		public static PathsD Xor(PathsD subject, PathsD clip, FillRule fillRule, int precision = 2)
		{
			return null;
		}

		[NullableContext(2)]
		public static Paths64 BooleanOp(ClipType clipType, Paths64 subject, Paths64 clip, FillRule fillRule)
		{
			return null;
		}

		[NullableContext(2)]
		public static void BooleanOp(ClipType clipType, Paths64 subject, Paths64 clip, [Nullable(1)] PolyTree64 polytree, FillRule fillRule)
		{
		}

		public static PathsD BooleanOp(ClipType clipType, PathsD subject, [Nullable(2)] PathsD clip, FillRule fillRule, int precision = 2)
		{
			return null;
		}

		[NullableContext(2)]
		public static void BooleanOp(ClipType clipType, PathsD subject, PathsD clip, [Nullable(1)] PolyTreeD polytree, FillRule fillRule, int precision = 2)
		{
		}

		public static Paths64 InflatePaths(Paths64 paths, double delta, JoinType joinType, EndType endType, double miterLimit = 2.0)
		{
			return null;
		}

		public static PathsD InflatePaths(PathsD paths, double delta, JoinType joinType, EndType endType, double miterLimit = 2.0, int precision = 2)
		{
			return null;
		}

		public static Paths64 RectClip(Rect64 rect, Paths64 paths)
		{
			return null;
		}

		public static Paths64 RectClip(Rect64 rect, Path64 path)
		{
			return null;
		}

		public static PathsD RectClip(RectD rect, PathsD paths, int precision = 2)
		{
			return null;
		}

		public static PathsD RectClip(RectD rect, PathD path, int precision = 2)
		{
			return null;
		}

		public static Paths64 RectClipLines(Rect64 rect, Paths64 paths)
		{
			return null;
		}

		public static Paths64 RectClipLines(Rect64 rect, Path64 path)
		{
			return null;
		}

		public static PathsD RectClipLines(RectD rect, PathsD paths, int precision = 2)
		{
			return null;
		}

		public static PathsD RectClipLines(RectD rect, PathD path, int precision = 2)
		{
			return null;
		}

		public static Paths64 MinkowskiSum(Path64 pattern, Path64 path, bool isClosed)
		{
			return null;
		}

		public static PathsD MinkowskiSum(PathD pattern, PathD path, bool isClosed)
		{
			return null;
		}

		public static Paths64 MinkowskiDiff(Path64 pattern, Path64 path, bool isClosed)
		{
			return null;
		}

		public static PathsD MinkowskiDiff(PathD pattern, PathD path, bool isClosed)
		{
			return null;
		}

		public static double Area(Path64 path)
		{
			return 0.0;
		}

		public static double Area(Paths64 paths)
		{
			return 0.0;
		}

		public static double Area(PathD path)
		{
			return 0.0;
		}

		public static double Area(PathsD paths)
		{
			return 0.0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsPositive(Path64 poly)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsPositive(PathD poly)
		{
			return false;
		}

		public static string Path64ToString(Path64 path)
		{
			return null;
		}

		public static string Paths64ToString(Paths64 paths)
		{
			return null;
		}

		public static string PathDToString(PathD path)
		{
			return null;
		}

		public static string PathsDToString(PathsD paths)
		{
			return null;
		}

		public static Path64 OffsetPath(Path64 path, long dx, long dy)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Point64 ScalePoint64(Point64 pt, double scale)
		{
			return default(Point64);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static PointD ScalePointD(Point64 pt, double scale)
		{
			return default(PointD);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Rect64 ScaleRect(RectD rec, double scale)
		{
			return default(Rect64);
		}

		public static Path64 ScalePath(Path64 path, double scale)
		{
			return null;
		}

		public static Paths64 ScalePaths(Paths64 paths, double scale)
		{
			return null;
		}

		public static PathD ScalePath(PathD path, double scale)
		{
			return null;
		}

		public static PathsD ScalePaths(PathsD paths, double scale)
		{
			return null;
		}

		public static Path64 ScalePath64(PathD path, double scale)
		{
			return null;
		}

		public static Paths64 ScalePaths64(PathsD paths, double scale)
		{
			return null;
		}

		public static PathD ScalePathD(Path64 path, double scale)
		{
			return null;
		}

		public static PathsD ScalePathsD(Paths64 paths, double scale)
		{
			return null;
		}

		public static Path64 Path64(PathD path)
		{
			return null;
		}

		public static Paths64 Paths64(PathsD paths)
		{
			return null;
		}

		public static PathsD PathsD(Paths64 paths)
		{
			return null;
		}

		public static PathD PathD(Path64 path)
		{
			return null;
		}

		public static Path64 TranslatePath(Path64 path, long dx, long dy)
		{
			return null;
		}

		public static Paths64 TranslatePaths(Paths64 paths, long dx, long dy)
		{
			return null;
		}

		public static PathD TranslatePath(PathD path, double dx, double dy)
		{
			return null;
		}

		public static PathsD TranslatePaths(PathsD paths, double dx, double dy)
		{
			return null;
		}

		public static Path64 ReversePath(Path64 path)
		{
			return null;
		}

		public static PathD ReversePath(PathD path)
		{
			return null;
		}

		public static Paths64 ReversePaths(Paths64 paths)
		{
			return null;
		}

		public static PathsD ReversePaths(PathsD paths)
		{
			return null;
		}

		public static Rect64 GetBounds(Path64 path)
		{
			return default(Rect64);
		}

		public static Rect64 GetBounds(Paths64 paths)
		{
			return default(Rect64);
		}

		public static RectD GetBounds(PathD path)
		{
			return default(RectD);
		}

		public static RectD GetBounds(PathsD paths)
		{
			return default(RectD);
		}

		public static Path64 MakePath(int[] arr)
		{
			return null;
		}

		public static Path64 MakePath(long[] arr)
		{
			return null;
		}

		public static PathD MakePath(double[] arr)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static double Sqr(double val)
		{
			return 0.0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static double Sqr(long val)
		{
			return 0.0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static double DistanceSqr(Point64 pt1, Point64 pt2)
		{
			return 0.0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Point64 MidPoint(Point64 pt1, Point64 pt2)
		{
			return default(Point64);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static PointD MidPoint(PointD pt1, PointD pt2)
		{
			return default(PointD);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void InflateRect(ref Rect64 rec, int dx, int dy)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void InflateRect(ref RectD rec, double dx, double dy)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool PointsNearEqual(PointD pt1, PointD pt2, double distanceSqrd)
		{
			return false;
		}

		public static PathD StripNearDuplicates(PathD path, double minEdgeLenSqrd, bool isClosedPath)
		{
			return null;
		}

		public static Path64 StripDuplicates(Path64 path, bool isClosedPath)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void AddPolyNodeToPaths(PolyPath64 polyPath, Paths64 paths)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Paths64 PolyTreeToPaths64(PolyTree64 polyTree)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddPolyNodeToPathsD(PolyPathD polyPath, PathsD paths)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static PathsD PolyTreeToPathsD(PolyTreeD polyTree)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static double PerpendicDistFromLineSqrd(PointD pt, PointD line1, PointD line2)
		{
			return 0.0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static double PerpendicDistFromLineSqrd(Point64 pt, Point64 line1, Point64 line2)
		{
			return 0.0;
		}

		internal static void RDP(Path64 path, int begin, int end, double epsSqrd, List<bool> flags)
		{
		}

		public static Path64 RamerDouglasPeucker(Path64 path, double epsilon)
		{
			return null;
		}

		public static Paths64 RamerDouglasPeucker(Paths64 paths, double epsilon)
		{
			return null;
		}

		internal static void RDP(PathD path, int begin, int end, double epsSqrd, List<bool> flags)
		{
		}

		public static PathD RamerDouglasPeucker(PathD path, double epsilon)
		{
			return null;
		}

		public static PathsD RamerDouglasPeucker(PathsD paths, double epsilon)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static int GetNext(int current, int high, ref bool[] flags)
		{
			return 0;
		}

		private static int GetPrior(int current, int high, ref bool[] flags)
		{
			return 0;
		}

		public static Path64 SimplifyPath(Path64 path, double epsilon, bool isClosedPath = true)
		{
			return null;
		}

		public static Paths64 SimplifyPaths(Paths64 paths, double epsilon, bool isClosedPaths = true)
		{
			return null;
		}

		public static PathD SimplifyPath(PathD path, double epsilon, bool isClosedPath = true)
		{
			return null;
		}

		public static PathsD SimplifyPaths(PathsD paths, double epsilon, bool isClosedPath = true)
		{
			return null;
		}

		public static Path64 TrimCollinear(Path64 path, bool isOpen = false)
		{
			return null;
		}

		public static PathD TrimCollinear(PathD path, int precision, bool isOpen = false)
		{
			return null;
		}

		public static PointInPolygonResult PointInPolygon(Point64 pt, Path64 polygon)
		{
			return PointInPolygonResult.IsOn;
		}

		public static PointInPolygonResult PointInPolygon(PointD pt, PathD polygon, int precision = 2)
		{
			return PointInPolygonResult.IsOn;
		}

		public static Path64 Ellipse(Point64 center, double radiusX, double radiusY = 0.0, int steps = 0)
		{
			return null;
		}

		public static PathD Ellipse(PointD center, double radiusX, double radiusY = 0.0, int steps = 0)
		{
			return null;
		}

		private static void ShowPolyPathStructure(PolyPath64 pp, int level)
		{
		}

		public static void ShowPolyTreeStructure(PolyTree64 polytree)
		{
		}

		private static void ShowPolyPathStructure(PolyPathD pp, int level)
		{
		}

		public static void ShowPolyTreeStructure(PolyTreeD polytree)
		{
		}
	}
}
