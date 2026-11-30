using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

namespace Utils.UiState
{
	public abstract class StateElementBase : MonoBehaviour
	{
		[SerializeField]
		private int _state;

		[SerializeField]
		[Obsolete("fix in TPSO-56783")]
		private bool _isLocked;

		public virtual int State
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public abstract string StateName { get; }

		public abstract int MaxState { get; }

		[Obsolete("fix in TPSO-56783")]
		protected internal void SetLocked(bool isLocked)
		{
		}

		public abstract void SetState(string stateName);

		public abstract bool IsStatesExists();

		public abstract void ApplyStateToTarget(int index);

		public abstract void ApplyStateToTarget(string stateName);

		public abstract void TakeTargetToState(int index);

		public abstract void TakeTargetToState(string stateName);
	}
	public abstract class StateElementBase<TStateInfo> : StateElementBase where TStateInfo : StateInfo, new()
	{
		[SerializeField]
		protected List<TStateInfo> _states;

		public override string StateName
		{
			get
			{
				return null;
			}
		}

		public override int MaxState
		{
			get
			{
				return 0;
			}
		}

		public List<TStateInfo> States
		{
			get
			{
				return null;
			}
		}

		public TStateInfo Current
		{
			get
			{
				return null;
			}
		}

		public override bool IsStatesExists()
		{
			return false;
		}

		protected virtual void OnDestroy()
		{
		}

		public override void SetState(string stateName)
		{
		}

		[CanBeNull]
		public TStateInfo GetState(string stateName)
		{
			return null;
		}

		public virtual int GetStateIndex(string stateName)
		{
			return 0;
		}
	}
}
