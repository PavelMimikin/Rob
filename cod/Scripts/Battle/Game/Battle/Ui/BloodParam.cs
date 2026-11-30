using System;
using UnityEngine;

namespace Game.Battle.Ui
{
	[Serializable]
	public class BloodParam
	{
		[Range(0f, 1f)]
		public float hp;

		[Range(0f, 1f)]
		public float alpha1;

		[Range(0f, 1f)]
		public float alpha2;

		public float fadeSpeed;
	}
}
