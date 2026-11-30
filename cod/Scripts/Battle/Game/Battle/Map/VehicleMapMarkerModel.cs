using System;
using System.Collections.Generic;
using Game.Global.UserColor;
using Models.Models.PositionModel;

namespace Game.Battle.Map
{
	public class VehicleMapMarkerModel : MovableMapMarkerModel, IUserColorTypeMarkerModel
	{
		private readonly Func<UserColorType> _getUserColorType;

		public List<int> InVehiclePartyIndexes { get; private set; }

		public UserColorType UserColorType
		{
			get
			{
				return UserColorType.Player;
			}
		}

		public VehicleMapMarkerModel(MapMarkerType markerType, IPositionModel movementModel, Func<UserColorType> getUserColorType)
			: base(MapMarkerType.Player, null, null, false)
		{
		}
	}
}
