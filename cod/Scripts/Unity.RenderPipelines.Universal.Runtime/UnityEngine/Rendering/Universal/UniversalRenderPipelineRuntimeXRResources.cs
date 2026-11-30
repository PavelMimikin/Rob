using System;
using UnityEngine.Categorization;

namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
	[CategoryInfo(Name = "R: Runtime XR", Order = 1000)]
	[HideInInspector]
	public class UniversalRenderPipelineRuntimeXRResources : IRenderPipelineResources, IRenderPipelineGraphicsSettings
	{
		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private Shader m_xrOcclusionMeshPS;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private Shader m_xrMirrorViewPS;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private Shader m_xrMotionVector;

		public int version
		{
			get
			{
				return 0;
			}
		}

		bool IRenderPipelineGraphicsSettings.isAvailableInPlayerBuild
		{
			get
			{
				return false;
			}
		}

		public Shader xrOcclusionMeshPS
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Shader xrMirrorViewPS
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Shader xrMotionVector
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		internal bool valid
		{
			get
			{
				return false;
			}
		}
	}
}
