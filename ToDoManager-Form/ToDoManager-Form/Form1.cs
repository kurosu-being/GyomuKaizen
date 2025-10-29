using System;
using System.Linq;
using System.Windows.Forms;
using TodoApp;

namespace ToDoManager_Form
{
    public partial class Form1 : Form
    {
        private TodoManager FManager = new TodoManager();
        private bool FIsEditing = false;

        public Form1()
        {
            InitializeComponent();
            UpdateList();

            FButtonAdd.Click += FButtonAdd_Click;
            FButtonDelete.Click += FButtonDelete_Click;
            FButtonSearch.Click += FButtonSearch_Click;
            FButtonSortByDate.Click += FButtonSortByDate_Click;
            FButtonXmlSave.Click += FButtonXmlSave_Click;
            FButtonEdit.Click += FButtonEdit_Click;
            FButtonSave.Click += FButtonSave_Click;
            FListBoxTasks.SelectedIndexChanged += FListBoxTasks_SelectedIndexChanged;

            // Register background click handlers so clicking empty areas clears selection
            this.MouseDown += Form1_MouseDown;
            RegisterBackgroundClickHandlers(this);

            // If there are no tasks, allow entering fields before pressing Add.
            bool wIsInputEnabled = FManager.Items.Count == 0 || FListBoxTasks.SelectedIndex == -1;
            SetEditingEnabled(wIsInputEnabled);
        }

        ///
        private void RegisterBackgroundClickHandlers(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                // Skip interactive input controls so clicks on them don't clear selection
                if (c == FListBoxTasks) continue;
                if (c is TextBox || c is DateTimePicker || c is CheckBox || c is Button) continue;

                // For other controls (labels, panels, empty space), attach handler
                c.MouseDown += Form1_MouseDown;

                // Recurse into child controls
                if (c.HasChildren) RegisterBackgroundClickHandlers(c);
            }
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            // If click originated on listbox or interactive control, ignore
            var ctrl = sender as Control;
            if (ctrl == null)
            {
                // fallback: clear if click point is not inside listbox
                var p = this.PointToClient(Cursor.Position);
                if (!FListBoxTasks.Bounds.Contains(p))
                {
                    ClearSelectionAndPrepareForAdd();
                }
                return;
            }

            if (ctrl == FListBoxTasks) return;
            if (ctrl is TextBox || ctrl is DateTimePicker || ctrl is CheckBox || ctrl is Button) return;

            // Click on background/label/panel: clear selection
            ClearSelectionAndPrepareForAdd();
        }

        private void ClearSelectionAndPrepareForAdd()
        {
            FListBoxTasks.ClearSelected();
            ClearFields();
            FIsEditing = false;
            SetEditingEnabled(true);
        }

        private void FButtonAdd_Click(object sender, EventArgs e)
        {
            // Create a new item from the current input fields and add it.
            var item = new TodoItem
            {
                Title = FTextBoxTitle.Text,
                Description = FTextBoxContent.Text,
                DueDate = FDateTimePickerDeadline.Value,
                IsCompleted = FCheckBoxCompleted.Checked
            };
            FManager.Add(item);
            UpdateList();

            // After adding, clear selection and fields so user can enter next new item
            FListBoxTasks.ClearSelected();
            ClearFields();
            FIsEditing = false;
            SetEditingEnabled(true);
        }

        private void FButtonDelete_Click(object sender, EventArgs e)
        {
            if (FListBoxTasks.SelectedItem is TodoItem item)
            {
                FManager.Remove(item);
                UpdateList();
            }
        }

        private void FButtonSearch_Click(object sender, EventArgs e)
        {
            string keyword = FTextBoxTitle.Text; // if you have a separate search box, change this
            var results = FManager.Search(keyword).ToList();
            FListBoxTasks.DataSource = null;
            FListBoxTasks.DataSource = results;
        }

        private void FButtonSortByDate_Click(object sender, EventArgs e)
        {
            var sorted = FManager.SortByDate().ToList();
            FListBoxTasks.DataSource = null;
            FListBoxTasks.DataSource = sorted;
        }

        private void FButtonXmlSave_Click(object sender, EventArgs e)
        {
            FManager.SaveToXml("todo.xml");
            MessageBox.Show("XMLに保存しました。", "保存", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void FListBoxTasks_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (FListBoxTasks.SelectedItem is TodoItem item)
            {
                // populate fields
                FTextBoxTitle.Text = item.Title;
                FTextBoxContent.Text = item.Description;
                FDateTimePickerDeadline.Value = item.DueDate == default(DateTime) ? DateTime.Today : item.DueDate;
                FCheckBoxCompleted.Checked = item.IsCompleted;
                // when an existing item is selected, don't allow editing until Edit is pressed
                FIsEditing = false;
                SetEditingEnabled(false);
            }
            else
            {
                // No selection: allow user to enter data to create a new task before pressing Add
                ClearFields();
                FIsEditing = false;
                SetEditingEnabled(true);
            }
        }

        private void FButtonEdit_Click(object sender, EventArgs e)
        {
            if (FListBoxTasks.SelectedItem is TodoItem)
            {
                FIsEditing = true;
                SetEditingEnabled(true);
            }
        }

        private void FButtonSave_Click(object sender, EventArgs e)
        {
            if (!FIsEditing) return;
            if (FListBoxTasks.SelectedItem is TodoItem selected)
            {
                // update selected item
                selected.Title = FTextBoxTitle.Text;
                selected.Description = FTextBoxContent.Text;
                selected.DueDate = FDateTimePickerDeadline.Value;
                selected.IsCompleted = FCheckBoxCompleted.Checked;

                UpdateList();
                // re-select the updated item
                FListBoxTasks.SelectedItem = FManager.Items.FirstOrDefault(i => i == selected);
            }
            FIsEditing = false;
            SetEditingEnabled(false);
        }

        private void UpdateList()
        {
            var pos = FListBoxTasks.SelectedIndex;
            var selected = FListBoxTasks.SelectedItem as TodoItem;
            FListBoxTasks.DataSource = null;
            FListBoxTasks.DataSource = FManager.Items.ToList();
            // try to restore selection
            if (selected != null)
            {
                var match = FManager.Items.FirstOrDefault(i => i.Title == selected.Title && i.DueDate == selected.DueDate);
                if (match != null)
                {
                    FListBoxTasks.SelectedItem = match;
                    return;
                }
            }
            if (FManager.Items.Count == 0)
            {
                FListBoxTasks.ClearSelected();
                ClearFields();
                SetEditingEnabled(true);
            }
            else if (pos >= 0 && pos < FListBoxTasks.Items.Count)
            {
                FListBoxTasks.SelectedIndex = pos;
            }
            else
            {
                // ensure fields are editable for adding additional tasks
                FListBoxTasks.ClearSelected();
                SetEditingEnabled(true);
            }
        }

        private void SetEditingEnabled(bool enabled)
        {
            bool hasSelection = FListBoxTasks.SelectedItem is TodoItem;

            FTextBoxTitle.ReadOnly = !enabled;
            FTextBoxContent.ReadOnly = !enabled;
            FDateTimePickerDeadline.Enabled = enabled;
            FCheckBoxCompleted.Enabled = enabled;

            if (enabled)
            {
                if (hasSelection)
                {
                    // editing an existing item: allow Save, disable Add
                    FButtonSave.Enabled = true;
                    FButtonAdd.Enabled = false;
                    FButtonEdit.Enabled = false;
                }
                else
                {
                    // entering a new item: allow Add, disable Save/Edit
                    FButtonSave.Enabled = false;
                    FButtonAdd.Enabled = true;
                    FButtonEdit.Enabled = false;
                }
            }
            else
            {
                // not editing: enable Add, disable Save, Edit available only if selection exists
                FButtonSave.Enabled = false;
                FButtonAdd.Enabled = true;
                FButtonEdit.Enabled = hasSelection;
            }

            // Delete should only be enabled when an item is selected
            FButtonDelete.Enabled = hasSelection;
        }

        private void ClearFields()
        {
            FTextBoxTitle.Text = string.Empty;
            FTextBoxContent.Text = string.Empty;
            FDateTimePickerDeadline.Value = DateTime.Today;
            FCheckBoxCompleted.Checked = false;
        }
    }
}
