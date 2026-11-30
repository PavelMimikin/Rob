using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Battle.Entities.BreakableEffect
{
	[CreateAssetMenu(fileName = "BreakableEffectDescriptions", menuName = "ScriptableObjects/BreakableEffects/BreakableEffectDescriptions")]
	public class BreakableEffectViewDescriptions : ScriptableObject, IEnumerable<BreakableEffectViewDescription>, IEnumerable
	{
		[SerializeField]
		private List<BreakableEffectViewDescription> _list;

		public IEnumerator<BreakableEffectViewDescription> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public void Set(BreakableEffectViewDescription[] list)
		{
		}
	}
}
