using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class AutoWeightBoneExtraData : IRiggingBoneExtraData
	{
		[SerializeField]
		public bool isExclude;

		public bool IsExclude
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public void Init()
		{
		}

		internal AutoWeightBoneExtraData Clone()
		{
			return null;
		}
	}
}
