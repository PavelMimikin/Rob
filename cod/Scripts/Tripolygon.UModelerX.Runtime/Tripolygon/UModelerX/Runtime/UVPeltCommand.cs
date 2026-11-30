using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class UVPeltCommand : UVPositionCommand, IUMXCommandUndoLabel
	{
		private ConcurrentDictionary<int, HashSet<int>> islandGroup;

		private Dictionary<int, int> uvID2Index;

		[SerializeField]
		private Vector2[] PeltUVs;

		private UVPeltUnwrapper[] UVPeltUnwrappers;

		private UVPeltUnwrapper.Properties properties;

		string IUMXCommandUndoLabel.UndoRedoLabel
		{
			get
			{
				return null;
			}
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		private void Backup()
		{
		}

		private void Init()
		{
		}

		public UVPeltCommand(UVPeltUnwrapper.Properties properties, int uvChannel)
		{
		}

		public void Assign(UVPeltUnwrapper.Properties properties)
		{
		}
	}
}
