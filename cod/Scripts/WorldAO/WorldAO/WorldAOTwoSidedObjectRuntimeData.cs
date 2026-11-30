using System;
using System.Collections.Generic;
using LODGroupQuality;
using UnityEngine;

namespace WorldAO
{
	[Serializable]
	public class WorldAOTwoSidedObjectRuntimeData
	{
		public List<MeshRenderer> MeshRenderers;

		public MaterialInstanceProvider MaterialInstanceProvider;
	}
}
