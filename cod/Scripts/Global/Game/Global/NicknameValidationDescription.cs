using UI;
using UnityEngine;

namespace Game.Global
{
	[CreateAssetMenu(fileName = "NicknameValidationDescription", menuName = "ScriptableObjects/NicknameValidationDescription")]
	public class NicknameValidationDescription : ScriptableObject
	{
		[SerializeField]
		private Text _empty;

		[SerializeField]
		private Text _invalidLength;

		[SerializeField]
		private Text _containsOnlyNumbers;

		[SerializeField]
		private Text _firstOrLastCharAreSpace;

		[SerializeField]
		private Text _moreThanTwoSpacesInRow;

		[SerializeField]
		private Text _containsSpecialSymbols;

		[SerializeField]
		private Text _internalError;

		public Text Empty
		{
			get
			{
				return null;
			}
		}

		public Text InvalidLength
		{
			get
			{
				return null;
			}
		}

		public Text ContainsOnlyNumbers
		{
			get
			{
				return null;
			}
		}

		public Text FirstOrLastCharAreSpace
		{
			get
			{
				return null;
			}
		}

		public Text MoreThanTwoSpacesInRow
		{
			get
			{
				return null;
			}
		}

		public Text ContainsSpecialSymbols
		{
			get
			{
				return null;
			}
		}

		public Text InternalError
		{
			get
			{
				return null;
			}
		}
	}
}
