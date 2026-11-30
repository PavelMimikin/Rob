using AK.Wwise;
using Core.Updater;
using Game.Global.SoundEmit;
using Models.Models.PointOfInterest;
using UnityEngine;

namespace Game.Battle.EntityModel.PointOfInterest
{
	public class PointOfInterestSoundUpdater : IStoppedUpdater
	{
		private readonly SoundEmitter _soundEmitter;

		private readonly Transform _soundEntityTransform;

		private readonly PointOfInterestModel _serverModel;

		private readonly Event _damageHit;

		private readonly Event _giveItem;

		private bool _lastDamageSoundToggle;

		private bool _lastItemSoundToggle;

		public PointOfInterestSoundUpdater(PointOfInterestViewDescriptions viewDescriptions, SoundEmitter soundEmitter, Transform soundEntityTransform, PointOfInterestModel serverModel)
		{
		}

		public void Update()
		{
		}

		public void Stop()
		{
		}
	}
}
