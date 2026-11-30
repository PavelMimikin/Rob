using System;
using System.Collections.Generic;
using LODGroupQuality;
using UnityEngine;

namespace Utils.ReflectionProbes
{
	[Serializable]
	public class ReflectionProbesRendererRuntimeData
	{
		public MeshRenderer MeshRenderer;

		public List<int> MaterialIds;

		public MaterialInstanceProvider MaterialInstanceProvider;
	}
}
