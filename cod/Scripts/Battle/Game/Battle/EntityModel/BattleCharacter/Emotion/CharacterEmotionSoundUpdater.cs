using Core;
using Game.Global.SkinCenter.ViewDescriptions;
using Models.Models.Emotion;
using Models.References.Emotion;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.Emotion
{
	public class CharacterEmotionSoundUpdater : LODUpdater
	{
		private readonly EmotionModel _emotion;

		private readonly EmotionViewDescriptions _viewDescriptions;

		private readonly GameObject _soundEmitter;

		private EmotionDescription _emotionDescription;

		private bool _isActive;

		private long _endTs;

		public CharacterEmotionSoundUpdater(EmotionModel emotion, EmotionViewDescriptions viewDescriptions, GameObject soundEmitter, IRegisterDisposable registerDisposable)
		{
		}

		protected override void InnerUpdate()
		{
		}

		private new void Stop()
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}
	}
}
