using System.Collections.Generic;
using UnityEngine;

namespace IK
{
	public class ManualBehaviourOrder : MonoBehaviour
	{
		[SerializeField]
		private List<ManualBehaviour> _order;

		public IReadOnlyList<ManualBehaviour> Order
		{
			get
			{
				return null;
			}
		}

		public void ManualUpdate()
		{
		}
	}
}
