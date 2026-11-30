using System;
using UnityEngine;

namespace Utils.Builder.Content.Water.Scripts.Data
{
	[Serializable]
	public class FoamSettings
	{
		public int FoamType;

		public AnimationCurve BasicFoam;

		public AnimationCurve LiteFoam;

		public AnimationCurve MediumFoam;

		public AnimationCurve DenseFoam;
	}
}
