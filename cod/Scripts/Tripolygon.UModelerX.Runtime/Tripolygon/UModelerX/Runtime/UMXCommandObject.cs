using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	internal sealed class UMXCommandObject : ScriptableObject, ISerializationCallbackReceiver
	{
		private static readonly Dictionary<ICommand, UMXCommandObject> CommandObjectByCommand;

		private ICommand originalCommand;

		[SerializeReference]
		private ICommand command;

		public ICommand Command
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static UMXCommandObject GetObject(ICommand command)
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}

		public static void Clear()
		{
		}

		public void Redo()
		{
		}

		public void Undo()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void RefreshCommand()
		{
		}

		private static void Copy(ICommand sourceCommand, ICommand destCommand)
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
