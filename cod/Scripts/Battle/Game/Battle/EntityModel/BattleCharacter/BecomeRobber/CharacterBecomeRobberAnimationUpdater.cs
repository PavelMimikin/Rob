using System;
using Core.Updater;
using Framework.Core.Now;
using Models.Models.BattleCharacterStateModel;
using Models.Models.BecomeRobber;
using Models.Models.SkeletonAnimation;

namespace Game.Battle.EntityModel.BattleCharacter.BecomeRobber
{
	public class CharacterBecomeRobberAnimationUpdater : IUpdater
	{
		private enum PutMaskAnimPhase
		{
			None = 0,
			PreCast = 1,
			Cast = 2,
			PostCast = 3
		}

		private readonly CharacterAnimationView _animationView;

		private readonly BecomeRobberModel _becomeRobberModel;

		private readonly INow _now;

		private readonly SkeletonAnimationModel _skeletonAnimationModel;

		private readonly IBattleCharacterStateModel _stateModel;

		private bool _isActive;

		public CharacterBecomeRobberAnimationUpdater(CharacterAnimationView animationView, BecomeRobberModel becomeRobberModel, INow now, SkeletonAnimationModel skeletonAnimationModel, IBattleCharacterStateModel stateModel)
		{
		}

		public void Update()
		{
		}

		private ValueTuple<PutMaskAnimPhase, float> GetParams()
		{
			return default(ValueTuple<PutMaskAnimPhase, float>);
		}
	}
}
