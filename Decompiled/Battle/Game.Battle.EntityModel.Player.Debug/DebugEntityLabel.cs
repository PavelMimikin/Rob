using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Debug;

public class DebugEntityLabel
{
	public DebugEntityLabelCategory Category { get; }

	public string Title { get; }

	public Vector3 Position
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public List<string> Lines { get; }

	public List<int> Ids { get; }

	public DebugEntityLabel(DebugEntityLabelCategory category, string title, Vector3 position)
	{
	}

	public DebugEntityLabel Id(string name, int id)
	{
		return null;
	}

	public DebugEntityLabel Text(string name, string value)
	{
		return null;
	}
}
