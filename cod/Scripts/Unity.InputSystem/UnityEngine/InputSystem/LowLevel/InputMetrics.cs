using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.InputSystem.LowLevel
{
	[Serializable]
	public struct InputMetrics
	{
		public int maxNumDevices
		{
			[IsReadOnly]
			get;
			set; }

		public int currentNumDevices
		{
			[IsReadOnly]
			get;
			set; }

		public int maxStateSizeInBytes
		{
			[IsReadOnly]
			get;
			set; }

		public int currentStateSizeInBytes
		{
			[IsReadOnly]
			get;
			set; }

		public int currentControlCount
		{
			[IsReadOnly]
			get;
			set; }

		public int currentLayoutCount
		{
			[IsReadOnly]
			get;
			set; }

		public int totalEventBytes
		{
			[IsReadOnly]
			get;
			set; }

		public int totalEventCount
		{
			[IsReadOnly]
			get;
			set; }

		public int totalUpdateCount
		{
			[IsReadOnly]
			get;
			set; }

		public double totalEventProcessingTime
		{
			[IsReadOnly]
			get;
			set; }

		public double totalEventLagTime
		{
			[IsReadOnly]
			get;
			set; }

		public float averageEventBytesPerFrame
		{
			get
			{
				return 0f;
			}
		}

		public double averageProcessingTimePerEvent
		{
			get
			{
				return 0.0;
			}
		}

		public double averageLagTimePerEvent
		{
			get
			{
				return 0.0;
			}
		}
	}
}
