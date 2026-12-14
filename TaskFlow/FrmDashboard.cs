
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace TaskFlow
{
    public partial class FrmDashboard : Form
    {
        private DataGridView dgvTasks;
        private TextBox txtTaskName;
        private ComboBox cmbPriority;
        private Button btnAddTask;

        private Label lblTotal;
        private Label lblPending;
        private Label lblCompleted;
        private Label lblFeedback;

        private int editingRowIndex = -1;

        private readonly Color plum =
            Color.FromArgb(38, 30, 57);

        private readonly Color purple =
            Color.FromArgb(116, 87, 168);

        private readonly Color background =
            Color.FromArgb(247, 245, 251);

        private readonly Color muted =
            Color.FromArgb(120, 113, 135);

        public FrmDashboard()
        {
            InitializeComponent();
            InitializeDashboard();
            LoadSavedTasks();
        }

        private void InitializeDashboard()
        {
            Text = "TaskFlow | Your Productivity Workspace";
            Size = new Size(1250, 820);
            MinimumSize = new Size(1100, 750);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = background;
            Font = new Font("Segoe UI", 10);

            // TOP HEADER
            Panel header = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(1250, 115),
                BackColor = plum
            };

            Label lblBrand = new Label
            {
                Text = "taskflow.",
                Font = new Font("Segoe UI", 27, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(42, 10),
                AutoSize = true
            };

            Label lblTagline = new Label
            {
                Text = "YOUR WORKSPACE. YOUR PROGRESS.",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(199, 185, 222),
                Location = new Point(46, 63),
                AutoSize = true
            };

            Label lblDate = new Label
            {
                Text = DateTime.Now.ToString("dddd, dd MMMM yyyy"),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(950, 48)
            };

            header.Controls.Add(lblBrand);
            header.Controls.Add(lblTagline);
            header.Controls.Add(lblDate);

            // MAIN WORKSPACE
            Panel workspace = new Panel
            {
                Location = new Point(0, 115),
                Size = new Size(1250, 690),
                BackColor = background
            };

            Label lblWelcome = new Label
            {
                Text = "Your workspace",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = plum,
                Location = new Point(42, 18),
                AutoSize = true
            };

            Label lblSubtitle = new Label
            {
                Text = "Stay organised, focus on what matters and get things done.",
                Font = new Font("Segoe UI", 10),
                ForeColor = muted,
                Location = new Point(45, 69),
                AutoSize = true
            };

            // STATISTICS CARDS
            lblTotal = CreateStatCard(
                workspace,
                "TOTAL TASKS",
                "0",
                42,
                115,
                Color.FromArgb(238, 231, 250),
                purple
            );

            lblPending = CreateStatCard(
                workspace,
                "PENDING TASKS",
                "0",
                422,
                115,
                Color.FromArgb(255, 243, 224),
                Color.FromArgb(192, 128, 45)
            );

            lblCompleted = CreateStatCard(
                workspace,
                "COMPLETED TASKS",
                "0",
                802,
                115,
                Color.FromArgb(222, 244, 234),
                Color.FromArgb(38, 132, 94)
            );

            // TASK MANAGEMENT PANEL
            Panel taskPanel = new Panel
            {
                Location = new Point(42, 270),
                Size = new Size(1140, 390),
                BackColor = Color.White
            };

            Label lblTaskHeading = new Label
            {
                Text = "My tasks",
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                ForeColor = plum,
                Location = new Point(25, 18),
                AutoSize = true
            };

            Label lblTaskDescription = new Label
            {
                Text = "Create and manage your daily activities.",
                Font = new Font("Segoe UI", 9),
                ForeColor = muted,
                Location = new Point(28, 51),
                AutoSize = true
            };

            // TASK NAME INPUT
            Label lblTaskName = new Label
            {
                Text = "TASK NAME",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = muted,
                Location = new Point(28, 92),
                AutoSize = true
            };

            txtTaskName = new TextBox
            {
                Location = new Point(28, 115),
                Size = new Size(470, 34),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };

            // PRIORITY INPUT
            Label lblPriorityHeading = new Label
            {
                Text = "PRIORITY",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = muted,
                Location = new Point(520, 92),
                AutoSize = true
            };

            cmbPriority = new ComboBox
            {
                Location = new Point(520, 115),
                Size = new Size(180, 34),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };

            cmbPriority.Items.AddRange(
                new object[] { "Low", "Medium", "High" }
            );

            cmbPriority.SelectedIndex = 1;

            // ADD TASK BUTTON
            btnAddTask = new Button
            {
                Text = "+  Add task",
                Location = new Point(725, 113),
                Size = new Size(155, 37),
                BackColor = purple,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            btnAddTask.FlatAppearance.BorderSize = 0;
            btnAddTask.Click += BtnAddTask_Click;

            // FEEDBACK
            lblFeedback = new Label
            {
                Text = "Your tasks will appear below.",
                Location = new Point(900, 122),
                AutoSize = true,
                Font = new Font("Segoe UI", 9),
                ForeColor = muted
            };

            // TASK TABLE
            dgvTasks = new DataGridView
            {
                Location = new Point(28, 175),
                Size = new Size(1080, 195),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                GridColor = Color.FromArgb(235, 231, 241),
                Font = new Font("Segoe UI", 9),
                EnableHeadersVisualStyles = false
            };

            dgvTasks.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(246, 243, 250);

            dgvTasks.ColumnHeadersDefaultCellStyle.ForeColor =
                plum;

            dgvTasks.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            dgvTasks.ColumnHeadersHeight = 38;
            dgvTasks.RowTemplate.Height = 34;

            dgvTasks.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(237, 229, 249);

            dgvTasks.DefaultCellStyle.SelectionForeColor =
                plum;

            dgvTasks.Columns.Add("Task", "TASK NAME");
            dgvTasks.Columns.Add("Priority", "PRIORITY");
            dgvTasks.Columns.Add("Status", "STATUS");

            DataGridViewButtonColumn completeButton =
                new DataGridViewButtonColumn
                {
                    Name = "Complete",
                    HeaderText = "ACTION",
                    Text = "Complete",
                    UseColumnTextForButtonValue = true
                };

            DataGridViewButtonColumn deleteButton =
                new DataGridViewButtonColumn
                {
                    Name = "Delete",
                    HeaderText = "REMOVE",
                    Text = "Delete",
                    UseColumnTextForButtonValue = true
                };

            dgvTasks.Columns.Add(completeButton);
            dgvTasks.Columns.Add(deleteButton);

            dgvTasks.CellContentClick +=
                DgvTasks_CellContentClick;

            dgvTasks.CellDoubleClick +=
                DgvTasks_CellDoubleClick;

            // ADD CONTROLS TO TASK PANEL
            taskPanel.Controls.Add(lblTaskHeading);
            taskPanel.Controls.Add(lblTaskDescription);
            taskPanel.Controls.Add(lblTaskName);
            taskPanel.Controls.Add(txtTaskName);
            taskPanel.Controls.Add(lblPriorityHeading);
            taskPanel.Controls.Add(cmbPriority);
            taskPanel.Controls.Add(btnAddTask);
            taskPanel.Controls.Add(lblFeedback);
            taskPanel.Controls.Add(dgvTasks);

            // ADD CONTROLS TO WORKSPACE
            workspace.Controls.Add(lblWelcome);
            workspace.Controls.Add(lblSubtitle);
            workspace.Controls.Add(taskPanel);

            // ADD MAIN PANELS TO FORM
            Controls.Add(workspace);
            Controls.Add(header);
        }

        // CREATE STATISTICS CARD
        private Label CreateStatCard(
            Panel parent,
            string heading,
            string value,
            int x,
            int y,
            Color cardColor,
            Color accentColor)
        {
            Panel card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(350, 125),
                BackColor = cardColor
            };

            Panel accent = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(6, 125),
                BackColor = accentColor
            };

            Label lblHeading = new Label
            {
                Text = heading,
                Location = new Point(24, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = muted
            };

            Label lblValue = new Label
            {
                Text = value,
                Location = new Point(22, 45),
                AutoSize = true,
                Font = new Font("Segoe UI", 29, FontStyle.Bold),
                ForeColor = plum
            };

            card.Controls.Add(accent);
            card.Controls.Add(lblHeading);
            card.Controls.Add(lblValue);

            parent.Controls.Add(card);

            return lblValue;
        }

        // ADD OR UPDATE TASK
        private void BtnAddTask_Click(object sender, EventArgs e)
        {
            string taskName = txtTaskName.Text.Trim();

            if (string.IsNullOrWhiteSpace(taskName))
            {
                lblFeedback.ForeColor = Color.Firebrick;
                lblFeedback.Text = "Please enter a task name.";
                txtTaskName.Focus();
                return;
            }

            string priority = cmbPriority.SelectedItem.ToString();

            if (editingRowIndex >= 0)
            {
                if (editingRowIndex >= dgvTasks.Rows.Count)
                {
                    CancelEditing();
                    return;
                }

                dgvTasks.Rows[editingRowIndex]
                    .Cells["Task"].Value = taskName;

                dgvTasks.Rows[editingRowIndex]
                    .Cells["Priority"].Value = priority;

                editingRowIndex = -1;

                btnAddTask.Text = "+  Add task";

                lblFeedback.Text = "Task updated successfully!";
            }
            else
            {
                dgvTasks.Rows.Add(taskName, priority, "Pending");

                lblFeedback.Text = "Task added successfully!";
            }

            SaveCurrentTasks();
            UpdateStatistics();

            txtTaskName.Clear();
            cmbPriority.SelectedIndex = 1;

            lblFeedback.ForeColor =
                Color.FromArgb(38, 132, 94);

            txtTaskName.Focus();
        }

        // EDIT TASK
        private void DgvTasks_CellDoubleClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            editingRowIndex = e.RowIndex;

            DataGridViewRow selectedRow =
                dgvTasks.Rows[e.RowIndex];

            txtTaskName.Text =
                selectedRow.Cells["Task"].Value.ToString();

            cmbPriority.SelectedItem =
                selectedRow.Cells["Priority"].Value.ToString();

            btnAddTask.Text = "Save Changes";

            lblFeedback.ForeColor = purple;

            lblFeedback.Text =
                "Editing task. Make your changes and save.";

            txtTaskName.Focus();
            txtTaskName.SelectAll();
        }

        // COMPLETE OR DELETE TASK
        private void DgvTasks_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string columnName =
                dgvTasks.Columns[e.ColumnIndex].Name;

            if (columnName == "Complete")
            {
                string status = dgvTasks.Rows[e.RowIndex]
                    .Cells["Status"].Value.ToString();

                if (status == "Completed")
                {
                    lblFeedback.ForeColor = Color.DarkOrange;
                    lblFeedback.Text =
                        "Task is already completed.";
                    return;
                }

                dgvTasks.Rows[e.RowIndex]
                    .Cells["Status"].Value = "Completed";

                lblFeedback.ForeColor =
                    Color.FromArgb(38, 132, 94);

                lblFeedback.Text =
                    "Task completed successfully!";
            }
            else if (columnName == "Delete")
            {
                if (editingRowIndex == e.RowIndex)
                {
                    CancelEditing();
                }
                else if (editingRowIndex > e.RowIndex)
                {
                    editingRowIndex--;
                }

                dgvTasks.Rows.RemoveAt(e.RowIndex);

                lblFeedback.ForeColor =
                    Color.FromArgb(38, 132, 94);

                lblFeedback.Text =
                    "Task deleted successfully!";
            }
            else
            {
                return;
            }

            SaveCurrentTasks();
            UpdateStatistics();
        }

        // CANCEL EDITING
        private void CancelEditing()
        {
            editingRowIndex = -1;

            txtTaskName.Clear();
            cmbPriority.SelectedIndex = 1;

            btnAddTask.Text = "+  Add task";
        }

        // LOAD SAVED TASKS
        private void LoadSavedTasks()
        {
            List<Task> tasks = TaskStorage.LoadTasks();

            foreach (Task task in tasks)
            {
                dgvTasks.Rows.Add(
                    task.TaskName,
                    task.Priority,
                    task.Status
                );
            }

            UpdateStatistics();

            if (tasks.Count > 0)
            {
                lblFeedback.Text =
                    "Your saved tasks are ready.";

                lblFeedback.ForeColor =
                    Color.FromArgb(38, 132, 94);
            }
        }

        // SAVE CURRENT TASKS
        private void SaveCurrentTasks()
        {
            List<Task> tasks = new List<Task>();

            foreach (DataGridViewRow row in dgvTasks.Rows)
            {
                Task task = new Task
                {
                    TaskName = row.Cells["Task"].Value.ToString(),
                    Priority = row.Cells["Priority"].Value.ToString(),
                    Status = row.Cells["Status"].Value.ToString()
                };

                tasks.Add(task);
            }

            TaskStorage.SaveTasks(tasks);
        }

        // UPDATE STATISTICS
        private void UpdateStatistics()
        {
            int total = dgvTasks.Rows.Count;
            int completed = 0;
            int pending = 0;

            foreach (DataGridViewRow row in dgvTasks.Rows)
            {
                string status =
                    row.Cells["Status"].Value.ToString();

                if (status == "Completed")
                    completed++;
                else
                    pending++;
            }

            lblTotal.Text = total.ToString();
            lblPending.Text = pending.ToString();
            lblCompleted.Text = completed.ToString();
        }
    }
}
