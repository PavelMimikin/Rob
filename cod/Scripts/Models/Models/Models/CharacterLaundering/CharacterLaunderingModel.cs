using Models.Data;

namespace Models.Models.CharacterLaundering
{
	public class CharacterLaunderingModel
	{
		private readonly CharacterLaunderingData _data;

		public int DirtyAmount
		{
			get
			{
				return 0;
			}
		}

		public int CleanAmount
		{
			get
			{
				return 0;
			}
		}

		public long LastTickTs
		{
			get
			{
				return 0L;
			}
		}

		public CharacterLaunderingModel(CharacterLaunderingData data)
		{
		}

		public void Set(int dirtyAmount, int cleanAmount, long lastTickTs)
		{
		}

		public void Clear()
		{
		}
	}
}
