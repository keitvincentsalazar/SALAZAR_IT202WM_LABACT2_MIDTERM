namespace SALAZAR_IT202WM_LABACT2_MIDTERM
{
    partial class HospitalDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fILEToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.PatientForm = new System.Windows.Forms.ToolStripMenuItem();
            this.DoctorForm = new System.Windows.Forms.ToolStripMenuItem();
            this.BillingForm = new System.Windows.Forms.ToolStripMenuItem();
            this.btnExit = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.cascadeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.openPatientFormToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openDoctorFormToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.closeAllWindowsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cascadeToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.tileHorizontalToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.tileVerticalToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.tsbPatient = new System.Windows.Forms.ToolStripLabel();
            this.tsbDoctor = new System.Windows.Forms.ToolStripLabel();
            this.tsbBilling = new System.Windows.Forms.ToolStripLabel();
            this.tsbArrange = new System.Windows.Forms.ToolStripLabel();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fILEToolStripMenuItem,
            this.cascadeToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(474, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fILEToolStripMenuItem
            // 
            this.fILEToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.PatientForm,
            this.DoctorForm,
            this.BillingForm,
            this.btnExit});
            this.fILEToolStripMenuItem.Name = "fILEToolStripMenuItem";
            this.fILEToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fILEToolStripMenuItem.Text = "File";
            this.fILEToolStripMenuItem.Click += new System.EventHandler(this.fILEToolStripMenuItem_Click);
            // 
            // PatientForm
            // 
            this.PatientForm.Name = "PatientForm";
            this.PatientForm.Size = new System.Drawing.Size(180, 22);
            this.PatientForm.Text = "New Patient";
            this.PatientForm.Click += new System.EventHandler(this.newPatientToolStripMenuItem_Click);
            // 
            // DoctorForm
            // 
            this.DoctorForm.Name = "DoctorForm";
            this.DoctorForm.Size = new System.Drawing.Size(180, 22);
            this.DoctorForm.Text = "New Doctor";
            this.DoctorForm.Click += new System.EventHandler(this.newDoctorToolStripMenuItem_Click);
            // 
            // BillingForm
            // 
            this.BillingForm.Name = "BillingForm";
            this.BillingForm.Size = new System.Drawing.Size(180, 22);
            this.BillingForm.Text = "New Billing";
            this.BillingForm.Click += new System.EventHandler(this.newBillingToolStripMenuItem_Click);
            // 
            // btnExit
            // 
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(180, 22);
            this.btnExit.Text = "Exit";
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbPatient,
            this.tsbDoctor,
            this.tsbBilling,
            this.tsbArrange});
            this.toolStrip1.Location = new System.Drawing.Point(0, 24);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(474, 25);
            this.toolStrip1.TabIndex = 2;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // cascadeToolStripMenuItem
            // 
            this.cascadeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cascadeToolStripMenuItem1,
            this.tileHorizontalToolStripMenuItem1,
            this.tileVerticalToolStripMenuItem1});
            this.cascadeToolStripMenuItem.Name = "cascadeToolStripMenuItem";
            this.cascadeToolStripMenuItem.Size = new System.Drawing.Size(63, 20);
            this.cascadeToolStripMenuItem.Text = "Window";
            this.cascadeToolStripMenuItem.Click += new System.EventHandler(this.cascadeToolStripMenuItem_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openPatientFormToolStripMenuItem,
            this.openDoctorFormToolStripMenuItem,
            this.closeAllWindowsToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(177, 70);
            // 
            // openPatientFormToolStripMenuItem
            // 
            this.openPatientFormToolStripMenuItem.Name = "openPatientFormToolStripMenuItem";
            this.openPatientFormToolStripMenuItem.Size = new System.Drawing.Size(176, 22);
            this.openPatientFormToolStripMenuItem.Text = "Open Patient Form";
            this.openPatientFormToolStripMenuItem.Click += new System.EventHandler(this.openPatientFormToolStripMenuItem_Click);
            // 
            // openDoctorFormToolStripMenuItem
            // 
            this.openDoctorFormToolStripMenuItem.Name = "openDoctorFormToolStripMenuItem";
            this.openDoctorFormToolStripMenuItem.Size = new System.Drawing.Size(176, 22);
            this.openDoctorFormToolStripMenuItem.Text = "Open Doctor Form,";
            this.openDoctorFormToolStripMenuItem.Click += new System.EventHandler(this.openDoctorFormToolStripMenuItem_Click);
            // 
            // closeAllWindowsToolStripMenuItem
            // 
            this.closeAllWindowsToolStripMenuItem.Name = "closeAllWindowsToolStripMenuItem";
            this.closeAllWindowsToolStripMenuItem.Size = new System.Drawing.Size(176, 22);
            this.closeAllWindowsToolStripMenuItem.Text = "Close All Windows";
            this.closeAllWindowsToolStripMenuItem.Click += new System.EventHandler(this.closeAllWindowsToolStripMenuItem_Click);
            // 
            // cascadeToolStripMenuItem1
            // 
            this.cascadeToolStripMenuItem1.Name = "cascadeToolStripMenuItem1";
            this.cascadeToolStripMenuItem1.Size = new System.Drawing.Size(180, 22);
            this.cascadeToolStripMenuItem1.Text = "Cascade";
            this.cascadeToolStripMenuItem1.Click += new System.EventHandler(this.cascadeToolStripMenuItem1_Click);
            // 
            // tileHorizontalToolStripMenuItem1
            // 
            this.tileHorizontalToolStripMenuItem1.Name = "tileHorizontalToolStripMenuItem1";
            this.tileHorizontalToolStripMenuItem1.Size = new System.Drawing.Size(180, 22);
            this.tileHorizontalToolStripMenuItem1.Text = "Tile Horizontal";
            this.tileHorizontalToolStripMenuItem1.Click += new System.EventHandler(this.tileHorizontalToolStripMenuItem1_Click);
            // 
            // tileVerticalToolStripMenuItem1
            // 
            this.tileVerticalToolStripMenuItem1.Name = "tileVerticalToolStripMenuItem1";
            this.tileVerticalToolStripMenuItem1.Size = new System.Drawing.Size(180, 22);
            this.tileVerticalToolStripMenuItem1.Text = "Tile Vertical";
            this.tileVerticalToolStripMenuItem1.Click += new System.EventHandler(this.tileVerticalToolStripMenuItem1_Click);
            // 
            // tsbPatient
            // 
            this.tsbPatient.Name = "tsbPatient";
            this.tsbPatient.Size = new System.Drawing.Size(75, 22);
            this.tsbPatient.Text = "Patient Form";
            this.tsbPatient.Click += new System.EventHandler(this.toolStripLabel1_Click);
            // 
            // tsbDoctor
            // 
            this.tsbDoctor.Name = "tsbDoctor";
            this.tsbDoctor.Size = new System.Drawing.Size(74, 22);
            this.tsbDoctor.Text = "Doctor Form";
            this.tsbDoctor.Click += new System.EventHandler(this.toolStripLabel2_Click);
            // 
            // tsbBilling
            // 
            this.tsbBilling.Name = "tsbBilling";
            this.tsbBilling.Size = new System.Drawing.Size(71, 22);
            this.tsbBilling.Text = "Billing Form";
            this.tsbBilling.Click += new System.EventHandler(this.toolStripLabel3_Click);
            // 
            // tsbArrange
            // 
            this.tsbArrange.Name = "tsbArrange";
            this.tsbArrange.Size = new System.Drawing.Size(101, 22);
            this.tsbArrange.Text = "Arrange Windows";
            // 
            // HospitalDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(474, 280);
            this.ContextMenuStrip = this.contextMenuStrip1;
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "HospitalDashboard";
            this.Text = "HospitalDashboard";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fILEToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem PatientForm;
        private System.Windows.Forms.ToolStripMenuItem DoctorForm;
        private System.Windows.Forms.ToolStripMenuItem BillingForm;
        private System.Windows.Forms.ToolStripMenuItem btnExit;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripMenuItem cascadeToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem openPatientFormToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openDoctorFormToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem closeAllWindowsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cascadeToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem tileHorizontalToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem tileVerticalToolStripMenuItem1;
        private System.Windows.Forms.ToolStripLabel tsbPatient;
        private System.Windows.Forms.ToolStripLabel tsbDoctor;
        private System.Windows.Forms.ToolStripLabel tsbBilling;
        private System.Windows.Forms.ToolStripLabel tsbArrange;
    }
}

