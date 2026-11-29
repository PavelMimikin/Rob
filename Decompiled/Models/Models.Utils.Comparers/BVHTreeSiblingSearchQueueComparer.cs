using System.Collections.Generic;

namespace Models.Utils.Comparers;

public class BVHTreeSiblingSearchQueueComparer : IComparer<(int, float)>
{
	public int Compare((int, float) x, (int, float) y)
	{
		return 0;
	}
}
