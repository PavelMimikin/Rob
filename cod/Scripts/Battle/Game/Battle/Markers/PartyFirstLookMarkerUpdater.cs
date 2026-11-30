using System.Collections.Generic;
using Core;
using Game.Global.Party;
using UnityEngine;

namespace Game.Battle.Markers
{
	public class PartyFirstLookMarkerUpdater : FirstLookMarkerUpdater
	{
		private readonly PartyModel _partyModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		public PartyFirstLookMarkerUpdater(BattleModel battleModel, MarkerViewDescriptions markerViewDescriptions, Vector3 position, HashSet<Collider> targetColliders, Marker markerType, PartyModel partyModel, IRegisterDisposable registerDisposable)
			: base(null, null, default(Vector3), null, Marker.Exit, null)
		{
		}//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)


		protected override IFirstLookMarkerModel CreateMarkerModel(Vector3 position, HashSet<Collider> targetColliders, Marker markerType)
		{
			return null;
		}
	}
}
