using System.Collections;
using UnityEngine;

namespace ContentEditor.Character.CharacterAnimatorSimulation
{
	public abstract class CharacterAnimatorSimulationBehavior : MonoBehaviour
	{
		public abstract string BehaviorName { get; }

		public abstract IEnumerator Execute(CharacterAnimatorSimulationController controller);
	}
}
