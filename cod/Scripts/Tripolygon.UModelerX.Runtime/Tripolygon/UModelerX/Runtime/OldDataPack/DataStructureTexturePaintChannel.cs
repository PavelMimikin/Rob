using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.OldDataPack
{
	[Serializable]
	public class DataStructureTexturePaintChannel
	{
		public enum PixelFormat
		{
			RGB24 = 0,
			RGBA32 = 1,
			R8 = 2
		}

		public string name;

		public ChannelFormat channelFormat;

		public string shaderval;

		public ChannelMask channelmask;

		public Texture png;

		public void Deserialize(out TexturePaintChannel texturePaintChannel)
		{
			texturePaintChannel = null;
		}
	}
}
