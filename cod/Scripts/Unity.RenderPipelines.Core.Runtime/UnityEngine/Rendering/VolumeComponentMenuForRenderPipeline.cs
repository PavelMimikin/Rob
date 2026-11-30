using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.Rendering
{
	[Obsolete("VolumeComponentMenuForRenderPipelineAttribute is deprecated. Use VolumeComponentMenu with SupportedOnRenderPipeline instead. #from(2023.1)", true)]
	public class VolumeComponentMenuForRenderPipeline : VolumeComponentMenu
	{
		[CompilerGenerated]
		private readonly Type[] _003CpipelineTypes_003Ek__BackingField;

		public Type[] pipelineTypes
		{
			[CompilerGenerated]
			get
			{
				return _003CpipelineTypes_003Ek__BackingField;
			}
		}

		public VolumeComponentMenuForRenderPipeline(string menu, params Type[] pipelineTypes)
			: base(null)
		{
		}
	}
}
