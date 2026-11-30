using System;
using UnityEngine.Categorization;

namespace UnityEngine.Rendering
{
	[Serializable]
	[SupportedOnRenderPipeline(new Type[] { })]
	[CategoryInfo(Name = "R: GPU Resident Drawers", Order = 1000)]
	[HideInInspector]
	internal class GPUResidentDrawerResources : IRenderPipelineResources, IRenderPipelineGraphicsSettings
	{
		public enum Version
		{
			Initial = 0,
			Count = 1,
			Latest = 0
		}

		[SerializeField]
		[HideInInspector]
		private Version m_Version;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private ComputeShader m_InstanceDataBufferCopyKernels;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private ComputeShader m_InstanceDataBufferUploadKernels;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private ComputeShader m_TransformUpdaterKernels;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		public ComputeShader m_WindDataUpdaterKernels;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private ComputeShader m_OccluderDepthPyramidKernels;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private ComputeShader m_InstanceOcclusionCullingKernels;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private ComputeShader m_OcclusionCullingDebugKernels;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private Shader m_DebugOcclusionTestPS;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private Shader m_DebugOccluderPS;

		int IRenderPipelineGraphicsSettings.version
		{
			get
			{
				return 0;
			}
		}

		public ComputeShader instanceDataBufferCopyKernels
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public ComputeShader instanceDataBufferUploadKernels
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public ComputeShader transformUpdaterKernels
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public ComputeShader windDataUpdaterKernels
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public ComputeShader occluderDepthPyramidKernels
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public ComputeShader instanceOcclusionCullingKernels
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public ComputeShader occlusionCullingDebugKernels
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Shader debugOcclusionTestPS
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Shader debugOccluderPS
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
