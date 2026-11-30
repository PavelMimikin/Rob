using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.OldDataPack
{
	[Serializable]
	public class DataStructureTexturePaintOutput
	{
		public string shaderval;

		public Texture output;

		internal void Deserialize(TexturePaintOutput texturePaintOutputData)
		{
		}
	}
}
