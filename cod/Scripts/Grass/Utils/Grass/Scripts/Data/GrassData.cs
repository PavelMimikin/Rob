using UnityEngine;
using Utils.InstancedRendering.Data;

namespace Utils.Grass.Scripts.Data
{
	[PreferBinarySerialization]
	public class GrassData : ScriptableObject
	{
		public InstancesPerPrototype[] InstancesPerPrototype;

		public Texture2D GrassOnTerrainTexture;

		public Vector4 GrassOnTerrainTextureParams;

		public Vector4 GrassOnTerrainTextureParams2;
	}
}
