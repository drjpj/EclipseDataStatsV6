namespace EclipseDataStatsV6
{
    partial class Form1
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
            this.buttonRunStats = new System.Windows.Forms.Button();
            this.buttonLoadProcedures = new System.Windows.Forms.Button();
            this.buttonExportNovember = new System.Windows.Forms.Button();
            this.buttonGenerateUpload = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonRunStats
            // 
            this.buttonRunStats.Cursor = System.Windows.Forms.Cursors.Default;
            this.buttonRunStats.Location = new System.Drawing.Point(13, 13);
            this.buttonRunStats.Name = "buttonRunStats";
            this.buttonRunStats.Size = new System.Drawing.Size(155, 23);
            this.buttonRunStats.TabIndex = 0;
            this.buttonRunStats.Text = "Connect and Run Stats";
            this.buttonRunStats.UseVisualStyleBackColor = true;
            this.buttonRunStats.Click += new System.EventHandler(this.buttonRunStats_Click);
            // 
            // buttonLoadProcedures
            // 
            this.buttonLoadProcedures.Location = new System.Drawing.Point(13, 42);
            this.buttonLoadProcedures.Name = "buttonLoadProcedures";
            this.buttonLoadProcedures.Size = new System.Drawing.Size(155, 23);
            this.buttonLoadProcedures.TabIndex = 1;
            this.buttonLoadProcedures.Text = "Load Procedure Stats";
            this.buttonLoadProcedures.UseVisualStyleBackColor = true;
            this.buttonLoadProcedures.Click += new System.EventHandler(this.buttonLoadProcedures_Click);
            // 
            // buttonExportNovember
            // 
            this.buttonExportNovember.Location = new System.Drawing.Point(13, 72);
            this.buttonExportNovember.Name = "buttonExportNovember";
            this.buttonExportNovember.Size = new System.Drawing.Size(155, 23);
            this.buttonExportNovember.TabIndex = 2;
            this.buttonExportNovember.Text = "Export November Data";
            this.buttonExportNovember.UseVisualStyleBackColor = true;
            this.buttonExportNovember.Click += new System.EventHandler(this.buttonExportNovember_Click);
            // 
            // buttonGenerateUpload
            // 
            this.buttonGenerateUpload.Location = new System.Drawing.Point(12, 111);
            this.buttonGenerateUpload.Name = "buttonGenerateUpload";
            this.buttonGenerateUpload.Size = new System.Drawing.Size(155, 21);
            this.buttonGenerateUpload.TabIndex = 3;
            this.buttonGenerateUpload.Text = "Generate Upload Text";
            this.buttonGenerateUpload.UseVisualStyleBackColor = true;
            this.buttonGenerateUpload.Click += new System.EventHandler(this.buttonGenerateUpload_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonGenerateUpload);
            this.Controls.Add(this.buttonExportNovember);
            this.Controls.Add(this.buttonLoadProcedures);
            this.Controls.Add(this.buttonRunStats);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonRunStats;
        private System.Windows.Forms.Button buttonLoadProcedures;
        private System.Windows.Forms.Button buttonExportNovember;
        private System.Windows.Forms.Button buttonGenerateUpload;
    }
}

