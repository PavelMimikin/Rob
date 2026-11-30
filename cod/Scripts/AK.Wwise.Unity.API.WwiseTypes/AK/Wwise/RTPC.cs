using System;
using UnityEngine;

namespace AK.Wwise
{
	[Serializable]
	public class RTPC : BaseType
	{
		public WwiseRtpcReference WwiseObjectReference;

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

		public void SetValue(GameObject gameObject, float value, int changeDuration = 0)
		{
		}

		public float GetValue(GameObject gameObject)
		{
			return 0f;
		}

		public void SetGlobalValue(float value)
		{
		}

		public float GetGlobalValue()
		{
			return 0f;
		}
	}
}
