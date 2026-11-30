using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace OccaSoftware.AutoExposure.Runtime
{
	public class RenderingUtilsHelper : MonoBehaviour
	{
		public static bool ReAllocateIfNeeded(ref RTHandle handle, [In][IsReadOnly] ref RenderTextureDescriptor descriptor, FilterMode filterMode = (FilterMode)0, TextureWrapMode wrapMode = (TextureWrapMode)0, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, string name = "")
		{
			return false;
		}
	}
}
