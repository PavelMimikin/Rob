using UnityEngine;

namespace Game.Shared.Models
{
	public class SensitivityModel
	{
		public float PlayerPreferenceValue { get; set; }

		public float PlayerPreferenceAimValue { get; set; }

		public float WeaponValue { get; set; }

		public bool InvertMouseY { get; set; }

		public Vector2 MouseLookMultiplier
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
		}
	}
}
