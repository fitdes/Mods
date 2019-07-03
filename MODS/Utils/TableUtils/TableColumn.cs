namespace MODS.Utils.TableUtils
{
	public class TableColumn
	{
		public string SqlColumnName { get; set; }
		public string HeaderName { get; set; } = null;	//use underscores _ in place of spaces, will be replaced automatically
		public string Html { get; set; } = null;
	}
}