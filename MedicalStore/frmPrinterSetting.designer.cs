using Microsoft.VisualBasic.CompilerServices;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace MedicalStore
{
    [DesignerGenerated()]
    public partial class frmPrinterSetting : Form
    {

        // Form overrides dispose to clean up the component list.
        [DebuggerNonUserCode()]
        protected override void Dispose(bool disposing)
        {
            try
            {
                if (disposing && components is object)
                {
                    components.Dispose();
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        // Required by the Windows Form Designer
        private System.ComponentModel.IContainer components;

        // NOTE: The following procedure is required by the Windows Form Designer
        // It can be modified using the Windows Form Designer.  
        // Do not modify it using the code editor.
        [DebuggerStepThrough()]
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrinterSetting));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.Label1 = new System.Windows.Forms.Label();
            this.Label2 = new System.Windows.Forms.Label();
            this.Panel3 = new System.Windows.Forms.Panel();
            this._btnDelete = new System.Windows.Forms.Button();
            this._btnUpdate = new System.Windows.Forms.Button();
            this._btnSave = new System.Windows.Forms.Button();
            this._btnNew = new System.Windows.Forms.Button();
            this.txtID = new System.Windows.Forms.TextBox();
            this.cmbPrinterType = new System.Windows.Forms.ComboBox();
            this.Label3 = new System.Windows.Forms.Label();
            this._dgw = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IsEnabled = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmbPrinter = new System.Windows.Forms.ComboBox();
            this.chkIsEnabled = new System.Windows.Forms.CheckBox();
            this.Label5 = new System.Windows.Forms.Label();
            this.Panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._dgw)).BeginInit();
            this.SuspendLayout();
            // 
            // Label1
            // 
            this.Label1.BackColor = System.Drawing.Color.LightSeaGreen;
            this.Label1.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.Label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Label1.Location = new System.Drawing.Point(0, 0);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(457, 29);
            this.Label1.TabIndex = 1;
            this.Label1.Text = "POS Printer Setting";
            this.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.Label2.Location = new System.Drawing.Point(12, 41);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(100, 20);
            this.Label2.TabIndex = 2;
            this.Label2.Text = "Printer Type :";
            // 
            // Panel3
            // 
            this.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Panel3.Controls.Add(this._btnDelete);
            this.Panel3.Controls.Add(this._btnUpdate);
            this.Panel3.Controls.Add(this._btnSave);
            this.Panel3.Controls.Add(this._btnNew);
            this.Panel3.Location = new System.Drawing.Point(15, 178);
            this.Panel3.Name = "Panel3";
            this.Panel3.Size = new System.Drawing.Size(428, 48);
            this.Panel3.TabIndex = 3;
            // 
            // _btnDelete
            // 
            this._btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this._btnDelete.Image = ((System.Drawing.Image)(resources.GetObject("_btnDelete.Image")));
            this._btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._btnDelete.Location = new System.Drawing.Point(325, 4);
            this._btnDelete.Name = "_btnDelete";
            this._btnDelete.Size = new System.Drawing.Size(95, 37);
            this._btnDelete.TabIndex = 3;
            this._btnDelete.Text = "&Delete";
            this._btnDelete.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this._btnDelete.UseVisualStyleBackColor = true;
            this._btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // _btnUpdate
            // 
            this._btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this._btnUpdate.Image = ((System.Drawing.Image)(resources.GetObject("_btnUpdate.Image")));
            this._btnUpdate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._btnUpdate.Location = new System.Drawing.Point(219, 4);
            this._btnUpdate.Name = "_btnUpdate";
            this._btnUpdate.Size = new System.Drawing.Size(95, 37);
            this._btnUpdate.TabIndex = 2;
            this._btnUpdate.Text = "&Update";
            this._btnUpdate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this._btnUpdate.UseVisualStyleBackColor = true;
            this._btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // _btnSave
            // 
            this._btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this._btnSave.Image = ((System.Drawing.Image)(resources.GetObject("_btnSave.Image")));
            this._btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._btnSave.Location = new System.Drawing.Point(113, 4);
            this._btnSave.Name = "_btnSave";
            this._btnSave.Size = new System.Drawing.Size(95, 37);
            this._btnSave.TabIndex = 1;
            this._btnSave.Text = "&Save";
            this._btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this._btnSave.UseVisualStyleBackColor = true;
            this._btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // _btnNew
            // 
            this._btnNew.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnNew.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            //this._btnNew.Image = global::MedicalStore.Properties.Resources.AddFile_32x32;
            this._btnNew.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._btnNew.Location = new System.Drawing.Point(8, 4);
            this._btnNew.Name = "_btnNew";
            this._btnNew.Size = new System.Drawing.Size(95, 37);
            this._btnNew.TabIndex = 0;
            this._btnNew.Text = "&New";
            this._btnNew.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this._btnNew.UseVisualStyleBackColor = true;
            this._btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(0, -1);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(21, 23);
            this.txtID.TabIndex = 4;
            this.txtID.Visible = false;
            // 
            // cmbPrinterType
            // 
            this.cmbPrinterType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPrinterType.FormattingEnabled = true;
            this.cmbPrinterType.Items.AddRange(new object[] {
            "Ticket Printer",
            "Invoice Printer"});
            this.cmbPrinterType.Location = new System.Drawing.Point(125, 41);
            this.cmbPrinterType.Name = "cmbPrinterType";
            this.cmbPrinterType.Size = new System.Drawing.Size(145, 25);
            this.cmbPrinterType.TabIndex = 0;
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.Label3.Location = new System.Drawing.Point(12, 66);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(105, 20);
            this.Label3.TabIndex = 5;
            this.Label3.Text = "Printer Name:";
            // 
            // _dgw
            // 
            this._dgw.AllowUserToAddRows = false;
            this._dgw.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FloralWhite;
            this._dgw.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this._dgw.BackgroundColor = System.Drawing.Color.White;
            this._dgw.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.Orange;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.LightSteelBlue;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._dgw.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this._dgw.ColumnHeadersHeight = 30;
            this._dgw.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.IsEnabled});
            this._dgw.Cursor = System.Windows.Forms.Cursors.Hand;
            this._dgw.EnableHeadersVisualStyles = false;
            this._dgw.GridColor = System.Drawing.Color.White;
            this._dgw.Location = new System.Drawing.Point(15, 232);
            this._dgw.MultiSelect = false;
            this._dgw.Name = "_dgw";
            this._dgw.ReadOnly = true;
            this._dgw.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.LightSeaGreen;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.Orange;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._dgw.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this._dgw.RowHeadersWidth = 25;
            this._dgw.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.MediumTurquoise;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            this._dgw.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this._dgw.RowTemplate.Height = 18;
            this._dgw.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this._dgw.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._dgw.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._dgw.Size = new System.Drawing.Size(429, 100);
            this._dgw.TabIndex = 4;
            this._dgw.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.dgw_RowPostPaint);
            this._dgw.MouseClick += new System.Windows.Forms.MouseEventHandler(this.dgw_MouseClick);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "ID";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Visible = false;
            this.Column1.Width = 125;
            // 
            // Column2
            // 
            this.Column2.FillWeight = 96.70051F;
            this.Column2.HeaderText = "Printer Type";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Width = 125;
            // 
            // Column3
            // 
            this.Column3.FillWeight = 96.70051F;
            this.Column3.HeaderText = "Printer Name";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Width = 206;
            // 
            // IsEnabled
            // 
            this.IsEnabled.FillWeight = 106.599F;
            this.IsEnabled.HeaderText = "IsEnabled";
            this.IsEnabled.MinimumWidth = 6;
            this.IsEnabled.Name = "IsEnabled";
            this.IsEnabled.ReadOnly = true;
            this.IsEnabled.Width = 70;
            // 
            // cmbPrinter
            // 
            this.cmbPrinter.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.cmbPrinter.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPrinter.FormattingEnabled = true;
            this.cmbPrinter.Location = new System.Drawing.Point(125, 68);
            this.cmbPrinter.Name = "cmbPrinter";
            this.cmbPrinter.Size = new System.Drawing.Size(257, 25);
            this.cmbPrinter.TabIndex = 1;
            // 
            // chkIsEnabled
            // 
            this.chkIsEnabled.AutoSize = true;
            this.chkIsEnabled.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.chkIsEnabled.Location = new System.Drawing.Point(15, 92);
            this.chkIsEnabled.Name = "chkIsEnabled";
            this.chkIsEnabled.Size = new System.Drawing.Size(90, 23);
            this.chkIsEnabled.TabIndex = 2;
            this.chkIsEnabled.Text = "IsEnabled";
            this.chkIsEnabled.UseVisualStyleBackColor = true;
            // 
            // Label5
            // 
            this.Label5.AutoSize = true;
            this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Label5.Location = new System.Drawing.Point(12, 121);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(416, 54);
            this.Label5.TabIndex = 9;
            this.Label5.Text = "Note : If printer is shared on network then use network path of \r\nshared printer " +
    "as printer name\r\ne.g. : \\\\ServerName\\PrinterName";
            // 
            // frmPrinterSetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(456, 341);
            this.Controls.Add(this.Label5);
            this.Controls.Add(this.chkIsEnabled);
            this.Controls.Add(this.cmbPrinter);
            this.Controls.Add(this.cmbPrinterType);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.Label3);
            this.Controls.Add(this._dgw);
            this.Controls.Add(this.Panel3);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.Label1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmPrinterSetting";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Printer Setting";
            this.Load += new System.EventHandler(this.frmSMSSetting_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmPrinterSetting_KeyDown);
            this.Panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._dgw)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        internal Label Label1;
        internal Label Label2;
        internal Panel Panel3;
        private Button _btnDelete;

        internal Button btnDelete
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _btnDelete;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                if (_btnDelete != null)
                {
                    _btnDelete.Click -= btnDelete_Click;
                }

                _btnDelete = value;
                if (_btnDelete != null)
                {
                    _btnDelete.Click += btnDelete_Click;
                }
            }
        }

        private Button _btnUpdate;

        internal Button btnUpdate
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _btnUpdate;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                if (_btnUpdate != null)
                {
                    _btnUpdate.Click -= btnUpdate_Click;
                }

                _btnUpdate = value;
                if (_btnUpdate != null)
                {
                    _btnUpdate.Click += btnUpdate_Click;
                }
            }
        }

        private Button _btnSave;

        internal Button btnSave
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _btnSave;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                if (_btnSave != null)
                {
                    _btnSave.Click -= btnSave_Click;
                }

                _btnSave = value;
                if (_btnSave != null)
                {
                    _btnSave.Click += btnSave_Click;
                }
            }
        }

        internal TextBox txtID;
        internal ComboBox cmbPrinterType;
        private Button _btnNew;

        internal Button btnNew
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _btnNew;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                if (_btnNew != null)
                {
                    _btnNew.Click -= btnNew_Click;
                }

                _btnNew = value;
                if (_btnNew != null)
                {
                    _btnNew.Click += btnNew_Click;
                }
            }
        }

        internal Label Label3;
        private DataGridView _dgw;

        internal DataGridView dgw
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _dgw;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                if (_dgw != null)
                {
                    _dgw.MouseClick -= dgw_MouseClick;
                    _dgw.RowPostPaint -= dgw_RowPostPaint;
                }

                _dgw = value;
                if (_dgw != null)
                {
                    _dgw.MouseClick += dgw_MouseClick;
                    _dgw.RowPostPaint += dgw_RowPostPaint;
                }
            }
        }

        internal ComboBox cmbPrinter;
        internal CheckBox chkIsEnabled;
        internal Label Label5;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn IsEnabled;
    }
}