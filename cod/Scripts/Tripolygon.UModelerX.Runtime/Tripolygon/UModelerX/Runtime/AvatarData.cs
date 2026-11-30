using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class AvatarData
	{
		[SerializeField]
		public float upperArmTwist;

		[SerializeField]
		public float lowerArmTwist;

		[SerializeField]
		public float upperLegTwist;

		[SerializeField]
		public float lowerLegTwist;

		[SerializeField]
		public float armStretch;

		[SerializeField]
		public float legStretch;

		[SerializeField]
		public float feetSpacing;

		[SerializeField]
		public bool hasTranslationDoF;

		public void GetAvartaData(HumanDescription humanDescription)
		{
		}

		public void SetAvartaData(ref HumanDescription humanDescription)
		{
		}
	}
}
