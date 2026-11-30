using Models.Cheats;
using Models.References.Helicopter;
using UnityEngine;

namespace Game.Battle.Cheats
{
	public class CheatSpawnHelicopterModel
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

		public HelicopterDescription Description { get; set; }

		public CheatSpawnVehicleTransformType TransformType { get; set; }

		public Vector3 CustomPosition { get; set; }

		public Quaternion CustomOrientation { get; set; }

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
