namespace DVLD.Forms.TestAppointments
{
    partial class frmTakeTest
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
            this.btnClose = new System.Windows.Forms.Button();
            this.grpTestTitle = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTestID = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.rdoFail = new System.Windows.Forms.RadioButton();
            this.rdoPass = new System.Windows.Forms.RadioButton();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblApplicationFees = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblTrial = new System.Windows.Forms.Label();
            this.lblClassType = new System.Windows.Forms.Label();
            this.lblApplicantName = new System.Windows.Forms.Label();
            this.lblApplicationid = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lbl1 = new System.Windows.Forms.Label();
            this.lblManagePeople = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.grpTestTitle.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(312, 641);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(148, 48);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // grpTestTitle
            // 
            this.grpTestTitle.Controls.Add(this.label1);
            this.grpTestTitle.Controls.Add(this.lblTestID);
            this.grpTestTitle.Controls.Add(this.label8);
            this.grpTestTitle.Controls.Add(this.txtNotes);
            this.grpTestTitle.Controls.Add(this.label4);
            this.grpTestTitle.Controls.Add(this.rdoFail);
            this.grpTestTitle.Controls.Add(this.rdoPass);
            this.grpTestTitle.Controls.Add(this.lblDate);
            this.grpTestTitle.Controls.Add(this.lblApplicationFees);
            this.grpTestTitle.Controls.Add(this.label2);
            this.grpTestTitle.Controls.Add(this.lblTrial);
            this.grpTestTitle.Controls.Add(this.lblClassType);
            this.grpTestTitle.Controls.Add(this.lblApplicantName);
            this.grpTestTitle.Controls.Add(this.lblApplicationid);
            this.grpTestTitle.Controls.Add(this.label6);
            this.grpTestTitle.Controls.Add(this.label7);
            this.grpTestTitle.Controls.Add(this.label5);
            this.grpTestTitle.Controls.Add(this.label3);
            this.grpTestTitle.Controls.Add(this.lbl1);
            this.grpTestTitle.Controls.Add(this.lblManagePeople);
            this.grpTestTitle.Location = new System.Drawing.Point(12, 12);
            this.grpTestTitle.Name = "grpTestTitle";
            this.grpTestTitle.Size = new System.Drawing.Size(624, 623);
            this.grpTestTitle.TabIndex = 2;
            this.grpTestTitle.TabStop = false;
            this.grpTestTitle.Text = "Vision Test";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(259, 371);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(115, 23);
            this.label1.TabIndex = 49;
            this.label1.Text = "Not Taken Yet";
            // 
            // lblTestID
            // 
            this.lblTestID.AutoSize = true;
            this.lblTestID.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblTestID.Location = new System.Drawing.Point(162, 371);
            this.lblTestID.Name = "lblTestID";
            this.lblTestID.Size = new System.Drawing.Size(71, 23);
            this.lblTestID.TabIndex = 48;
            this.lblTestID.Text = "Test ID :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Bold);
            this.label8.Location = new System.Drawing.Point(73, 465);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(63, 23);
            this.label8.TabIndex = 47;
            this.label8.Text = "Notes :";
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(175, 472);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(432, 145);
            this.txtNotes.TabIndex = 46;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(73, 424);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 23);
            this.label4.TabIndex = 45;
            this.label4.Text = "Results :";
            // 
            // rdoFail
            // 
            this.rdoFail.AutoSize = true;
            this.rdoFail.Location = new System.Drawing.Point(245, 430);
            this.rdoFail.Name = "rdoFail";
            this.rdoFail.Size = new System.Drawing.Size(41, 17);
            this.rdoFail.TabIndex = 44;
            this.rdoFail.TabStop = true;
            this.rdoFail.Text = "Fail";
            this.rdoFail.UseVisualStyleBackColor = true;
            // 
            // rdoPass
            // 
            this.rdoPass.AutoSize = true;
            this.rdoPass.Location = new System.Drawing.Point(178, 430);
            this.rdoPass.Name = "rdoPass";
            this.rdoPass.Size = new System.Drawing.Size(48, 17);
            this.rdoPass.TabIndex = 43;
            this.rdoPass.TabStop = true;
            this.rdoPass.Text = "Pass";
            this.rdoPass.UseVisualStyleBackColor = true;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblDate.Location = new System.Drawing.Point(259, 294);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(60, 23);
            this.lblDate.TabIndex = 42;
            this.lblDate.Text = "?????";
            // 
            // lblApplicationFees
            // 
            this.lblApplicationFees.AutoSize = true;
            this.lblApplicationFees.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblApplicationFees.Location = new System.Drawing.Point(259, 335);
            this.lblApplicationFees.Name = "lblApplicationFees";
            this.lblApplicationFees.Size = new System.Drawing.Size(60, 23);
            this.lblApplicationFees.TabIndex = 41;
            this.lblApplicationFees.Text = "?????";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(181, 335);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 23);
            this.label2.TabIndex = 40;
            this.label2.Text = "Fees:";
            // 
            // lblTrial
            // 
            this.lblTrial.AutoSize = true;
            this.lblTrial.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblTrial.Location = new System.Drawing.Point(259, 250);
            this.lblTrial.Name = "lblTrial";
            this.lblTrial.Size = new System.Drawing.Size(60, 23);
            this.lblTrial.TabIndex = 38;
            this.lblTrial.Text = "?????";
            // 
            // lblClassType
            // 
            this.lblClassType.AutoSize = true;
            this.lblClassType.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblClassType.Location = new System.Drawing.Point(259, 162);
            this.lblClassType.Name = "lblClassType";
            this.lblClassType.Size = new System.Drawing.Size(60, 23);
            this.lblClassType.TabIndex = 37;
            this.lblClassType.Text = "?????";
            // 
            // lblApplicantName
            // 
            this.lblApplicantName.AutoSize = true;
            this.lblApplicantName.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblApplicantName.Location = new System.Drawing.Point(259, 209);
            this.lblApplicantName.Name = "lblApplicantName";
            this.lblApplicantName.Size = new System.Drawing.Size(60, 23);
            this.lblApplicantName.TabIndex = 36;
            this.lblApplicantName.Text = "?????";
            // 
            // lblApplicationid
            // 
            this.lblApplicationid.AutoSize = true;
            this.lblApplicationid.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblApplicationid.Location = new System.Drawing.Point(259, 124);
            this.lblApplicationid.Name = "lblApplicationid";
            this.lblApplicationid.Size = new System.Drawing.Size(60, 23);
            this.lblApplicationid.TabIndex = 35;
            this.lblApplicationid.Text = "?????";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(184, 294);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(49, 23);
            this.label6.TabIndex = 34;
            this.label6.Text = "Date:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(181, 250);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(52, 23);
            this.label7.TabIndex = 33;
            this.label7.Text = "Trial :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(157, 162);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(76, 23);
            this.label5.TabIndex = 32;
            this.label5.Text = "D.Class :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(171, 209);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 23);
            this.label3.TabIndex = 31;
            this.label3.Text = "Name :";
            // 
            // lbl1
            // 
            this.lbl1.AutoSize = true;
            this.lbl1.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Bold);
            this.lbl1.Location = new System.Drawing.Point(84, 124);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(149, 23);
            this.lbl1.TabIndex = 30;
            this.lbl1.Text = "D.L.ApplicationID :";
            // 
            // lblManagePeople
            // 
            this.lblManagePeople.AutoSize = true;
            this.lblManagePeople.BackColor = System.Drawing.Color.Transparent;
            this.lblManagePeople.Font = new System.Drawing.Font("Arial Narrow", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblManagePeople.ForeColor = System.Drawing.Color.Red;
            this.lblManagePeople.Location = new System.Drawing.Point(167, 25);
            this.lblManagePeople.Name = "lblManagePeople";
            this.lblManagePeople.Size = new System.Drawing.Size(200, 43);
            this.lblManagePeople.TabIndex = 3;
            this.lblManagePeople.Text = "Test Results";
            // 
            // btnSave
            // 
            this.btnSave.Enabled = false;
            this.btnSave.Location = new System.Drawing.Point(476, 641);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(143, 48);
            this.btnSave.TabIndex = 42;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // frmTakeTest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(642, 695);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.grpTestTitle);
            this.Name = "frmTakeTest";
            this.Text = "frmTakeTest";
            this.grpTestTitle.ResumeLayout(false);
            this.grpTestTitle.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.GroupBox grpTestTitle;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblApplicationFees;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblTrial;
        private System.Windows.Forms.Label lblClassType;
        private System.Windows.Forms.Label lblApplicantName;
        private System.Windows.Forms.Label lblApplicationid;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Label lblManagePeople;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.RadioButton rdoFail;
        private System.Windows.Forms.RadioButton rdoPass;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTestID;
    }
}