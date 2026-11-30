using System;
using UnityEngine;

namespace Game.Locations.RandomStaticGeometry
{
	public class RandomStaticGeometryView : MonoBehaviour
	{
		[Serializable]
		public class RandomStaticGeometryWithWeight
		{
			[field: SerializeField]
			public int Weight { get; set; }

			[field: SerializeField]
			public GameObject GameObject { get; set; }
		}

		[field: SerializeField]
		public RandomStaticGeometryWithWeight[] RandomStaticGeometryGroupItems { get; set; }

		public void SelectItem(int itemIndex)
		{
		}
	}
}
