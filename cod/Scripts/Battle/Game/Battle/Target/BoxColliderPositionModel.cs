using Models.Models.PositionModel;
using UnityEngine;

namespace Game.Battle.Target
{
	public class BoxColliderPositionModel : IPositionModel
	{
		private readonly BoxCollider _interactCenterCollider;

		public float X
		{
			get
			{
				return 0f;
			}
		}

		public float Y
		{
			get
			{
				return 0f;
			}
		}

		public float Z
		{
			get
			{
				return 0f;
			}
		}

		public BoxColliderPositionModel(BoxCollider interactCenterCollider)
		{
		}
	}
}
