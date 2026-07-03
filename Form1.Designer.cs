namespace NOH_EXAM2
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
            lblDeviceName = new Label();
            lblDeviceID = new Label();
            lblBatteryLife = new Label();
            lblWardNumber = new Label();
            lblDeviceType = new Label();
            lblSpecialAttribute = new Label();
            txtDeviceName = new TextBox();
            txtDeviceID = new TextBox();
            cmbDeviceType = new ComboBox();
            btnRegister = new Button();
            btnView = new Button();
            btnRemove = new Button();
            dgvDevices = new DataGridView();
            nudBatteryLife = new NumericUpDown();
            nudWardNumber = new NumericUpDown();
            nudSpecialAttribute = new NumericUpDown();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvDevices).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudBatteryLife).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudWardNumber).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSpecialAttribute).BeginInit();
            SuspendLayout();
            // 
            // lblDeviceName
            // 
            lblDeviceName.AutoSize = true;
            lblDeviceName.Font = new Font("Century Gothic", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDeviceName.Location = new Point(33, 92);
            lblDeviceName.Name = "lblDeviceName";
            lblDeviceName.Size = new Size(129, 19);
            lblDeviceName.TabIndex = 0;
            lblDeviceName.Text = "Device Name:";
            // 
            // lblDeviceID
            // 
            lblDeviceID.AutoSize = true;
            lblDeviceID.Font = new Font("Century Gothic", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDeviceID.Location = new Point(35, 136);
            lblDeviceID.Name = "lblDeviceID";
            lblDeviceID.Size = new Size(95, 19);
            lblDeviceID.TabIndex = 1;
            lblDeviceID.Text = "Device ID:";
            // 
            // lblBatteryLife
            // 
            lblBatteryLife.AutoSize = true;
            lblBatteryLife.Font = new Font("Century Gothic", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBatteryLife.Location = new Point(35, 182);
            lblBatteryLife.Name = "lblBatteryLife";
            lblBatteryLife.Size = new Size(101, 19);
            lblBatteryLife.TabIndex = 2;
            lblBatteryLife.Text = "Battery Life:";
            // 
            // lblWardNumber
            // 
            lblWardNumber.AutoSize = true;
            lblWardNumber.Font = new Font("Century Gothic", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWardNumber.Location = new Point(35, 227);
            lblWardNumber.Name = "lblWardNumber";
            lblWardNumber.Size = new Size(127, 19);
            lblWardNumber.TabIndex = 3;
            lblWardNumber.Text = "Ward Number:";
            // 
            // lblDeviceType
            // 
            lblDeviceType.AutoSize = true;
            lblDeviceType.Font = new Font("Century Gothic", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDeviceType.Location = new Point(35, 270);
            lblDeviceType.Name = "lblDeviceType";
            lblDeviceType.Size = new Size(117, 19);
            lblDeviceType.TabIndex = 4;
            lblDeviceType.Text = "Device Type:";
            // 
            // lblSpecialAttribute
            // 
            lblSpecialAttribute.AutoSize = true;
            lblSpecialAttribute.Font = new Font("Century Gothic", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSpecialAttribute.Location = new Point(35, 317);
            lblSpecialAttribute.Name = "lblSpecialAttribute";
            lblSpecialAttribute.Size = new Size(146, 19);
            lblSpecialAttribute.TabIndex = 5;
            lblSpecialAttribute.Text = "Special Attribute:";
            // 
            // txtDeviceName
            // 
            txtDeviceName.Location = new Point(196, 89);
            txtDeviceName.Name = "txtDeviceName";
            txtDeviceName.Size = new Size(167, 27);
            txtDeviceName.TabIndex = 6;
            // 
            // txtDeviceID
            // 
            txtDeviceID.Location = new Point(196, 133);
            txtDeviceID.Name = "txtDeviceID";
            txtDeviceID.Size = new Size(167, 27);
            txtDeviceID.TabIndex = 7;
            // 
            // cmbDeviceType
            // 
            cmbDeviceType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDeviceType.FormattingEnabled = true;
            cmbDeviceType.Items.AddRange(new object[] { "Cardiac Monitor", "Oxygen Regulator" });
            cmbDeviceType.Location = new Point(197, 267);
            cmbDeviceType.Name = "cmbDeviceType";
            cmbDeviceType.Size = new Size(166, 28);
            cmbDeviceType.TabIndex = 11;
            // 
            // btnRegister
            // 
            btnRegister.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRegister.Location = new Point(35, 373);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(330, 47);
            btnRegister.TabIndex = 12;
            btnRegister.Text = "Register Device";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnView
            // 
            btnView.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnView.Location = new Point(443, 373);
            btnView.Name = "btnView";
            btnView.Size = new Size(138, 47);
            btnView.TabIndex = 13;
            btnView.Text = "View All Devices";
            btnView.UseVisualStyleBackColor = true;
            btnView.Click += btnView_Click;
            // 
            // btnRemove
            // 
            btnRemove.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRemove.Location = new Point(605, 373);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(138, 47);
            btnRemove.TabIndex = 14;
            btnRemove.Text = "Remove Device";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // dgvDevices
            // 
            dgvDevices.AllowUserToAddRows = false;
            dgvDevices.AllowUserToDeleteRows = false;
            dgvDevices.AllowUserToOrderColumns = true;
            dgvDevices.AllowUserToResizeColumns = false;
            dgvDevices.AllowUserToResizeRows = false;
            dgvDevices.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDevices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDevices.Location = new Point(443, 36);
            dgvDevices.Name = "dgvDevices";
            dgvDevices.ReadOnly = true;
            dgvDevices.RowHeadersWidth = 51;
            dgvDevices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDevices.Size = new Size(300, 331);
            dgvDevices.TabIndex = 15;
            // 
            // nudBatteryLife
            // 
            nudBatteryLife.Location = new Point(197, 180);
            nudBatteryLife.Name = "nudBatteryLife";
            nudBatteryLife.Size = new Size(166, 27);
            nudBatteryLife.TabIndex = 16;
            // 
            // nudWardNumber
            // 
            nudWardNumber.Location = new Point(197, 225);
            nudWardNumber.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            nudWardNumber.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudWardNumber.Name = "nudWardNumber";
            nudWardNumber.Size = new Size(166, 27);
            nudWardNumber.TabIndex = 17;
            nudWardNumber.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // nudSpecialAttribute
            // 
            nudSpecialAttribute.DecimalPlaces = 1;
            nudSpecialAttribute.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            nudSpecialAttribute.Location = new Point(197, 315);
            nudSpecialAttribute.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudSpecialAttribute.Name = "nudSpecialAttribute";
            nudSpecialAttribute.Size = new Size(166, 27);
            nudSpecialAttribute.TabIndex = 18;
            // 
            // label1
            // 
            label1.Font = new Font("Swis721 Ex BT", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 36);
            label1.Name = "label1";
            label1.Size = new Size(425, 25);
            label1.TabIndex = 19;
            label1.Text = "CLINIC PATIENT TELEMETRY REGISTER";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(nudSpecialAttribute);
            Controls.Add(nudWardNumber);
            Controls.Add(nudBatteryLife);
            Controls.Add(dgvDevices);
            Controls.Add(btnRemove);
            Controls.Add(btnView);
            Controls.Add(btnRegister);
            Controls.Add(cmbDeviceType);
            Controls.Add(txtDeviceID);
            Controls.Add(txtDeviceName);
            Controls.Add(lblSpecialAttribute);
            Controls.Add(lblDeviceType);
            Controls.Add(lblWardNumber);
            Controls.Add(lblBatteryLife);
            Controls.Add(lblDeviceID);
            Controls.Add(lblDeviceName);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvDevices).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudBatteryLife).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudWardNumber).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSpecialAttribute).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDeviceName;
        private Label lblDeviceID;
        private Label lblBatteryLife;
        private Label lblWardNumber;
        private Label lblDeviceType;
        private Label lblSpecialAttribute;
        private TextBox txtDeviceName;
        private TextBox txtDeviceID;
        private ComboBox cmbDeviceType;
        private Button btnRegister;
        private Button btnView;
        private Button btnRemove;
        private DataGridView dgvDevices;
        private NumericUpDown nudBatteryLife;
        private NumericUpDown nudWardNumber;
        private NumericUpDown nudSpecialAttribute;
        private Label label1;
    }
}
