using System;
using UnityEngine.Categorization;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Rendering.UnifiedRayTracing
{
	[Serializable]
	[MovedFrom(true, "UnityEngine.Rendering.UnifiedRayTracing", "Unity.Rendering.LightTransport.Runtime", null)]
	[SupportedOnRenderPipeline(new Type[] { })]
	[CategoryInfo(Name = "R: Unified Ray Tracing", Order = 1000)]
	[HideInInspector]
	public sealed class RayTracingRenderPipelineResources : IRenderPipelineResources, IRenderPipelineGraphicsSettings
	{
		[SerializeField]
		[HideInInspector]
		private int m_Version;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private ComputeShader m_GeometryPoolKernels;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private ComputeShader m_CopyBuffer;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private ComputeShader m_CopyPositions;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private ComputeShader m_BitHistogram;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private ComputeShader m_BlockReducePart;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private ComputeShader m_BlockScan;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private ComputeShader m_BuildHlbvh;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private ComputeShader m_RestructureBvh;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private ComputeShader m_Scatter;

		public int version
		{
			get
			{
				return 0;
			}
		}

		public ComputeShader GeometryPoolKernels
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public ComputeShader CopyBuffer
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public ComputeShader CopyPositions
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public ComputeShader BitHistogram
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public ComputeShader BlockReducePart
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public ComputeShader BlockScan
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public ComputeShader BuildHlbvh
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public ComputeShader RestructureBvh
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public ComputeShader Scatter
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
