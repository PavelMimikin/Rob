using Core;
using Core.Updater;
using Game.Targets;
using Models.References;

namespace Game.Battle.Markers.ObserverPingMarker
{
	public class NpcPingMarkerUpdater : IStoppedUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly PingMarkerCollidersModel _pingMarkerCollidersModel;

		private readonly ITargetObject _targetObject;

		private PingMarkTypeDescription _result;

		public NpcPingMarkerUpdater(IBattleEntitiesModel battleEntitiesModel, PingMarkerCollidersModel pingMarkerCollidersModel, ITargetObject targetObject, IRegisterDisposable registerDisposable)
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
