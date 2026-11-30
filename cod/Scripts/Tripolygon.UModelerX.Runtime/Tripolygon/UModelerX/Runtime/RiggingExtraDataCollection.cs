using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class RiggingExtraDataCollection
	{
		[SerializeReference]
		private List<IRiggingBoneExtraData> collections;

		public List<IRiggingBoneExtraData> Collections
		{
			get
			{
				return null;
			}
		}

		public T GetExtraData<T>() where T : class, IRiggingBoneExtraData
		{
			return null;
		}

		public void SetExtraData(IRiggingBoneExtraData inExtraData)
		{
		}

		public void RemoveExtraData(IRiggingBoneExtraData inExtraData)
		{
		}

		public void RemoveExtraData<T>() where T : class, IRiggingBoneExtraData
		{
		}
	}
}
