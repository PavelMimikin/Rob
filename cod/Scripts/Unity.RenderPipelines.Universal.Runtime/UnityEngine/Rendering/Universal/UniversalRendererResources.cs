using System;
using UnityEngine.Categorization;

namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
	[CategoryInfo(Name = "R: Universal Renderer Shaders", Order = 1000)]
	[HideInInspector]
	public class UniversalRendererResources : IRenderPipelineResources, IRenderPipelineGraphicsSettings
	{
		[SerializeField]
		[HideInInspector]
		private int m_Version;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private Shader m_CopyDepthPS;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private Shader m_CameraMotionVector;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private Shader m_StencilDeferredPS;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private Shader m_ClusterDeferred;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private Shader m_StencilDitherMaskSeedPS;

		[Header("Decal Renderer Feature Specific")]
		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private Shader m_DBufferClear;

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

		public Shader copyDepthPS
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Shader cameraMotionVector
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Shader stencilDeferredPS
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Shader clusterDeferred
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Shader stencilDitherMaskSeedPS
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Shader decalDBufferClear
		{
			get
			{
				return null;
			}
			set
			{
			}
		}
	}
}
