using System;

namespace UnityEngine.Rendering
{
	[Serializable]
	public class XRSRPSettings
	{
		public static bool enabled
		{
			get
			{
				return false;
			}
		}

		public static bool isDeviceActive
		{
			get
			{
				return false;
			}
		}

		public static string loadedDeviceName
		{
			get
			{
				return null;
			}
		}

		public static string[] supportedDevices
		{
			get
			{
				return null;
			}
		}

		public static RenderTextureDescriptor eyeTextureDesc
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(RenderTextureDescriptor);
			}
		}

		public static int eyeTextureWidth
		{
			get
			{
				return 0;
			}
		}

		public static int eyeTextureHeight
		{
			get
			{
				return 0;
			}
		}

		public static float occlusionMeshScale
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public static bool useVisibilityMesh
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static int mirrorViewMode
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}
	}
}
