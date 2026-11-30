using System;
using System.Collections.Generic;
using UnityEngine;

namespace Utils.UiState
{
	[ExecuteInEditMode]
	public class StateGroup : StateElementBase<StateInfo>
	{
		[SerializeField]
		private List<StateElementBase> _elements;

		private bool _needSkipAwake;

		private bool _wasApplied;

		public override int State
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public override string StateName
		{
			get
			{
				return null;
			}
		}

		public List<StateElementBase> Elements
		{
			get
			{
				return null;
			}
		}

		private void Awake()
		{
		}

		private StateElementBase GetElement(int i)
		{
			return null;
		}

		public override void SetState(string stateName)
		{
		}

		public override bool IsStatesExists()
		{
			return false;
		}

		public override int GetStateIndex(string stateName)
		{
			return 0;
		}

		public override void ApplyStateToTarget(int index)
		{
		}

		public override void ApplyStateToTarget(string stateName)
		{
		}

		public override void TakeTargetToState(int index)
		{
		}

		public override void TakeTargetToState(string stateName)
		{
		}

		private void SetElementsState(string stateName)
		{
		}

		[Obsolete("fix in TPSO-56783")]
		protected override void OnDestroy()
		{
		}
	}
}
