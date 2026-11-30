using System;
using System.ComponentModel;

namespace UnityEngine.Rendering.RenderGraphModule.Util
{
	[Serializable]
	[HideInInspector]
	[Category("Resources/Render Graph Helper Function Resources")]
	[SupportedOnRenderPipeline(new Type[] { })]
	internal class RenderGraphUtilsResources : IRenderPipelineResources, IRenderPipelineGraphicsSettings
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
		internal Shader m_CoreCopyPS;

		int IRenderPipelineGraphicsSettings.version
		{
			get
			{
				return 0;
			}
		}

		public Shader coreCopyPS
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
