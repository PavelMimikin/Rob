using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Debug
{
	public class DebugEntityLabel
	{
		[CompilerGenerated]
		private readonly DebugEntityLabelCategory _003CCategory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CTitle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly List<string> _003CLines_003Ek__BackingField;

		[CompilerGenerated]
		private readonly List<int> _003CIds_003Ek__BackingField;

		public DebugEntityLabelCategory Category
		{
			[CompilerGenerated]
			get
			{
				return _003CCategory_003Ek__BackingField;
			}
		}

		public string Title
		{
			[CompilerGenerated]
			get
			{
				return _003CTitle_003Ek__BackingField;
			}
		}

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _003CPosition_003Ek__BackingField;
			}
		}

		public List<string> Lines
		{
			[CompilerGenerated]
			get
			{
				return _003CLines_003Ek__BackingField;
			}
		}

		public List<int> Ids
		{
			[CompilerGenerated]
			get
			{
				return _003CIds_003Ek__BackingField;
			}
		}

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
}
