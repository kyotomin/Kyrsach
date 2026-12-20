
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Kyrsach
{
    public partial class Form1 : Form
    {
        private readonly Database database;

        public Form1(Database database)
        {
            InitializeComponent();

            this.database = database;

            ConfigureTables();
            LoadLevels();
            LoadSkills();

            btnAddSkill.Click += BtnAddSkill_Click;
            btnFindCandidates.Click += BtnFindCandidates_Click;
            dgvRequirements.CellClick += DgvRequirements_CellClick;
        }

        private void ConfigureTables()
        {
            ConfigureTable(dgvRequirements);
            ConfigureTable(dgvCandidates);

            colRequirementSkill.FillWeight = 50;
            colRequirementLevel.FillWeight = 35;
            colRequirementDelete.FillWeight = 15;

            colCandidateName.FillWeight = 40;
            colCandidatePosition.FillWeight = 40;
            colCandidateExperience.FillWeight = 20;

            colRequirementDelete.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            colRequirementDelete.DefaultCellStyle.ForeColor =
                Color.FromArgb(27, 44, 193);
        }

        private void ConfigureTable(DataGridView grid)
        {
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 34;
            grid.RowTemplate.Height = 32;

            grid.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(245, 247, 252);

            grid.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.FromArgb(9, 21, 64);

            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(9, 21, 64);

            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(234, 239, 255);

            grid.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(9, 21, 64);

            grid.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            foreach (DataGridViewColumn column in grid.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        private void LoadLevels()
        {
            cmbLevel.Items.Clear();
            cmbLevel.Items.AddRange(new object[] { 1, 2, 3, 4, 5 });
            cmbLevel.SelectedIndex = 0;
        }

        private void LoadSkills()
        {
            List<Skill> skills = database.GetSkills();

            cmbSkill.DisplayMember = nameof(Skill.Title);
            cmbSkill.DataSource = skills;
        }

        private void BtnAddSkill_Click(object? sender, EventArgs e)
        {
            if (cmbSkill.SelectedItem is not Skill selectedSkill)
            {
                MessageBox.Show(
                    "Выбери навык.",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (cmbLevel.SelectedItem == null)
            {
                MessageBox.Show(
                    "Выбери уровень навыка.",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            int level = Convert.ToInt32(cmbLevel.SelectedItem);

            foreach (DataGridViewRow row in dgvRequirements.Rows)
            {
                if (row.Tag is VacancySkill existingRequirement &&
                    existingRequirement.SkillId == selectedSkill.Id)
                {
                    MessageBox.Show(
                        "Этот навык уже добавлен.",
                        "Внимание",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }
            }

            int rowIndex = dgvRequirements.Rows.Add(
                selectedSkill.Title,
                $"Уровень {level}",
                "×"
            );

            dgvRequirements.Rows[rowIndex].Tag = new VacancySkill
            {
                SkillId = selectedSkill.Id,
                MinLevel = level
            };

            ClearResults();
        }

        private void DgvRequirements_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            if (e.ColumnIndex == colRequirementDelete.Index)
            {
                dgvRequirements.Rows.RemoveAt(e.RowIndex);
                ClearResults();
            }
        }

        private void BtnFindCandidates_Click(object? sender, EventArgs e)
        {
            string vacancyTitle = txtVacancyTitle.Text.Trim();

            if (string.IsNullOrWhiteSpace(vacancyTitle))
            {
                MessageBox.Show(
                    "Введи название вакансии.",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (dgvRequirements.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Добавь хотя бы одно требование.",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            btnFindCandidates.Enabled = false;
            UseWaitCursor = true;

            try
            {
                Guid vacancyId = database.CreateVacancy(vacancyTitle);

                foreach (DataGridViewRow row in dgvRequirements.Rows)
                {
                    if (row.Tag is not VacancySkill requirement)
                    {
                        continue;
                    }

                    database.AddVacancySkill(
                        vacancyId,
                        requirement.SkillId,
                        requirement.MinLevel
                    );
                }

                List<Employee> candidates =
                    database.FindCandidates(vacancyId);

                dgvCandidates.Rows.Clear();

                foreach (Employee employee in candidates)
                {
                    dgvCandidates.Rows.Add(
                        employee.FullName,
                        employee.Position,
                        $"{employee.ExperienceYears} лет"
                    );
                }

                label11.Text = $"Результаты ({candidates.Count})";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось выполнить подбор.\n\n{ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                btnFindCandidates.Enabled = true;
                UseWaitCursor = false;
            }
        }

        private void ClearResults()
        {
            dgvCandidates.Rows.Clear();
            label11.Text = "Результаты";
        }
    }
}
