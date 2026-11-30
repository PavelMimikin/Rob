using Models.Data;
using Models.References.Tattoo;

namespace Models.Models.Tattoos
{
	public class TattoosModel
	{
		private readonly TattoosData _data;

		public TattoosModel(TattoosData data)
		{
		}

		public bool Contains(TattooDescription description)
		{
			return false;
		}

		public void Add(TattooDescription description)
		{
		}

		public bool IsMaxGrade(TattooDescription description)
		{
			return false;
		}

		public int GetGradeIndex(TattooDescription description)
		{
			return 0;
		}

		public void IncGrade(TattooDescription description)
		{
		}

		public void SetGrade(TattooDescription description, int gradeIndex)
		{
		}

		public void Reset(TattooDescription description)
		{
		}

		public void Clear()
		{
		}
	}
}
