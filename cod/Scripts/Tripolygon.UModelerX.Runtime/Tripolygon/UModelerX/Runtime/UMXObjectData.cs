using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class UMXObjectData : ScriptableObject
	{
		public enum UMXObjectDataType
		{
			UMXModifierStackList = 0
		}

		public enum UMXObjectDataVersion
		{
			Version1 = 1,
			Version2 = 2,
			Version3 = 3,
			Version4 = 4,
			Version5 = 5,
			ModifierStackList_CurrentVersion = 5
		}

		public enum UMXEdMeshPool
		{
			PoolEnd = -1,
			VertexPool = 0,
			EdgePool = 1,
			LoopPool = 2,
			FacePool = 3,
			FaceHolePool = 4,
			UVPool = 5,
			NormalPool = 6
		}

		[SerializeField]
		[HideInInspector]
		public UMXObjectDataType DataType;

		[SerializeField]
		[HideInInspector]
		public UMXObjectDataVersion DataVersion;

		[SerializeField]
		[HideInInspector]
		public List<Material> Materials;

		[SerializeField]
		[HideInInspector]
		public byte[] DataStream;

		[SerializeField]
		[HideInInspector]
		public EdBuildVersion RenderableBuildVersion;

		public bool IsValidData
		{
			get
			{
				return false;
			}
		}
	}
}
