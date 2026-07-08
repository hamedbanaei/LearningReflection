namespace ErpSample
{
	partial class MainForm
	{
		/// <summary>
		///  Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		///  Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			cmbActions = new ComboBox();
			lblActions = new Label();
			grpActionsGroup = new GroupBox();
			btnInvokeAction = new Button();
			grpProperties = new GroupBox();
			lblPostalCode = new Label();
			lblAddress = new Label();
			lblCellPhone = new Label();
			lblAge = new Label();
			lblName = new Label();
			txtName = new TextBox();
			txtPostalCode = new TextBox();
			txtAddress = new TextBox();
			txtCellPhone = new TextBox();
			txtAge = new TextBox();
			grpActionsGroup.SuspendLayout();
			grpProperties.SuspendLayout();
			SuspendLayout();
			// 
			// cmbActions
			// 
			cmbActions.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			cmbActions.FormattingEnabled = true;
			cmbActions.Location = new Point(110, 38);
			cmbActions.Name = "cmbActions";
			cmbActions.Size = new Size(532, 40);
			cmbActions.TabIndex = 0;
			// 
			// lblActions
			// 
			lblActions.AutoSize = true;
			lblActions.Location = new Point(12, 41);
			lblActions.Name = "lblActions";
			lblActions.Size = new Size(92, 32);
			lblActions.TabIndex = 1;
			lblActions.Text = "&Actions";
			// 
			// grpActionsGroup
			// 
			grpActionsGroup.Controls.Add(btnInvokeAction);
			grpActionsGroup.Controls.Add(cmbActions);
			grpActionsGroup.Controls.Add(lblActions);
			grpActionsGroup.Dock = DockStyle.Top;
			grpActionsGroup.Location = new Point(0, 0);
			grpActionsGroup.Name = "grpActionsGroup";
			grpActionsGroup.Size = new Size(853, 92);
			grpActionsGroup.TabIndex = 2;
			grpActionsGroup.TabStop = false;
			grpActionsGroup.Text = "Actions Area";
			// 
			// btnInvokeAction
			// 
			btnInvokeAction.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			btnInvokeAction.Location = new Point(648, 33);
			btnInvokeAction.Name = "btnInvokeAction";
			btnInvokeAction.Size = new Size(198, 46);
			btnInvokeAction.TabIndex = 2;
			btnInvokeAction.Text = "&Invoke Action";
			btnInvokeAction.UseVisualStyleBackColor = true;
			btnInvokeAction.Click += btnInvokeAction_Click;
			// 
			// grpProperties
			// 
			grpProperties.Controls.Add(lblPostalCode);
			grpProperties.Controls.Add(lblAddress);
			grpProperties.Controls.Add(lblCellPhone);
			grpProperties.Controls.Add(lblAge);
			grpProperties.Controls.Add(lblName);
			grpProperties.Controls.Add(txtName);
			grpProperties.Controls.Add(txtPostalCode);
			grpProperties.Controls.Add(txtAddress);
			grpProperties.Controls.Add(txtCellPhone);
			grpProperties.Controls.Add(txtAge);
			grpProperties.Dock = DockStyle.Fill;
			grpProperties.Location = new Point(0, 92);
			grpProperties.Name = "grpProperties";
			grpProperties.Size = new Size(853, 268);
			grpProperties.TabIndex = 3;
			grpProperties.TabStop = false;
			grpProperties.Text = "Properties";
			// 
			// lblPostalCode
			// 
			lblPostalCode.AutoSize = true;
			lblPostalCode.Location = new Point(6, 221);
			lblPostalCode.Name = "lblPostalCode";
			lblPostalCode.Size = new Size(132, 32);
			lblPostalCode.TabIndex = 9;
			lblPostalCode.Text = "&PostalCode";
			// 
			// lblAddress
			// 
			lblAddress.AutoSize = true;
			lblAddress.Location = new Point(6, 176);
			lblAddress.Name = "lblAddress";
			lblAddress.Size = new Size(98, 32);
			lblAddress.TabIndex = 8;
			lblAddress.Text = "A&ddress";
			// 
			// lblCellPhone
			// 
			lblCellPhone.AutoSize = true;
			lblCellPhone.Location = new Point(6, 131);
			lblCellPhone.Name = "lblCellPhone";
			lblCellPhone.Size = new Size(122, 32);
			lblCellPhone.TabIndex = 7;
			lblCellPhone.Text = "&CellPhone";
			// 
			// lblAge
			// 
			lblAge.AutoSize = true;
			lblAge.Location = new Point(6, 86);
			lblAge.Name = "lblAge";
			lblAge.Size = new Size(56, 32);
			lblAge.TabIndex = 6;
			lblAge.Text = "A&ge";
			// 
			// lblName
			// 
			lblName.AutoSize = true;
			lblName.Location = new Point(6, 41);
			lblName.Name = "lblName";
			lblName.Size = new Size(78, 32);
			lblName.TabIndex = 5;
			lblName.Text = "&Name";
			// 
			// txtName
			// 
			txtName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			txtName.Location = new Point(144, 38);
			txtName.Name = "txtName";
			txtName.Size = new Size(697, 39);
			txtName.TabIndex = 4;
			// 
			// txtPostalCode
			// 
			txtPostalCode.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			txtPostalCode.Location = new Point(144, 218);
			txtPostalCode.Name = "txtPostalCode";
			txtPostalCode.Size = new Size(697, 39);
			txtPostalCode.TabIndex = 3;
			// 
			// txtAddress
			// 
			txtAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			txtAddress.Location = new Point(144, 173);
			txtAddress.Name = "txtAddress";
			txtAddress.Size = new Size(697, 39);
			txtAddress.TabIndex = 2;
			// 
			// txtCellPhone
			// 
			txtCellPhone.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			txtCellPhone.Location = new Point(144, 128);
			txtCellPhone.Name = "txtCellPhone";
			txtCellPhone.Size = new Size(697, 39);
			txtCellPhone.TabIndex = 1;
			// 
			// txtAge
			// 
			txtAge.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			txtAge.Location = new Point(144, 83);
			txtAge.Name = "txtAge";
			txtAge.Size = new Size(697, 39);
			txtAge.TabIndex = 0;
			// 
			// MainForm
			// 
			AutoScaleDimensions = new SizeF(13F, 32F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(853, 360);
			Controls.Add(grpProperties);
			Controls.Add(grpActionsGroup);
			MinimumSize = new Size(0, 431);
			Name = "MainForm";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Main Form";
			Load += MainForm_Load;
			grpActionsGroup.ResumeLayout(false);
			grpActionsGroup.PerformLayout();
			grpProperties.ResumeLayout(false);
			grpProperties.PerformLayout();
			ResumeLayout(false);
		}

		#endregion

		private ComboBox cmbActions;
		private Label lblActions;
		private GroupBox grpActionsGroup;
		private Button btnInvokeAction;
		private GroupBox grpProperties;
		private Label lblPostalCode;
		private Label lblAddress;
		private Label lblCellPhone;
		private Label lblAge;
		private Label lblName;
		private TextBox txtName;
		private TextBox txtPostalCode;
		private TextBox txtAddress;
		private TextBox txtCellPhone;
		private TextBox txtAge;
	}
}
