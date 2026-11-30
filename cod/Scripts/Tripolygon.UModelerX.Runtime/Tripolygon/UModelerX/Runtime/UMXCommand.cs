using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public abstract class UMXCommand : ICommand, ISerializationCallbackReceiver
	{
		[SerializeField]
		private string name;

		[SerializeField]
		private bool IsUndo;

		[ReadOnly(true)]
		[Browsable(false)]
		public string Name
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		bool ICommand.IsUndo
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public event EventHandler Executed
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

		public event EventHandler Undone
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

		public override string ToString()
		{
			return null;
		}

		protected virtual void OnExecuted(EventArgs e)
		{
		}

		protected virtual void OnUndone(EventArgs e)
		{
		}

		protected virtual void OnPreExecute()
		{
		}

		protected abstract void OnExecute(UMXCommandContext commandContext);

		protected virtual void OnPostExecute(UMXCommandContext commandContext)
		{
		}

		protected virtual void OnPreUndo()
		{
		}

		protected abstract void OnUndo(UMXCommandContext commandContext);

		internal virtual void OnPostUndo()
		{
		}

		protected virtual void OnValidate()
		{
		}

		protected virtual void OnBeforeSerialize()
		{
		}

		protected virtual void OnAfterDeserialize()
		{
		}

		protected virtual bool OnRedo(UMXCommandContext commandContext)
		{
			return false;
		}

		private void Execute(UMXCommandContext commandContext)
		{
		}

		private void Undo(UMXCommandContext commandContext)
		{
		}

		private void Validate()
		{
		}

		void ICommand.Execute(UMXCommandContext commandContext)
		{
		}

		void ICommand.Undo(UMXCommandContext commandContext)
		{
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
