namespace ErpSample
{
	internal static class Program
	{
		/// <summary>
		///  The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main()
		{
			// To customize application configuration such as set high DPI settings or default font,
			// see https://aka.ms/applicationconfiguration.
			ApplicationConfiguration.Initialize();

			Fundamentals.Person oPerson = new Fundamentals.Person
			{
				Age = 43,
				Name = "Hamed Banaei",
				CellPhone = "09121234567",
			};

			MainForm frmMain = new MainForm(oPerson);
			Application.Run(frmMain);
		}
	}
}