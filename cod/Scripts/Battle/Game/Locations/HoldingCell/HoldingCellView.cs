using Game.Battle.EntityModel.Door;
using UnityEngine;
using Utils.TweenAnimation;

namespace Game.Locations.HoldingCell
{
	public class HoldingCellView : MonoBehaviour
	{
		[field: SerializeField]
		public DoorEntityView Door { get; private set; }

		public TweenGroup Animator
		{
			get
			{
				return null;
			}
		}
	}
}
