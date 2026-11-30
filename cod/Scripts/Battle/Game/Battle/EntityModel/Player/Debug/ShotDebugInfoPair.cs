using Models.Models.ShotDebugInfoModel;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Debug
{
	public class ShotDebugInfoPair
	{
		public ShotDebugInfo Server { get; set; }

		public ShotDebugInfo Client { get; set; }

		public GameObject[] GameObjects { get; set; }
	}
}
