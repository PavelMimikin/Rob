using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Models.Models.WorldTickData
{
	public class WorldTickData
	{
		[CompilerGenerated]
		private readonly HashSet<int> _003CMovedEntities_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<int> _003CTriggeredAlarms_003Ek__BackingField;

		[TupleElementNames(new string[] { "Offset", "SimulatedTickIndex" })]
		[CompilerGenerated]
		private readonly HashSet<ValueTuple<int, long>> _003CHitBoxesInterpolateTimes_003Ek__BackingField;

		public HashSet<int> MovedEntities
		{
			[CompilerGenerated]
			get
			{
				return _003CMovedEntities_003Ek__BackingField;
			}
		}

		public HashSet<int> TriggeredAlarms
		{
			[CompilerGenerated]
			get
			{
				return _003CTriggeredAlarms_003Ek__BackingField;
			}
		}

		[TupleElementNames(new string[] { "Offset", "SimulatedTickIndex" })]
		public HashSet<ValueTuple<int, long>> HitBoxesInterpolateTimes
		{
			[CompilerGenerated]
			get
			{
				return _003CHitBoxesInterpolateTimes_003Ek__BackingField;
			}
		}
	}
}
