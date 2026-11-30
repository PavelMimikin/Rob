using System;
using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class BoneWeightBrushCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
	{
		public enum WeightBrushType
		{
			Mix = 0,
			Add = 1,
			Subtract = 2,
			Blur = 3,
			Lighten = 4,
			Darken = 5
		}

		public Dictionary<int, float> startValue;

		public Dictionary<int, float> endValue;

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		public List<int> VertexIDs { get; set; }

		public List<float> VertexWeights { get; set; }

		public int SelectedBoneIndex { get; set; }

		public bool RemoveBone { get; set; }

		public WeightBrushType BrushType { get; set; }

		void IEdMeshShelfExecutor.InitailizeShelf()
		{
		}

		void IEdMeshShelfExecutor.KillElement()
		{
		}

		void IEdMeshShelfExecutor.CreateElement()
		{
		}

		void IEdMeshShelfExecutor.ModifyElement()
		{
		}

		private void UpdateBoneWeight()
		{
		}

		public BoneWeightBrushCommand(WeightBrushType inBrushType, int inSelectedBoneIndex)
		{
		}

		public void Assign(Dictionary<int, float> newVertices, float inWeight, int inSelectedBoneIndex)
		{
		}

		public void StartModify(int vertexID)
		{
		}

		public BoneWeightBrushCommand(Dictionary<int, float> inNewVertices, int inSelectedBoneIndex)
		{
		}
	}
}
