using System;
using Kefir.InspectorAttributes;
using UnityEngine;

namespace Game.Global.Hardware
{
	[Serializable]
	public class HardwareRequirementsDescription
	{
		[field: SerializeField]
		[field: TooltipIcon("Минимум логических потоков CPU.", null)]
		public int MinProcessorCount { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Минимум ОЗУ в МБ, Unity показывает чуть меньше установленной памяти.", null)]
		public int MinSystemMemoryMb { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Минимум видеопамяти в МБ, меньше - слабая видеокарта.", null)]
		public int MinGraphicsMemoryMb { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Минимальный уровень шейдеров Unity, Значение 50 - это DirectX 11.", null)]
		public int MinGraphicsShaderLevel { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Минимальная версия Windows. Значение 10 - это windows 10 и 11.", null)]
		public int MinOperatingSystemMajorVersion { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Минимальный микрокод Intel 13/14.", null)]
		public int MinIntelMicrocodeRevision { get; private set; }
	}
}
