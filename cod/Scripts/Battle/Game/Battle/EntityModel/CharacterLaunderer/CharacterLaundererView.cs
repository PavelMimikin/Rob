using Game.Battle.Map;
using UnityEngine;

namespace Game.Battle.EntityModel.CharacterLaunderer
{
	public class CharacterLaundererView : BaseEntityBarterView
	{
		[field: SerializeField]
		public MapMarkerType MapMarkerType { get; set; }
	}
}
