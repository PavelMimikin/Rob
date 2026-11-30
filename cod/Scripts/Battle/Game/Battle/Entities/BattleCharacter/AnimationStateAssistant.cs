using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Content.ContentWrappers;
using Game.Battle.Entities.Shared;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter
{
	[DefaultExecutionOrder(2000)]
	[RequireComponent(typeof(Animator))]
	public class AnimationStateAssistant : MonoBehaviour, IComponentContent
	{
		private struct EventContainer
		{
			public AnimatorId.Event Event1;

			public AnimatorId.Event Event2;

			public AnimatorId.Event Event3;

			public AnimatorId.Event Event4;

			public AnimatorStateInfo AnimatorStateInfo;

			public int Count;

			public void Add(AnimatorId.Event e)
			{
			}

			[IsReadOnly]
			public bool IsInvoked(AnimatorId.Event e)
			{
				return false;
			}
		}

		private readonly Dictionary<AnimatorId.Layer, Dictionary<AnimatorId.State, EventContainer>> _events;

		private readonly Dictionary<ValueTuple<AnimatorId.Layer, AnimatorId.State>, int> _enteredStatesByLayer;

		private readonly Dictionary<AnimatorId.State, int> _enteredStates;

		public void Add(int layer, AnimatorId.State state, AnimatorId.Event e, AnimatorStateInfo stateInfo)
		{
		}

		private void Update()
		{
		}

		private void Clear()
		{
		}

		public bool IsInvoked(AnimatorId.Layer layer, AnimatorId.State state, AnimatorId.Event e)
		{
			return false;
		}

		public bool TryGetInfo(AnimatorId.Layer layer, AnimatorId.State state, out AnimatorStateInfo stateInfo)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			stateInfo = default(AnimatorStateInfo);
			return false;
		}

		public bool IsInState(AnimatorId.State state)
		{
			return false;
		}

		public bool IsInState(AnimatorId.Layer layer, AnimatorId.State state)
		{
			return false;
		}

		void IComponentContent.ResetOnDisposeContent()
		{
		}
	}
}
