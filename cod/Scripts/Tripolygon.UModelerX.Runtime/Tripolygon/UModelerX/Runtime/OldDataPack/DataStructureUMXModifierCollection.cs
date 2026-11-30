using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.OldDataPack
{
	[Serializable]
	public class DataStructureUMXModifierCollection
	{
		[SerializeReference]
		private List<int> modifierList;

		[SerializeField]
		public int currentIndex;
	}
}
