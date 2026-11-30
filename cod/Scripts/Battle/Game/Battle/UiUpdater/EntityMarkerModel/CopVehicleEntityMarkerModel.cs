using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Battle.Entities.Player.Models;
using Game.Battle.EntityModel.Player;
using Game.Battle.Role;
using Game.Global.Character;
using Game.Global.Party;
using Game.Global.UserColor;
using Models.Data.Vehicle;
using Models.Models.PositionModel;
using Models.References.Battle;
using Models.References.Party;

namespace Game.Battle.UiUpdater.EntityMarkerModel
{
	public class CopVehicleEntityMarkerModel : EntityMarkerModel
	{
		private readonly Func<PlayerRoleDescription, bool> _whoCanSee;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly CharacterRoleViewDescriptions _viewDescriptions;

		private readonly VehicleOwnersModel _vehicleOwnersModel;

		private readonly PartyModel _partyModel;

		private readonly MapTransformModel _mapTransformModel;

		private bool _hasRadioUpgradeInPlayerCar;

		[CompilerGenerated]
		private readonly List<PartyMemberSlotDescription> _003CInVehiclePartySlots_003Ek__BackingField;

		public List<PartyMemberSlotDescription> InVehiclePartySlots
		{
			[CompilerGenerated]
			get
			{
				return _003CInVehiclePartySlots_003Ek__BackingField;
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

		public override bool IsVisible
		{
			get
			{
				return false;
			}
		}

		public UserColorType UserColorType
		{
			get
			{
				return UserColorType.Player;
			}
		}

		public CopVehicleEntityMarkerModel(MapVehicleData data, Func<PlayerRoleDescription, bool> whoCanSee, IBattleEntitiesModel battleEntitiesModel, PartyModel partyModel, CharacterRoleViewDescriptions viewDescriptions, VehicleOwnersModel vehicleOwnersModel)
			: base(null)
		{
		}

		public void SetRadioUpgradeInPlayerCar(bool isInCar)
		{
		}

		public override void UpdateTransform()
		{
		}

		private bool IsPlayerInside(PlayerEntityModel player)
		{
			return false;
		}

		private bool HasItemAccess(PlayerEntityModel player)
		{
			return false;
		}

		private bool IsMatchDistance(PlayerEntityModel player)
		{
			return false;
		}

		private bool IsPartyCar(int entityId)
		{
			return false;
		}

		private void RecalculatePartyMembersInside(out bool hasPartyMembersInside)
		{
			hasPartyMembersInside = default(bool);
		}
	}
}
