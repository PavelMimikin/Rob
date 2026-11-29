using System.Collections.Generic;
using Tripolygon.UModelerX.Runtime;

namespace UMX3rdParty.Clipper2Lib;

public static class ClipeerIntersect
{
	public static Dictionary<Vector2Long, int> intersectVetexIndex;

	public static Dictionary<Vector2Long, int> alreadyVetexIndex;

	public static Dictionary<int, Vector2Long> vetexIndexIntersect;

	public static int newIndex;

	public static bool DetectIntersect;

	public static void IndexClear()
	{
	}

	public static void AddVertex(int vertexID, Vector2Long vector2Long)
	{
	}

	public static void AddAlreadyVertex(int vertexID, Vector2Long vector2Long)
	{
	}

	public static int GetIndex(Vector2Long vector2Long)
	{
		return 0;
	}
}
