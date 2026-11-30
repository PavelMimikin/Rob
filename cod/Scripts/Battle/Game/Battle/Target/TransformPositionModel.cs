using Models.Models.PositionModel;
using UnityEngine;

namespace Game.Battle.Target
{
	public class TransformPositionModel : IPositionModel
	{
		private readonly Transform _transform;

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

		public TransformPositionModel(Transform transform)
		{
		}
	}
}
