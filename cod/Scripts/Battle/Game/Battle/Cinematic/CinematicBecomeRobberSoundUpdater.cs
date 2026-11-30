using AK.Wwise;
using Core.Updater;
using Models.Models.PrimitiveModel;
using Models.References.Battle;
using UnityEngine;

namespace Game.Battle.Cinematic
{
	public class CinematicBecomeRobberSoundUpdater : IUpdater
	{
		private readonly IPrimitiveModel<PlayerRoleDescription> _role;

		private readonly GameObject _emitter;

		private readonly Event _cinematicJingle;

		private bool _isRobber;

		public CinematicBecomeRobberSoundUpdater(IPrimitiveModel<PlayerRoleDescription> role, GameObject emitter, Event cinematicJingle)
		{
		}

		public void Update()
		{
		}
	}
}
