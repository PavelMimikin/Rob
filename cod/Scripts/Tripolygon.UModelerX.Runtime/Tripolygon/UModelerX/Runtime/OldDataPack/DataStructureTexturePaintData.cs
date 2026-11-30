using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.OldDataPack
{
	[Serializable]
	public class DataStructureTexturePaintData : ScriptableObject
	{
		public int materialIndex;

		public Material m_Material;

		public int resolution;

		public int selectedChannel;

		public List<DataStructureTexturePaintChannel> m_Channel;

		public List<DataStructureTextureBakeData> m_BakeTexture;

		public List<DataStructureTexturePaintOutput> m_Output;

		public List<DataStructureTexturePaintLayer> m_Layer;

		public int[] m_LayerOrder;

		internal void Deserialize(TexturePaintData loadPaintData)
		{
		}
	}
}
