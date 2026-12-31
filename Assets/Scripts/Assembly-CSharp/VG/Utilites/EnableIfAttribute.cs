namespace VG.Utilites
{
	public class EnableIfAttribute : BaseIfAttribute
	{
		public EnableIfAttribute(string fieldName, object fieldValue = null, ComparsionType comparsionType = ComparsionType.Equals)
			: base(fieldName, fieldValue, comparsionType)
		{
		}
	}
}
