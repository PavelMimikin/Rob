using System;
using UnityEngine;

namespace Game.Battle.Prison.Escape
{
	[Serializable]
	public class LocationPrisonEscapeView
	{
		[SerializeField]
		public int Index;

		[SerializeField]
		public PrisonEscapeView View;
	}
}
