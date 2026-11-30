using UnityEngine;

namespace Utils.Wires
{
	[CreateAssetMenu(fileName = "WireAnimationSettings", menuName = "ScriptableObjects/Wires/WireAnimationSettings")]
	public class WireAnimationSettings : ScriptableObject
	{
		public AnimationCurve WindStrengthCurve;
	}
}
