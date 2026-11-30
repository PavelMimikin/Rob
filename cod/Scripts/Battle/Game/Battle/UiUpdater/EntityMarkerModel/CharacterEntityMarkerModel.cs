using System;
using Game.Global.Character;
using Game.Global.Party;
using Models.Data.MapVisibleEntity;
using Models.Models.PositionModel;
using Models.References.Battle;

namespace Game.Battle.UiUpdater.EntityMarkerModel
{
	public class CharacterEntityMarkerModel : EntityMarkerModel
	{
		private readonly MapVisibleEntityData _data;

		private readonly Func<PlayerRoleDescription, bool> _whoCanSee;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly PartyModel _partyModel;

		private readonly LerpPositionModel _positionModel;

		public override bool IsVisible
		{
			get
			{
				return false;
			}
		}

		public override IPositionModel Position
		{
			get
			{
				return null;
			}
		}

		public override IRotationModel Rotation
		{
			get
			{
				return null;
			}
		}

		public CharacterEntityMarkerModel(MapVisibleEntityData data, Func<PlayerRoleDescription, bool> whoCanSee, IBattleEntitiesModel battleEntitiesModel, PartyModel partyModel)
			: base(null)
		{
		}

		public override void UpdateTransform()
		{
		}
	}
}
