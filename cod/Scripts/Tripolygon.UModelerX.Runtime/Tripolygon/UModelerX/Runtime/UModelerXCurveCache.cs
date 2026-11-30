using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	internal class UModelerXCurveCache : MonoBehaviour
	{
		public UModelerXCurveMesh[] items;

		public void Backup(HashSet<UModelerXCurveMesh> objs)
		{
		}

		public void Restore(HashSet<UModelerXCurveMesh> objs)
		{
		}

		public static UModelerXCurveCache Create()
		{
			return null;
		}

		public void Dispose()
		{
		}
	}
}
