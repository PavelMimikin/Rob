using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class PoseBoneExtraData : IRiggingBoneExtraData
	{
		[SerializeField]
		public List<int> slot;

		[SerializeField]
		public List<Vector3> transform;

		public void Init()
		{
		}

		private int FindSlot(int slot)
		{
			return 0;
		}

		public bool IsEmpty(int slot)
		{
			return false;
		}

		public void Get(int slot, out Vector3 translate, out Vector3 rotation, out Vector3 scale)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			translate = default(Vector3);
			rotation = default(Vector3);
			scale = default(Vector3);
		}

		public void Set(int slot, Vector3 translate, Vector3 rotation, Vector3 scale)
		{
		}

		public int Clear(int slot)
		{
			return 0;
		}

		internal PoseBoneExtraData Clone()
		{
			return null;
		}
	}
}
