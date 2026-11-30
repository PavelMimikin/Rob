using System;
using System.Collections.Generic;
using Models.Models.ShotResultModel;
using Models.References.Weapon;

namespace Game.Battle.EntityModel.Player
{
	public class PlayerShotsModel
	{
		public const int Limit = 2;

		public readonly Queue<ValueTuple<ShotArgs, ShotResult[], WeaponDescription, int>> Items;
	}
}
