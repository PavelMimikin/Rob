using UnityEngine;

namespace IK
{
	public abstract class PoseBone : ScriptableObject
	{
		[field: SerializeField]
		public string Name { get; private set; }

		[field: SerializeField]
		public VisibleDistance Distance { get; private set; }

		public bool Mute { get; set; }
	}
	public abstract class PoseBone<T> : PoseBone where T : struct
	{
	}
}
