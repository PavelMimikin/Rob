using Models.Cheats;
using Models.Models.CarSpawnUpgradesInfo;
using Models.References.Car;
using UnityEngine;

namespace Game.Battle.Cheats
{
	public class CheatSpawnCarModel
	{
		private bool _isNeedSpawn;

		private bool _isRequested;

		public bool IsNeedSpawn
		{
			get
			{
				return false;
			}
		}

		public bool IsRequested
		{
			get
			{
				return false;
			}
		}

		public CarDescription Description { get; set; }

		public CheatSpawnVehicleTransformType TransformType { get; set; }

		public Vector3 CustomPosition { get; set; }

		public Quaternion CustomOrientation { get; set; }

		public CarUpgradesInfo UpgradesInfo { get; set; }

		public void Spawn()
		{
		}

		public void SetRequested()
		{
		}

		public void Clear()
		{
		}
	}
}
