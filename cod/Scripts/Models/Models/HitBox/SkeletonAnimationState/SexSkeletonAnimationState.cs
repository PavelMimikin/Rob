using System.Collections.Generic;
using Models.Models.SkeletonAnimation;
using Models.References.Character;
using Models.References.Character.Customizer;

namespace Models.HitBox.SkeletonAnimationState
{
	public class SexSkeletonAnimationState : ISkeletonAnimationState
	{
		private readonly Dictionary<CharacterSexDescription, ISkeletonAnimationState> _states;

		public SexSkeletonAnimationState(Dictionary<CharacterSexDescription, ISkeletonAnimationState> states)
		{
		}

		public void Calculate(SkeletonAnimationModel skeletonAnimationModel, out BlendTreeDescription blendTree)
		{
			blendTree = null;
		}
	}
}
