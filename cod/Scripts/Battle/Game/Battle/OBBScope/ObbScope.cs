using System;
using System.Collections.Generic;
using Models.MathUtils;
using UnityEngine;

namespace Game.Battle.OBBScope
{
	[Serializable]
	public class ObbScope : MonoBehaviour
	{
		[SerializeField]
		public List<OBBBox> Boxes;

		public IEnumerable<OBB> GetScope()
		{
			return null;
		}
	}
}
