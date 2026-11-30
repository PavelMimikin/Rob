using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class EdLoopPool : EdElemPool
	{
		[Serializable]
		public class EdLoopMultiUVChannels
		{
			[Serializable]
			public class EdLoopMultiUVs
			{
				public bool Enabled;

				public int[] MultiUVID;

				public void Clone(EdLoopMultiUVs dest)
				{
				}

				public void Copy(EdLoopMultiUVs dest)
				{
				}

				public void Clear()
				{
				}

				public void ClearDead(int id, int offsetedID, EdElemDeadOffsetBuffers offsetBuffers)
				{
				}

				public void Set(int newID, int newUVID)
				{
				}

				public bool GetMultiUVEnabled()
				{
					return false;
				}

				internal void SetMultiUVEnable(int arraySize, bool isEnable)
				{
				}

				internal void AllocArray(int arraySize, bool keepData)
				{
				}
			}

			[SerializeField]
			public EdLoopMultiUVs[] multiUVs;

			private int[][] multiUVID;

			public int[][] UpdateMultiUVID()
			{
				return null;
			}

			public EdLoopMultiUVChannels Clone()
			{
				return null;
			}

			public void Copy(EdLoopMultiUVChannels destMultiUVChannels, int arraySize)
			{
			}

			internal void ClearDead(int id, int offsetedID, EdElemDeadOffsetBuffers offsetBuffers)
			{
			}

			internal void Add(int loopID, EdLoopMultiUVChannels multiUVChannels, EdElemOffset offsetBuffers)
			{
			}

			internal void Clear()
			{
			}

			internal void AllocArray(int size, bool keepData)
			{
			}

			internal bool GetMultiUVEnabled(int uvChannel)
			{
				return false;
			}

			internal void SetMultiUVEnable(int uvChannel, int arraySize, bool isEnable)
			{
			}
		}

		[SerializeField]
		private EdLoop[] loops;

		[SerializeField]
		public EdLoopMultiUVChannels MultiUVChannelUVIDs;

		[SerializeField]
		private EdLoopNormal[] loopNormals;

		public int[][] multiUVs;

		public const int DefaultUVChannel = 0;

		public const int StartMultiUVChannel = 1;

		public const int MaxUVChannel = 8;

		public const byte ChannelChecker = 1;

		protected override int ArrayOldCapacity
		{
			get
			{
				return 0;
			}
		}

		public EdLoop[] Loops
		{
			get
			{
				return null;
			}
		}

		public EdLoopNormal[] LoopNormals
		{
			get
			{
				return null;
			}
		}

		public int[][] MultiUVs
		{
			get
			{
				return null;
			}
		}

		public Vector3 GetPlaneNormal(EdMesh edMesh, int loopID)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public void SetPlaneNormal(EdMesh edMesh, int loopID, Vector3 tranlateNormal)
		{
		}

		public void Clone(EdLoopPool destPool)
		{
		}

		public void Copy(EdLoopPool destPool)
		{
		}

		public void UpdateElement(List<EdElemHeader> headers, List<EdLoop> inLoops, List<EdLoopNormal> inLoopNormals, List<int>[] multiChannelUVIDs)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public EdLoop Get(int id)
		{
			return default(EdLoop);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public EdLoopNormal GetNormal(int id)
		{
			return default(EdLoopNormal);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ref EdLoop GetRef(int id)
		{
			throw null;
		}

		public override void Empty()
		{
		}

		public void Join(EdLoopPool pool, EdElemOffset elemOffset)
		{
		}

		public void ClearDead(EdElemDeadOffsetBuffers offsetBuffers)
		{
		}

		internal void Deserialize(int id, int vertexID, int edgeID, int faceID, int uvID, int faceHoleID, int radialPrevID, int radialNextID, int loopPrevID, int loopNextID)
		{
		}

		public void RemapIDs(EdElemPoolIDMapper idMapper)
		{
		}

		public void Add(int id, EdElemHeader header, EdLoop loop, EdLoopNormal loopNormal, EdLoopMultiUVChannels multiUVChannels, EdElemOffset elemOffset)
		{
		}

		protected override void OnAllocHeap(int size, bool keepData)
		{
		}

		public bool GetMultiUVEnabled(int uvChannel)
		{
			return false;
		}

		public List<int> GetMultiUVEnabledList()
		{
			return null;
		}

		public void SetMultiUVEnable(int uvChannel, bool isEnable)
		{
		}

		public void SetMultiUVEnableList(List<int> uvChannelList)
		{
		}

		public bool ContainUV(int id, int uvID)
		{
			return false;
		}

		public void ClearMultiChannelUV(int id)
		{
		}

		public void SetVertexID(int id, int vertexID)
		{
		}

		public int GetVertexID(int id)
		{
			return 0;
		}

		[Obsolete("멀티UV 이전 코드")]
		public void SetUVID(int id, int uvID)
		{
		}

		[Obsolete("멀티UV 이전 코드")]
		public int GetUVID(int id)
		{
			return 0;
		}

		public void SetMultiUVChannelUVID(int id, int uvID, int uvChannel)
		{
		}

		public int GetMultiUVChannelUVID(int id, int uvChannel)
		{
			return 0;
		}

		public void SetEdgeID(int id, int edgeID)
		{
		}

		public int GetEdgeID(int id)
		{
			return 0;
		}

		public void SetFaceID(int id, int faceID)
		{
		}

		public int GetFaceID(int id)
		{
			return 0;
		}

		public void SetFaceHoleID(int id, int faceHoleID)
		{
		}

		public int GetFaceHoleID(int id)
		{
			return 0;
		}

		public void SetRadialPrevID(int id, int radialPrevID)
		{
		}

		public int GetRadialPrevID(int id)
		{
			return 0;
		}

		public void SetRadialNextID(int id, int radialNextID)
		{
		}

		public int GetRadialNextID(int id)
		{
			return 0;
		}

		public void SetLoopPrevID(int id, int prevID)
		{
		}

		public int GetLoopPrevID(int id)
		{
			return 0;
		}

		public void SetLoopNextID(int id, int nextID)
		{
		}

		public int GetLoopNextID(int id)
		{
			return 0;
		}

		public void SetLoopNormal(int id, EdLoopNormal loopNormal)
		{
		}

		public void SetLoopNormalEnable(int id, bool enable)
		{
		}

		public bool GetLoopNormalEnable(int id)
		{
			return false;
		}

		public void SetLoopNormal(int id, Quaternion normalRotate)
		{
		}

		public Quaternion GetLoopNormalRotation(int id)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Quaternion);
		}

		public EdLoopNormal GetLoopNormal(int id)
		{
			return default(EdLoopNormal);
		}
	}
}
