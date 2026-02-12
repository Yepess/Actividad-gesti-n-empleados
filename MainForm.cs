using System;
using System.Drawing;
using System.Windows.Forms;

namespace EmployeeApp
{
    class MainForm : Form
    {
        private EmployeeService service = new EmployeeService();

        // Colors
        private Color colorPrimary    = Color.FromArgb(37, 99, 235);
        private Color colorSuccess    = Color.FromArgb(22, 163, 74);
        private Color colorDanger     = Color.FromArgb(220, 38, 38);
        private Color colorWarning    = Color.FromArgb(217, 119, 6);
        private Color colorBackground = Color.FromArgb(241, 245, 249);
        private Color colorCard       = Color.White;
        private Color colorText       = Color.FromArgb(30, 41, 59);

        // Main panels
        private Panel panelSidebar = new Panel();
        private Panel panelContent = new Panel();

        // Sidebar buttons
        private Button btnRegister     = new Button();
        private Button btnSearch       = new Button();
        private Button btnUpdateStatus = new Button();
        private Button btnEndContract  = new Button();
        private Button btnListAll      = new Button();

        // Content panels
        private Panel panelRegister     = new Panel();
        private Panel panelSearch       = new Panel();
        private Panel panelUpdateStatus = new Panel();
        private Panel panelEndContract  = new Panel();
        private Panel panelList         = new Panel();

        public MainForm()
        {
            SetupWindow();
            SetupSidebar();
            SetupPanelRegister();
            SetupPanelSearch();
            SetupPanelUpdateStatus();
            SetupPanelEndContract();
            SetupPanelList();

            ShowPanel(panelRegister, btnRegister);
        }

        // -------------------------------------------------------
        // WINDOW
        // -------------------------------------------------------
        private void SetupWindow()
        {
            this.Text          = "Employee Management System";
            this.Size          = new Size(1000, 650);
            this.MinimumSize   = new Size(900, 600);
            this.BackColor     = colorBackground;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font          = new Font("Segoe UI", 10f);

            panelSidebar.Dock      = DockStyle.Left;
            panelSidebar.Width     = 210;
            panelSidebar.BackColor = colorPrimary;

            panelContent.Dock      = DockStyle.Fill;
            panelContent.BackColor = colorBackground;
            panelContent.Padding   = new Padding(30, 20, 30, 20);

            this.Controls.Add(panelContent);
            this.Controls.Add(panelSidebar);
        }

        // -------------------------------------------------------
        // SIDEBAR
        // -------------------------------------------------------
        private void SetupSidebar()
        {
            Label title     = new Label();
            title.Text      = "Employees";
            title.ForeColor = Color.White;
            title.Font      = new Font("Segoe UI", 14f, FontStyle.Bold);
            title.Dock      = DockStyle.Top;
            title.Height    = 70;
            title.TextAlign = ContentAlignment.MiddleCenter;
            panelSidebar.Controls.Add(title);

            StyleSidebarButton(btnRegister,     "  Register Employee");
            StyleSidebarButton(btnSearch,       "  Search Employee");
            StyleSidebarButton(btnUpdateStatus, "  Update Status");
            StyleSidebarButton(btnEndContract,  "  End Contract");
            StyleSidebarButton(btnListAll,      "  All Employees");

            btnRegister.Click     += (s, e) => ShowPanel(panelRegister, btnRegister);
            btnSearch.Click       += (s, e) => ShowPanel(panelSearch, btnSearch);
            btnUpdateStatus.Click += (s, e) => ShowPanel(panelUpdateStatus, btnUpdateStatus);
            btnEndContract.Click  += (s, e) => ShowPanel(panelEndContract, btnEndContract);
            btnListAll.Click      += (s, e) => { ShowPanel(panelList, btnListAll); RefreshList(); };

            // Add in reverse order because Dock=Top stacks bottom-up
            panelSidebar.Controls.Add(btnListAll);
            panelSidebar.Controls.Add(btnEndContract);
            panelSidebar.Controls.Add(btnUpdateStatus);
            panelSidebar.Controls.Add(btnSearch);
            panelSidebar.Controls.Add(btnRegister);
        }

        private void StyleSidebarButton(Button btn, string text)
        {
            btn.Text      = text;
            btn.Dock      = DockStyle.Top;
            btn.Height    = 50;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize         = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(59, 130, 246);
            btn.BackColor = colorPrimary;
            btn.ForeColor = Color.White;
            btn.Font      = new Font("Segoe UI", 10f);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding   = new Padding(20, 0, 0, 0);
            btn.Cursor    = Cursors.Hand;
        }

        private void ShowPanel(Panel target, Button active)
        {
            panelRegister.Visible     = false;
            panelSearch.Visible       = false;
            panelUpdateStatus.Visible = false;
            panelEndContract.Visible  = false;
            panelList.Visible         = false;

            foreach (Control c in panelSidebar.Controls)
                if (c is Button b) b.BackColor = colorPrimary;

            target.Visible   = true;
            active.BackColor = Color.FromArgb(29, 78, 216);
        }

        // -------------------------------------------------------
        // PANEL: REGISTER EMPLOYEE
        // -------------------------------------------------------
        private void SetupPanelRegister()
        {
            panelRegister.Dock      = DockStyle.Fill;
            panelRegister.Visible   = false;
            panelRegister.BackColor = colorBackground;
            panelContent.Controls.Add(panelRegister);

            Label heading    = MakeHeading("Register New Employee");
            heading.Location = new Point(0, 0);
            heading.Size     = new Size(600, 45);
            panelRegister.Controls.Add(heading);

            Panel card    = MakeCard(500, 395);
            card.Location = new Point(0, 55);
            panelRegister.Controls.Add(card);

            TextBox txtFirstName = MakeInput();
            TextBox txtLastName  = MakeInput();
            TextBox txtPosition  = MakeInput();
            TextBox txtSalary    = MakeInput();

            DateTimePicker dtpStart = new DateTimePicker();
            dtpStart.Format = DateTimePickerFormat.Short;
            dtpStart.Width  = 340;
            dtpStart.Font   = new Font("Segoe UI", 10f);

            Label  lblResult = MakeResultLabel();
            Button btnSave   = MakeButton("Save Employee", colorSuccess);

            btnSave.Click += (s, e) =>
            {
                string error = service.RegisterEmployee(
                    txtFirstName.Text, txtLastName.Text,
                    txtPosition.Text,  txtSalary.Text,
                    dtpStart.Value.ToString("dd/MM/yyyy"));

                if (error != string.Empty)
                    ShowError(lblResult, error);
                else
                {
                    ShowSuccess(lblResult, "Employee registered successfully!");
                    txtFirstName.Clear();
                    txtLastName.Clear();
                    txtPosition.Clear();
                    txtSalary.Clear();
                }
            };

            int y = 20;
            PlaceRow(card, "First Name *", txtFirstName, ref y);
            PlaceRow(card, "Last Name *",  txtLastName,  ref y);
            PlaceRow(card, "Position *",   txtPosition,  ref y);
            PlaceRow(card, "Salary *",     txtSalary,    ref y);
            PlaceRow(card, "Start Date *", dtpStart,     ref y);

            y += 10;
            btnSave.Location   = new Point(20, y);
            lblResult.Location = new Point(20, y + 50);
            card.Controls.Add(btnSave);
            card.Controls.Add(lblResult);
        }

        // -------------------------------------------------------
        // PANEL: SEARCH EMPLOYEE
        // -------------------------------------------------------
        private void SetupPanelSearch()
        {
            panelSearch.Dock      = DockStyle.Fill;
            panelSearch.Visible   = false;
            panelSearch.BackColor = colorBackground;
            panelContent.Controls.Add(panelSearch);

            Label heading    = MakeHeading("Search Employee");
            heading.Location = new Point(0, 0);
            heading.Size     = new Size(600, 45);
            panelSearch.Controls.Add(heading);

            Panel card    = MakeCard(500, 310);
            card.Location = new Point(0, 55);
            panelSearch.Controls.Add(card);

            TextBox txtId = MakeInput();
            txtId.Width   = 150;

            Label lblResult    = MakeResultLabel();
            lblResult.AutoSize = false;
            lblResult.Size     = new Size(460, 165);
            lblResult.Font     = new Font("Consolas", 10f);

            Button btnFind = MakeButton("Search", colorPrimary);
            btnFind.Click += (s, e) =>
            {
                if (!int.TryParse(txtId.Text, out int id) || id <= 0)
                {
                    ShowError(lblResult, "Please enter a valid numeric ID.");
                    return;
                }
                Employee? found = service.GetById(id);
                if (found == null)
                    ShowError(lblResult, "No employee found with ID " + id + ".");
                else
                    ShowSuccess(lblResult,
                        "ID:           " + found.Id                     + "\r\n" +
                        "Full Name:    " + found.FullName                + "\r\n" +
                        "Position:     " + found.Position                + "\r\n" +
                        "Salary:       $" + found.Salary.ToString("N2") + "\r\n" +
                        "Status:       " + found.Status                  + "\r\n" +
                        "Start Date:   " + found.StartDate               + "\r\n" +
                        "Contract End: " + found.ContractEndDate);
            };

            int y = 20;
            PlaceRow(card, "Employee ID *", txtId, ref y);
            y += 10;
            btnFind.Location   = new Point(20, y);
            lblResult.Location = new Point(20, y + 55);
            card.Controls.Add(btnFind);
            card.Controls.Add(lblResult);
        }

        // -------------------------------------------------------
        // PANEL: UPDATE STATUS
        // -------------------------------------------------------
        private void SetupPanelUpdateStatus()
        {
            panelUpdateStatus.Dock      = DockStyle.Fill;
            panelUpdateStatus.Visible   = false;
            panelUpdateStatus.BackColor = colorBackground;
            panelContent.Controls.Add(panelUpdateStatus);

            Label heading    = MakeHeading("Update Employee Status");
            heading.Location = new Point(0, 0);
            heading.Size     = new Size(600, 45);
            panelUpdateStatus.Controls.Add(heading);

            Panel card    = MakeCard(500, 225);
            card.Location = new Point(0, 55);
            panelUpdateStatus.Controls.Add(card);

            TextBox txtId = MakeInput();
            txtId.Width   = 150;

            ComboBox cboStatus      = new ComboBox();
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Width         = 200;
            cboStatus.Font          = new Font("Segoe UI", 10f);
            cboStatus.Items.AddRange(service.GetAllowedStatuses());

            Label  lblResult  = MakeResultLabel();
            Button btnUpdate  = MakeButton("Update Status", colorWarning);

            btnUpdate.Click += (s, e) =>
            {
                if (!int.TryParse(txtId.Text, out int id) || id <= 0)
                {
                    ShowError(lblResult, "Please enter a valid numeric ID.");
                    return;
                }
                if (cboStatus.SelectedItem == null)
                {
                    ShowError(lblResult, "Please select a status.");
                    return;
                }
                string error = service.UpdateStatus(id, cboStatus.SelectedItem.ToString()!);
                if (error != string.Empty) ShowError(lblResult, error);
                else ShowSuccess(lblResult, "Status updated successfully!");
            };

            int y = 20;
            PlaceRow(card, "Employee ID *", txtId,     ref y);
            PlaceRow(card, "New Status *",  cboStatus, ref y);
            y += 10;
            btnUpdate.Location  = new Point(20, y);
            lblResult.Location  = new Point(20, y + 50);
            card.Controls.Add(btnUpdate);
            card.Controls.Add(lblResult);
        }

        // -------------------------------------------------------
        // PANEL: END CONTRACT
        // -------------------------------------------------------
        private void SetupPanelEndContract()
        {
            panelEndContract.Dock      = DockStyle.Fill;
            panelEndContract.Visible   = false;
            panelEndContract.BackColor = colorBackground;
            panelContent.Controls.Add(panelEndContract);

            Label heading    = MakeHeading("End Employee Contract");
            heading.Location = new Point(0, 0);
            heading.Size     = new Size(600, 45);
            panelEndContract.Controls.Add(heading);

            Panel card    = MakeCard(500, 225);
            card.Location = new Point(0, 55);
            panelEndContract.Controls.Add(card);

            TextBox txtId = MakeInput();
            txtId.Width   = 150;

            DateTimePicker dtpEnd = new DateTimePicker();
            dtpEnd.Format = DateTimePickerFormat.Short;
            dtpEnd.Width  = 340;
            dtpEnd.Font   = new Font("Segoe UI", 10f);

            Label  lblResult = MakeResultLabel();
            Button btnEnd    = MakeButton("End Contract", colorDanger);

            btnEnd.Click += (s, e) =>
            {
                if (!int.TryParse(txtId.Text, out int id) || id <= 0)
                {
                    ShowError(lblResult, "Please enter a valid numeric ID.");
                    return;
                }
                string error = service.EndContract(id, dtpEnd.Value.ToString("dd/MM/yyyy"));
                if (error != string.Empty) ShowError(lblResult, error);
                else ShowSuccess(lblResult, "Contract ended. Status set to Inactive.");
            };

            int y = 20;
            PlaceRow(card, "Employee ID *",       txtId,  ref y);
            PlaceRow(card, "Contract End Date *", dtpEnd, ref y);
            y += 10;
            btnEnd.Location    = new Point(20, y);
            lblResult.Location = new Point(20, y + 50);
            card.Controls.Add(btnEnd);
            card.Controls.Add(lblResult);
        }

        // -------------------------------------------------------
        // PANEL: LIST ALL
        // -------------------------------------------------------
        private DataGridView gridEmployees = new DataGridView();

        private void SetupPanelList()
        {
            panelList.Dock      = DockStyle.Fill;
            panelList.Visible   = false;
            panelList.BackColor = colorBackground;
            panelContent.Controls.Add(panelList);

            Label heading  = MakeHeading("All Employees");
            heading.Dock   = DockStyle.Top;
            heading.Height = 45;
            panelList.Controls.Add(heading);

            gridEmployees.Dock                = DockStyle.Fill;
            gridEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridEmployees.ReadOnly            = true;
            gridEmployees.AllowUserToAddRows  = false;
            gridEmployees.BackgroundColor     = colorCard;
            gridEmployees.BorderStyle         = BorderStyle.None;
            gridEmployees.GridColor           = Color.FromArgb(226, 232, 240);
            gridEmployees.RowHeadersVisible   = false;
            gridEmployees.Font                = new Font("Segoe UI", 10f);
            gridEmployees.ColumnHeadersHeight = 40;
            gridEmployees.RowTemplate.Height  = 36;
            gridEmployees.SelectionMode       = DataGridViewSelectionMode.FullRowSelect;

            gridEmployees.ColumnHeadersDefaultCellStyle.BackColor = colorPrimary;
            gridEmployees.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gridEmployees.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 10f, FontStyle.Bold);
            gridEmployees.EnableHeadersVisualStyles               = false;
            gridEmployees.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            panelList.Controls.Add(gridEmployees);
        }

        private void RefreshList()
        {
            var employees = service.GetAll();
            gridEmployees.Rows.Clear();
            gridEmployees.Columns.Clear();

            gridEmployees.Columns.Add("Id",              "ID");
            gridEmployees.Columns.Add("FullName",        "Full Name");
            gridEmployees.Columns.Add("Position",        "Position");
            gridEmployees.Columns.Add("Salary",          "Salary");
            gridEmployees.Columns.Add("Status",          "Status");
            gridEmployees.Columns.Add("StartDate",       "Start Date");
            gridEmployees.Columns.Add("ContractEndDate", "Contract End");

            if (employees.Count == 0)
            {
                gridEmployees.Rows.Add("-", "No employees registered yet.", "", "", "", "", "");
                return;
            }

            for (int i = 0; i < employees.Count; i++)
            {
                Employee e = employees[i];
                int row = gridEmployees.Rows.Add(
                    e.Id, e.FullName, e.Position,
                    "$" + e.Salary.ToString("N2"),
                    e.Status, e.StartDate, e.ContractEndDate);

                DataGridViewCell statusCell = gridEmployees.Rows[row].Cells["Status"];
                if (e.Status == "Active")        statusCell.Style.ForeColor = colorSuccess;
                else if (e.Status == "Inactive") statusCell.Style.ForeColor = colorDanger;
                else                             statusCell.Style.ForeColor = colorWarning;
                statusCell.Style.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            }
        }

        // -------------------------------------------------------
        // HELPERS
        // -------------------------------------------------------

        // Places a label then its input field top-to-bottom using absolute Y
        private void PlaceRow(Panel card, string labelText, Control input, ref int y)
        {
            Label lbl     = new Label();
            lbl.Text      = labelText;
            lbl.Font      = new Font("Segoe UI", 9f, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(71, 85, 105);
            lbl.Location  = new Point(20, y);
            lbl.AutoSize  = true;
            card.Controls.Add(lbl);

            y             += 22;
            input.Location = new Point(20, y);
            card.Controls.Add(input);

            y += input.Height + 18;
        }

        private Label MakeHeading(string text)
        {
            Label lbl     = new Label();
            lbl.Text      = text;
            lbl.Font      = new Font("Segoe UI", 16f, FontStyle.Bold);
            lbl.ForeColor = colorText;
            lbl.AutoSize  = true;
            return lbl;
        }

        private Panel MakeCard(int width, int height)
        {
            Panel card      = new Panel();
            card.Size       = new Size(width, height);
            card.BackColor  = colorCard;
            return card;
        }

        private TextBox MakeInput()
        {
            TextBox txt     = new TextBox();
            txt.Width       = 340;
            txt.Height      = 32;
            txt.Font        = new Font("Segoe UI", 10f);
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.BackColor   = Color.FromArgb(248, 250, 252);
            return txt;
        }

        private Button MakeButton(string text, Color color)
        {
            Button btn    = new Button();
            btn.Text      = text;
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font      = new Font("Segoe UI", 10f, FontStyle.Bold);
            btn.Size      = new Size(180, 40);
            btn.Cursor    = Cursors.Hand;
            return btn;
        }

        private Label MakeResultLabel()
        {
            Label lbl   = new Label();
            lbl.AutoSize = true;
            lbl.Font     = new Font("Segoe UI", 10f);
            lbl.Text     = string.Empty;
            return lbl;
        }

        private void ShowError(Label lbl, string message)
        {
            lbl.ForeColor = colorDanger;
            lbl.Text      = "  " + message;
        }

        private void ShowSuccess(Label lbl, string message)
        {
            lbl.ForeColor = colorSuccess;
            lbl.Text      = "  " + message;
        }
    }
}
