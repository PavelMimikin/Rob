using System;
using UnityEngine;

namespace AK.Wwise
{
	[Serializable]
	public class Switch : BaseGroupType
	{
		public WwiseSwitchReference WwiseObjectReference;

		public override WwiseObjectReference ObjectReference
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public override WwiseObjectType WwiseObjectType
		{
			get
			{
				return WwiseObjectType.None;
			}
		}

		public override WwiseObjectType WwiseObjectGroupType
		{
			get
			{
				return WwiseObjectType.None;
			}
		}

		public void SetValue(GameObject gameObject)
		{
		}
	}
}
