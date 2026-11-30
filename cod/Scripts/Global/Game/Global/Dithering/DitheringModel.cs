using UnityEngine;

namespace Game.Global.Dithering
{
	public class DitheringModel
	{
		private int _disableCounter;

		public bool IsActive { get; set; }

		public float Alpha { get; set; }

		public Vector3 OffsetByState { get; set; }

		public bool Enabled
		{
			get
			{
				return false;
			}
		}

		public void SetDisabled()
		{
		}

		public void RemoveDisabled()
		{
		}
	}
}
