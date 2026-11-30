using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.PointOfInterest
{
	public class PointOfInterestView : MonoBehaviour
	{
		[field: SerializeField]
		public LocalizedString UseText { get; private set; }
	}
}
