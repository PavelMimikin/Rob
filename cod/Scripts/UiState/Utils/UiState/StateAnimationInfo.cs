using System;
using UnityEngine;

namespace Utils.UiState
{
	[Serializable]
	public class StateAnimationInfo : StateInfo<Animation>
	{
		[SerializeField]
		private string _clipName;

		public string ClipName
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public override void Apply(Animation target)
		{
		}

		public override void Take(Animation target)
		{
		}
	}
}
