using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace ErpSample;

public partial class MainForm : Form
{
	private Fundamentals.Person _person = null;

	public MainForm(Fundamentals.Person person)
	{
		InitializeComponent();

		_person = person;
	}

	private void MainForm_Load(object sender, EventArgs e)
	{
		txtName.Text = _person.Name;
		txtAddress.Text = _person.Address;
		txtAge.Text = _person.Age.ToString();
		txtCellPhone.Text = _person.CellPhone;
		txtPostalCode.Text = _person.PostalCode.ToString();

		var Methods =
			_person
			.GetType()
			.GetMethods()
			.Where(m => m.IsPublic)
			.Where(m => m.IsStatic == false)
			.Where(m => m.IsSpecialName == false)
			.Where(m => (typeof(object)).GetMethods().Select(m => m.Name).ToList().Contains(m.Name) == false)
			.ToList();

		List<ComboItem> ComboItems = new List<ComboItem>();

		foreach (var method in Methods)
		{
			var attribute = (DisplayNameAttribute)method.GetCustomAttributes(typeof(DisplayNameAttribute), false).SingleOrDefault();

			ComboItems.Add(new ComboItem
			{
				Key = method.Name,
				Value = attribute.DisplayName
			});
		}

		cmbActions.DataSource = ComboItems;
		cmbActions.ValueMember = "Key";
		cmbActions.DisplayMember = "Value";
		cmbActions.SelectedIndex = 0;
	}

	private void btnInvokeAction_Click(object sender, EventArgs e)
	{
		var SelectedMethod =
			_person
			.GetType()
			.GetMethods()
			.Where(m => m.Name == cmbActions.SelectedValue)
			.FirstOrDefault();

		var result = SelectedMethod.Invoke(_person, null);

		MessageBox.Show(result.ToString());
	}
}
