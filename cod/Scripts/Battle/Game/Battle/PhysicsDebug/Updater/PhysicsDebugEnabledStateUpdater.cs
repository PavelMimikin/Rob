using System.Collections.Generic;
using ClientCore.PhysicsDebug.IncomingPhysicsDebugDataModel;
using ClientCore.Time;
using Core.Updater;
using Game.Battle.PhysicsDebug.Model;
using Game.Battle.PhysicsDebug.View;
using Models.Models.PhysicsDebug.Data;
using Models.Models.PhysicsDebug.Models.PhysicsDebugModel;

namespace Game.Battle.PhysicsDebug.Updater
{
	public class PhysicsDebugEnabledStateUpdater : IUpdater
	{
		private readonly Game.Battle.PhysicsDebug.Model.PhysicsDebugModel _model;

		private readonly PhysicsDebugView _view;

		private readonly IIncomingPhysicsDebugDataModel _incomingPhysicsDebugDataModel;

		private readonly TimeModel _time;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly IPhysicsDebugModel _physicsDebugModel;

		public PhysicsDebugEnabledStateUpdater(Game.Battle.PhysicsDebug.Model.PhysicsDebugModel model, PhysicsDebugView view, IIncomingPhysicsDebugDataModel incomingPhysicsDebugDataModel, TimeModel time, IBattleEntitiesModel battleEntitiesModel, IPhysicsDebugModel physicsDebugModel)
		{
		}

		public void Update()
		{
		}

		private void UpdateServerTimeline()
		{
		}

		private void UpdateClientTimeline(long oldestTickIndexFromServerTimeline)
		{
		}

		private void UpdateViewTimeline(long oldestTickIndexFromServerTimeline)
		{
		}

		private void RemoveOlderRecordsFromTimeline(long tickIndex, List<PhysicsDebugTickData> timeline)
		{
		}
	}
}
