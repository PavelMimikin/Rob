using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	internal sealed class UMXCommandTransaction : UMXCommand, ICommandTransaction, ICommandGroup, ICommandPrefabModels
	{
		private List<ICommand> commandList;

		[SerializeReference]
		private ICommand[] commands;

		private bool isDisposed;

		public bool IsModified
		{
			get
			{
				return false;
			}
		}

		private IList<ICommand> CommandList
		{
			get
			{
				return null;
			}
		}

		IEnumerable<ICommand> ICommandGroup.Commands
		{
			get
			{
				return null;
			}
		}

		public void Add(ICommand command)
		{
		}

		public bool Contains(ICommand command)
		{
			return false;
		}

		public void Commit()
		{
		}

		public void Rollback()
		{
		}

		public void Dispose()
		{
		}

		protected override void OnBeforeSerialize()
		{
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		int[] ICommandPrefabModels.GetPrefabModelers()
		{
			return null;
		}
	}
}
