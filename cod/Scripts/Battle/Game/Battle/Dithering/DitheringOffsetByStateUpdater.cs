using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Crouch;
using Game.Global.Dithering;
using Models.Models.BattleCharacterStateModel;
using Models.Models.Knockdown;

namespace Game.Battle.Dithering
{
	public class DitheringOffsetByStateUpdater : IUpdater
	{
		private readonly CharacterCrouchModel _crouch;

		private readonly IBattleCharacterStateModel _state;

		private readonly DitheringModel _dithering;

		private readonly KnockdownModel _knockdown;

		private static readonly float _heightStanding;

		private static readonly float _heightDowned;

		private static readonly float _heightCrouching;

		private float _height;

		public DitheringOffsetByStateUpdater(CharacterCrouchModel crouch, IBattleCharacterStateModel state, DitheringModel dithering, KnockdownModel knockdown)
		{
		}

		public void Update()
		{
		}

		private float GetTargetHeight()
		{
			return 0f;
		}
	}
}
