using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Global.Components;

[AddComponentMenu("Kefir/Animation/AnimationEventReceiver")]
[RequireComponent(typeof(Animation))]
public class AnimationEventReceiver : MonoBehaviour
{
	[CompilerGenerated]
	private Action m_OnEvent;

	public event Action OnEvent
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private void EventCallback()
	{
	}
}
