using Unity.Burst;
using UnityEngine;

namespace Utils.WwiseTPSO.Runtime.AudioInput
{
	internal static class AkAudioInputSlots
	{
		private struct SlotsTable
		{
			public int CurrentCount;

			public unsafe fixed uint PlayingIds[64];

			public unsafe fixed long DataPointers[64];
		}

		private const int _count = 64;

		private static readonly SharedStatic<SlotsTable> _table;

		private unsafe static SlotsTable* Table
		{
			get
			{
				return null;
			}
		}

		[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
		private static void Clear()
		{
		}

		public unsafe static bool Add(uint playingId, AudioInputBufferData* audioBufferDataPointer)
		{
			return false;
		}

		public unsafe static AudioInputBufferData* Get(uint playingId)
		{
			return null;
		}

		public unsafe static AudioInputBufferData* Remove(uint playingId)
		{
			return null;
		}
	}
}
