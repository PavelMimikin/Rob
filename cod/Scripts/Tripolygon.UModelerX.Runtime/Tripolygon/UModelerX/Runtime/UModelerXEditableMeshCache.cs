using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[AddComponentMenu(null)]
	internal class UModelerXEditableMeshCache : MonoBehaviour
	{
		public UModelerXEditableMesh[] items;

		public List<SourceMesh> sourceMeshes;

		public UModelerXHotspot lastHotspotLayout;

		public void Backup(HashSet<UModelerXEditableMesh> objs, UModelerXHotspot hotspotLayout)
		{
		}

		public void Restore(HashSet<UModelerXEditableMesh> objs, ref UModelerXHotspot activeLayout)
		{
		}

		public static UModelerXEditableMeshCache Create()
		{
			return null;
		}

		public void Dispose()
		{
		}
	}
}
