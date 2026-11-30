using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace Game.Rendering.SDFEffects
{
	public static class SDFEffectsSupport
	{
		public static bool IsSupported
		{
			get
			{
				return false;
			}
		}

		public static bool SupportsKernel(ComputeShader shader, string kernelName)
		{
			return false;
		}

		public static bool SupportsTextureFormat(GraphicsFormat format, bool linearFiltering)
		{
			return false;
		}
	}
}
