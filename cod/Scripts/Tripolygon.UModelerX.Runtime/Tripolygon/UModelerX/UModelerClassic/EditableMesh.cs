using System;
using System.Collections.Generic;
using UnityEngine.Serialization;

namespace Tripolygon.UModelerX.UModelerClassic
{
	[Serializable]
	public class EditableMesh
	{
		public int editMeshVersion;

		[FormerlySerializedAs("main_polygons_")]
		public List<SimplePolygon> mainPolygons_;

		public byte[] mainPolygonsStream;

		[FormerlySerializedAs("sub_polygons_")]
		public List<SimplePolygon> subPolygons_;

		[FormerlySerializedAs("smoothing_groups")]
		[FormerlySerializedAs("smoothingGroups")]
		public SmoothingGroupManager smoothingGroups_;

		[FormerlySerializedAs("uvIslandManager")]
		public UVIslandManager uvIslandManager_;

		[FormerlySerializedAs("polygonGroupManager")]
		public PolygonGroupManager polygonGroupManager_;

		public ulong activePolygonGroupId;

		public int EditMeshVersion
		{
			get
			{
				return 0;
			}
		}

		public void AfterDeserialize()
		{
		}
	}
}
