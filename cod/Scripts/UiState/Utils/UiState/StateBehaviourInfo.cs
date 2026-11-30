using System;
using UnityEngine;

namespace Utils.UiState
{
	[Serializable]
	public class StateBehaviourInfo : StateBehaviourInfoBase<Behaviour>
	{
	}
	[Serializable]
	public class StateBehaviourInfo<T> : StateBehaviourInfoBase<T> where T : Behaviour
	{
	}
}
