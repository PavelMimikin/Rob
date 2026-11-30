using System.Collections.Generic;
using Content.ContentWrappers;
using UnityEngine;

namespace Game.Global
{
	[DefaultExecutionOrder(1000)]
	[RequireComponent(typeof(Animator))]
	public class AnimatorEventView : MonoBehaviour, IComponentContent
	{
		public enum Event
		{
			WeaponReloadPostCast = 1,
			GameLogo = 2
		}

		private readonly HashSet<Event> _events;

		private void PushEvent(int id)
		{
		}

		private void Update()
		{
		}

		public bool IsRaised(Event @event)
		{
			return false;
		}

		void IComponentContent.ResetOnDisposeContent()
		{
		}
	}
}
