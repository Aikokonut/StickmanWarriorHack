namespace VG.Utilites
{
	public class ShowIfAttribute : BaseIfAttribute
	{
		public ShowIfAttribute(string fieldName, object fieldValue = null, ComparsionType comparsionType = ComparsionType.Equals)
			: base(fieldName, fieldValue, comparsionType)
		{
		}
	}
}
