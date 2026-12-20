namespace Kyrsach
{
    partial class Form1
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
            pnlSidebar = new Panel();
            descLabel = new Label();
            btnNavigation = new Button();
            label1 = new Label();
            lblLogo = new Label();
            pnlMain = new Panel();
            pnlResults = new Panel();
            dgvCandidates = new DataGridView();
            colCandidateName = new DataGridViewTextBoxColumn();
            colCandidatePosition = new DataGridViewTextBoxColumn();
            colCandidateExperience = new DataGridViewTextBoxColumn();
            label11 = new Label();
            label10 = new Label();
            btnFindCandidates = new Button();
            pnlRequirements = new Panel();
            dgvRequirements = new DataGridView();
            colRequirementSkill = new DataGridViewTextBoxColumn();
            colRequirementLevel = new DataGridViewTextBoxColumn();
            colRequirementDelete = new DataGridViewTextBoxColumn();
            btnAddSkill = new Button();
            cmbLevel = new ComboBox();
            cmbSkill = new ComboBox();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            pnlVacancy = new Panel();
            txtVacancyTitle = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            lblTitle = new Label();
            pnlSidebar.SuspendLayout();
            pnlMain.SuspendLayout();
            pnlResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCandidates).BeginInit();
            pnlRequirements.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequirements).BeginInit();
            pnlVacancy.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(9, 21, 64);
            pnlSidebar.Controls.Add(descLabel);
            pnlSidebar.Controls.Add(btnNavigation);
            pnlSidebar.Controls.Add(label1);
            pnlSidebar.Controls.Add(lblLogo);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Font = new Font("Yandex Sans Text Medium", 18F, FontStyle.Bold);
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(190, 767);
            pnlSidebar.TabIndex = 0;
            // 
            // descLabel
            // 
            descLabel.AutoSize = true;
            descLabel.Font = new Font("Yandex Sans Text Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            descLabel.ForeColor = Color.Silver;
            descLabel.Location = new Point(31, 720);
            descLabel.Name = "descLabel";
            descLabel.Size = new Size(125, 15);
            descLabel.TabIndex = 3;
            descLabel.Text = "© Кочкин Семен";
            // 
            // btnNavigation
            // 
            btnNavigation.BackColor = Color.FromArgb(27, 44, 193);
            btnNavigation.FlatAppearance.BorderSize = 0;
            btnNavigation.FlatStyle = FlatStyle.Flat;
            btnNavigation.Font = new Font("Yandex Sans Text Medium", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNavigation.ForeColor = Color.White;
            btnNavigation.Location = new Point(12, 106);
            btnNavigation.Name = "btnNavigation";
            btnNavigation.Size = new Size(165, 55);
            btnNavigation.TabIndex = 2;
            btnNavigation.Text = "Подбор 🔎";
            btnNavigation.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Silver;
            label1.Location = new Point(7, 60);
            label1.Name = "label1";
            label1.Size = new Size(178, 29);
            label1.TabIndex = 1;
            label1.Text = "_______________";
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Yandex Sans Text Medium", 18F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(38, 31);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(108, 29);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "Kyrsach";
            // 
            // pnlMain
            // 
            pnlMain.Controls.Add(pnlResults);
            pnlMain.Controls.Add(btnFindCandidates);
            pnlMain.Controls.Add(pnlRequirements);
            pnlMain.Controls.Add(pnlVacancy);
            pnlMain.Controls.Add(label2);
            pnlMain.Controls.Add(lblTitle);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(190, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(12);
            pnlMain.Size = new Size(731, 767);
            pnlMain.TabIndex = 1;
            // 
            // pnlResults
            // 
            pnlResults.BackColor = Color.FromArgb(227, 242, 253);
            pnlResults.Controls.Add(dgvCandidates);
            pnlResults.Controls.Add(label11);
            pnlResults.Controls.Add(label10);
            pnlResults.Location = new Point(30, 571);
            pnlResults.Name = "pnlResults";
            pnlResults.Size = new Size(660, 181);
            pnlResults.TabIndex = 5;
            // 
            // dgvCandidates
            // 
            dgvCandidates.AllowUserToAddRows = false;
            dgvCandidates.AllowUserToDeleteRows = false;
            dgvCandidates.AllowUserToResizeColumns = false;
            dgvCandidates.AllowUserToResizeRows = false;
            dgvCandidates.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCandidates.BackgroundColor = Color.White;
            dgvCandidates.BorderStyle = BorderStyle.None;
            dgvCandidates.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCandidates.Columns.AddRange(new DataGridViewColumn[] { colCandidateName, colCandidatePosition, colCandidateExperience });
            dgvCandidates.GridColor = Color.FromArgb(229, 234, 245);
            dgvCandidates.Location = new Point(21, 51);
            dgvCandidates.MultiSelect = false;
            dgvCandidates.Name = "dgvCandidates";
            dgvCandidates.RowHeadersVisible = false;
            dgvCandidates.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dgvCandidates.Size = new Size(622, 113);
            dgvCandidates.TabIndex = 12;
            // 
            // colCandidateName
            // 
            colCandidateName.HeaderText = "ФИО";
            colCandidateName.Name = "colCandidateName";
            // 
            // colCandidatePosition
            // 
            colCandidatePosition.HeaderText = "Должность";
            colCandidatePosition.Name = "colCandidatePosition";
            // 
            // colCandidateExperience
            // 
            colCandidateExperience.HeaderText = "Опыт";
            colCandidateExperience.Name = "colCandidateExperience";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Yandex Sans Display Bold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(56, 19);
            label11.Name = "label11";
            label11.Size = new Size(98, 19);
            label11.TabIndex = 6;
            label11.Text = "Результаты";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Yandex Sans Display Bold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.FromArgb(118, 146, 255);
            label10.Location = new Point(21, 19);
            label10.Name = "label10";
            label10.Size = new Size(29, 19);
            label10.TabIndex = 5;
            label10.Text = "03";
            // 
            // btnFindCandidates
            // 
            btnFindCandidates.BackColor = Color.FromArgb(27, 44, 193);
            btnFindCandidates.FlatAppearance.BorderSize = 0;
            btnFindCandidates.FlatStyle = FlatStyle.Flat;
            btnFindCandidates.Font = new Font("Yandex Sans Display Bold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFindCandidates.ForeColor = Color.White;
            btnFindCandidates.Location = new Point(30, 520);
            btnFindCandidates.Name = "btnFindCandidates";
            btnFindCandidates.Size = new Size(660, 45);
            btnFindCandidates.TabIndex = 4;
            btnFindCandidates.Text = "Найти кандидатов";
            btnFindCandidates.UseVisualStyleBackColor = false;
            // 
            // pnlRequirements
            // 
            pnlRequirements.BackColor = Color.FromArgb(227, 242, 253);
            pnlRequirements.Controls.Add(dgvRequirements);
            pnlRequirements.Controls.Add(btnAddSkill);
            pnlRequirements.Controls.Add(cmbLevel);
            pnlRequirements.Controls.Add(cmbSkill);
            pnlRequirements.Controls.Add(label9);
            pnlRequirements.Controls.Add(label8);
            pnlRequirements.Controls.Add(label7);
            pnlRequirements.Controls.Add(label6);
            pnlRequirements.Location = new Point(30, 225);
            pnlRequirements.Name = "pnlRequirements";
            pnlRequirements.Size = new Size(660, 289);
            pnlRequirements.TabIndex = 3;
            // 
            // dgvRequirements
            // 
            dgvRequirements.AllowUserToAddRows = false;
            dgvRequirements.AllowUserToDeleteRows = false;
            dgvRequirements.AllowUserToResizeColumns = false;
            dgvRequirements.AllowUserToResizeRows = false;
            dgvRequirements.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRequirements.BackgroundColor = Color.White;
            dgvRequirements.BorderStyle = BorderStyle.None;
            dgvRequirements.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRequirements.Columns.AddRange(new DataGridViewColumn[] { colRequirementSkill, colRequirementLevel, colRequirementDelete });
            dgvRequirements.GridColor = Color.FromArgb(229, 234, 245);
            dgvRequirements.Location = new Point(21, 178);
            dgvRequirements.MultiSelect = false;
            dgvRequirements.Name = "dgvRequirements";
            dgvRequirements.RowHeadersVisible = false;
            dgvRequirements.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dgvRequirements.Size = new Size(622, 97);
            dgvRequirements.TabIndex = 11;
            // 
            // colRequirementSkill
            // 
            colRequirementSkill.HeaderText = "Навык";
            colRequirementSkill.Name = "colRequirementSkill";
            // 
            // colRequirementLevel
            // 
            colRequirementLevel.HeaderText = "Минимальный уровень";
            colRequirementLevel.Name = "colRequirementLevel";
            // 
            // colRequirementDelete
            // 
            colRequirementDelete.HeaderText = "Удалить";
            colRequirementDelete.Name = "colRequirementDelete";
            // 
            // btnAddSkill
            // 
            btnAddSkill.BackColor = Color.FromArgb(118, 146, 255);
            btnAddSkill.FlatAppearance.BorderSize = 0;
            btnAddSkill.FlatStyle = FlatStyle.Flat;
            btnAddSkill.Font = new Font("Yandex Sans Display Bold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddSkill.ForeColor = Color.FromArgb(27, 44, 193);
            btnAddSkill.Location = new Point(21, 122);
            btnAddSkill.Name = "btnAddSkill";
            btnAddSkill.Size = new Size(622, 40);
            btnAddSkill.TabIndex = 10;
            btnAddSkill.Text = "+ Добавить навык";
            btnAddSkill.UseVisualStyleBackColor = false;
            // 
            // cmbLevel
            // 
            cmbLevel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLevel.Font = new Font("Yandex Sans Display Regular", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbLevel.FormattingEnabled = true;
            cmbLevel.Location = new Point(395, 90);
            cmbLevel.Name = "cmbLevel";
            cmbLevel.Size = new Size(248, 23);
            cmbLevel.TabIndex = 9;
            // 
            // cmbSkill
            // 
            cmbSkill.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSkill.Font = new Font("Yandex Sans Display Regular", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbSkill.FormattingEnabled = true;
            cmbSkill.Location = new Point(21, 90);
            cmbSkill.Name = "cmbSkill";
            cmbSkill.Size = new Size(368, 23);
            cmbSkill.TabIndex = 8;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Yandex Sans Display Regular", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Gray;
            label9.Location = new Point(395, 57);
            label9.Name = "label9";
            label9.Size = new Size(68, 19);
            label9.TabIndex = 7;
            label9.Text = "Уровень";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Yandex Sans Display Regular", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Gray;
            label8.Location = new Point(21, 57);
            label8.Name = "label8";
            label8.Size = new Size(55, 19);
            label8.TabIndex = 6;
            label8.Text = "Навык";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Yandex Sans Display Bold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(56, 19);
            label7.Name = "label7";
            label7.Size = new Size(104, 19);
            label7.TabIndex = 5;
            label7.Text = "Требования";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Yandex Sans Display Bold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(118, 146, 255);
            label6.Location = new Point(21, 19);
            label6.Name = "label6";
            label6.Size = new Size(29, 19);
            label6.TabIndex = 4;
            label6.Text = "02";
            // 
            // pnlVacancy
            // 
            pnlVacancy.BackColor = Color.FromArgb(227, 242, 253);
            pnlVacancy.Controls.Add(txtVacancyTitle);
            pnlVacancy.Controls.Add(label5);
            pnlVacancy.Controls.Add(label4);
            pnlVacancy.Controls.Add(label3);
            pnlVacancy.Location = new Point(30, 106);
            pnlVacancy.Name = "pnlVacancy";
            pnlVacancy.Size = new Size(660, 103);
            pnlVacancy.TabIndex = 2;
            // 
            // txtVacancyTitle
            // 
            txtVacancyTitle.BorderStyle = BorderStyle.FixedSingle;
            txtVacancyTitle.Font = new Font("Yandex Sans Display Bold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtVacancyTitle.Location = new Point(21, 66);
            txtVacancyTitle.Margin = new Padding(0);
            txtVacancyTitle.Name = "txtVacancyTitle";
            txtVacancyTitle.PlaceholderText = "Например: Backend Developer";
            txtVacancyTitle.Size = new Size(622, 24);
            txtVacancyTitle.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yandex Sans Display Bold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(118, 146, 255);
            label5.Location = new Point(21, 18);
            label5.Name = "label5";
            label5.Size = new Size(27, 19);
            label5.TabIndex = 3;
            label5.Text = "01";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yandex Sans Display Regular", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(100, 116, 139);
            label4.Location = new Point(21, 40);
            label4.Name = "label4";
            label4.Size = new Size(122, 15);
            label4.TabIndex = 2;
            label4.Text = "Название вакансии";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yandex Sans Display Bold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(54, 18);
            label3.Name = "label3";
            label3.Size = new Size(134, 19);
            label3.TabIndex = 1;
            label3.Text = "Новая вакансия";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yandex Sans Text Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(100, 116, 139);
            label2.Location = new Point(30, 71);
            label2.Name = "label2";
            label2.Size = new Size(452, 15);
            label2.TabIndex = 1;
            label2.Text = "\tСформируйте требования и найдите подходящих кандидатов";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Yandex Sans Text Medium", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(30, 31);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(273, 29);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Подбор сотрудников";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 244, 252);
            ClientSize = new Size(921, 767);
            Controls.Add(pnlMain);
            Controls.Add(pnlSidebar);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.Black;
            MinimumSize = new Size(900, 788);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kyrsach — Подбор сотрудников";
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
            pnlResults.ResumeLayout(false);
            pnlResults.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCandidates).EndInit();
            pnlRequirements.ResumeLayout(false);
            pnlRequirements.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequirements).EndInit();
            pnlVacancy.ResumeLayout(false);
            pnlVacancy.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Label lblLogo;
        private Button btnNavigation;
        private Label label1;
        private Label descLabel;
        private Panel pnlMain;
        private Label label2;
        private Label lblTitle;
        private Panel pnlResults;
        private Button btnFindCandidates;
        private Panel pnlRequirements;
        private Panel pnlVacancy;
        private TextBox txtVacancyTitle;
        private Label label5;
        private Label label4;
        private Label label3;
        private ComboBox cmbSkill;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private DataGridView dgvRequirements;
        private Button btnAddSkill;
        private ComboBox cmbLevel;
        private DataGridViewTextBoxColumn colRequirementSkill;
        private DataGridViewTextBoxColumn colRequirementLevel;
        private DataGridViewTextBoxColumn colRequirementDelete;
        private DataGridView dgvCandidates;
        private Label label11;
        private Label label10;
        private DataGridViewTextBoxColumn colCandidateName;
        private DataGridViewTextBoxColumn colCandidatePosition;
        private DataGridViewTextBoxColumn colCandidateExperience;
    }
}
