using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.Localization.SmartFormat.Core.Parsing;
using UnityEngine.Localization.SmartFormat.PersistentVariables;
using UnityEngine.Localization.Tables;

namespace UnityEngine.Localization.SmartFormat.Core.Formatting
{
	public class FormatCache
	{
		[CompilerGenerated]
		private readonly Dictionary<string, object> _003CCachedObjects_003Ek__BackingField;

		public LocalizationTable Table;

		[CompilerGenerated]
		private readonly List<IVariableValueChanged> _003CVariableTriggers_003Ek__BackingField;

		public Format Format { get; set; }

		public Dictionary<string, object> CachedObjects
		{
			[CompilerGenerated]
			get
			{
				return _003CCachedObjects_003Ek__BackingField;
			}
		}

		public IVariableGroup LocalVariables { get; set; }

		public List<IVariableValueChanged> VariableTriggers
		{
			[CompilerGenerated]
			get
			{
				return _003CVariableTriggers_003Ek__BackingField;
			}
		}
	}
}
