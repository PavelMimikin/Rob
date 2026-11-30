using AK.Wwise;
using Core.Updater;
using Models.Models.Crouch;
using UnityEngine;

namespace Game.Battle.EntityModel.Player
{
	public class PlayerCrouchSoundUpdater : IUpdater
	{
		private readonly CrouchModel _crouchModel;

		private readonly Event _crouch;

		private readonly GameObject _objectEventView;

		private bool _isInCrouchState;

		public PlayerCrouchSoundUpdater(CrouchModel crouchModel, Event crouch, GameObject objectEventView)
		{
		}

		public void Update()
		{
		}
	}
}
