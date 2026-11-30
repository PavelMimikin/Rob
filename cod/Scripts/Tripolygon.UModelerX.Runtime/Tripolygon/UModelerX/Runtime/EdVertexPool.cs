using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class EdVertexPool : EdElemPool
	{
		[SerializeField]
		private EdVertex[] vertices;

		[SerializeField]
		private Vector3[] positions;

		[SerializeField]
		private Color[] colors;

		[SerializeField]
		private BoneWeight[] boneWeights;

		[SerializeField]
		private EActivateBuffer activateBuffer;

		public const int NonIndex = -1;

		public int boneIndex;

		[NonSerialized]
		public BoneWeight defaultBindBoneWeight;

		public Color defaultColor;

		public static BoneWeight defaultBoneWeight;

		public EdVertex[] Vertices
		{
			get
			{
				return null;
			}
		}

		public Color[] Colors
		{
			get
			{
				return null;
			}
		}

		public Vector3[] Positions
		{
			get
			{
				return null;
			}
		}

		public BoneWeight[] BoneWeights
		{
			get
			{
				return null;
			}
		}

		public EActivateBuffer ActivateBuffer
		{
			get
			{
				return (EActivateBuffer)0;
			}
		}

		protected override int ArrayOldCapacity
		{
			get
			{
				return 0;
			}
		}

		public bool IsBoneWeightsBufferEnabled
		{
			get
			{
				return false;
			}
		}

		public bool IsBoneWeightsDataEnabled
		{
			get
			{
				return false;
			}
		}

		public bool IsColorsEnabled
		{
			get
			{
				return false;
			}
		}

		public void SetActiveBuffer(EActivateBuffer active)
		{
		}

		public void Clone(EdVertexPool destPool)
		{
		}

		public void Copy(EdVertexPool destPool)
		{
		}

		internal void RemapWeightIndex(Dictionary<int, int> bindIndices)
		{
		}

		public void DisableColors()
		{
		}

		public void EnableColors()
		{
		}

		public void UpdateElement(List<EdElemHeader> headers, List<EdVertex> inVertices, List<Vector3> inPosition, List<BoneWeight> inBoneWeights, List<Color> inColors)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public EdVertex Get(int id)
		{
			return default(EdVertex);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ref EdVertex GetRef(int id)
		{
			throw null;
		}

		public override void Empty()
		{
		}

		public void Join(EdVertexPool pool, EdElemOffset elemOffset, Matrix4x4 transform)
		{
		}

		public void ClearDead(EdElemDeadOffsetBuffers offsetBuffers)
		{
		}

		public void RemapIDs(EdElemPoolIDMapper idMapper)
		{
		}

		public void Add(int id, EdElemHeader header, EdVertex vertex, Vector3 position, EdElemOffset elemOffset, BoneWeight boneWeight = default(BoneWeight))
		{
		}

		public void Deserialize(int id, int edgeID, EEdRenderableFlag renderableFlag)
		{
		}

		protected override void OnAllocHeap(int size, bool keepData)
		{
		}

		public void EnableBoneWeights()
		{
		}

		public void ValidateBoneWeight()
		{
		}

		public void SetBoneWeights(BoneWeight[] newBoneWeights)
		{
		}

		public void ControlBoneWeight(int id, int boneIndex, float newWeight, int rootBoneindex, bool removeBoneWithZeroWeight = false)
		{
		}

		private void GetBoneWeight(int id, ref List<int> indices, ref List<float> weights)
		{
		}

		public float GetBoneWeight(int id, int boneIndex)
		{
			return 0f;
		}

		private void RecalculateBoneWeight(int lockIndexOf, ref List<int> indices, ref List<float> weights, int rootBoneIndex, bool removeBoneWhenWeightZero = false)
		{
		}

		public void SetBoneWeight(int id, List<int> indices, List<float> weights)
		{
		}

		public void ApplyBoneWeight(int id, List<int> indices, List<float> weights)
		{
		}

		public void ClearBoneWeights()
		{
		}

		public void DisableBoneWeights()
		{
		}

		public bool CheckRenderableFlag(int id, EEdRenderableFlag flag)
		{
			return false;
		}

		public void EnableRenderableFlag(int id, EEdRenderableFlag flag)
		{
		}

		public void DisableRenderableFlag(int id, EEdRenderableFlag flag)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void SetPos(int id, Vector3 pos)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Vector3 GetPos(int id)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public void SetEdgeID(int id, int edgeID)
		{
		}

		public int GetEdgeID(int id)
		{
			return 0;
		}

		public void SetColor(int id, Color color)
		{
		}

		public Color GetColor(int id)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Color);
		}

		public void SetBoneWeight(int id, BoneWeight boneWeight)
		{
		}

		public BoneWeight GetBoneWeight(int id)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(BoneWeight);
		}

		public void SetRenderableFlags(int id, EEdRenderableFlag flags)
		{
		}

		public EEdRenderableFlag GetRenderableFlags(int id)
		{
			return EEdRenderableFlag.None;
		}
	}
}
