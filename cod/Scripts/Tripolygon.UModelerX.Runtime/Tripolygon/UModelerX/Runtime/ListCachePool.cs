using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public static class ListCachePool
	{
		private static Queue<List<int>> queueIDTypeList;

		public static List<int> Get()
		{
			return null;
		}

		public static void Release(List<int> idTypeList)
		{
		}
	}
}
