using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class ShaderChannelProfile
	{
		public string profileName;

		public ShaderChannelEntry[] entries;

		public static readonly ShaderChannelProfile StandardURP;

		public static readonly ShaderChannelProfile HDRP;

		public static readonly ShaderChannelProfile GltfShaderGraph;

		public ShaderChannelProfile(string name, ShaderChannelEntry[] entries)
		{
		}

		public static ShaderChannelProfile DetectProfile(Material material)
		{
			return null;
		}
	}
}
