using System;
using System.Collections.Generic;
using UnityEngine;

namespace Utils.MemoryDetailsTool
{
	[Serializable]
	public class MemoryReport
	{
		public int GameObjectCount;

		public long GameObjectsMemory;

		public HashSet<GameObject> UniqueGameObjects;

		public int TotalComponentCount;

		public long ComponentsMemory;

		public Dictionary<string, List<Component>> ComponentsByType;

		public Dictionary<string, long> ComponentMemoryByType;

		public long MeshesMemory;

		public Dictionary<Mesh, int> UniqueMeshes;

		public Dictionary<Mesh, long> MeshMemory;

		public long MaterialsMemory;

		public Dictionary<Material, int> UniqueMaterials;

		public Dictionary<Material, long> MaterialMemory;

		public long TexturesMemory;

		public Dictionary<Texture, int> UniqueTextures;

		public Dictionary<Texture, long> TextureMemory;

		public void RecalculateMemory()
		{
		}

		public void ExcludeReport(MemoryReport other)
		{
		}
	}
}
