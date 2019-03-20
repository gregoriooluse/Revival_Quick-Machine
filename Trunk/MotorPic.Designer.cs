namespace QuickMotorV2
{
    partial class MotorPic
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this._motorPictureBox = new System.Windows.Forms.PictureBox();
            this._selectContextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this._selectPointContextMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this._selectBlockContextMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this._shapeToothToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this._shapeLobeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this._lblErrorMessage = new System.Windows.Forms.Label();
            this._txtRotorAngle = new System.Windows.Forms.TextBox();
            this._setAngle = new System.Windows.Forms.Button();
            this._lblMessage = new System.Windows.Forms.Label();
            this._lblPos = new System.Windows.Forms.Label();
            this._helpToolTip = new System.Windows.Forms.ToolTip(this.components);
            this._makeUniformStatorToothToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this._makeUniformRotorLobeToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this._motorPictureBox)).BeginInit();
            this._selectContextMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // _motorPictureBox
            // 
            this._motorPictureBox.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this._motorPictureBox.ContextMenuStrip = this._selectContextMenu;
            this._motorPictureBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this._motorPictureBox.Location = new System.Drawing.Point(0, 0);
            this._motorPictureBox.Name = "_motorPictureBox";
            this._motorPictureBox.Size = new System.Drawing.Size(642, 644);
            this._motorPictureBox.TabIndex = 0;
            this._motorPictureBox.TabStop = false;
            this._helpToolTip.SetToolTip(this._motorPictureBox, "Click and drag rotor lobe to rotate.  Right click to add points/blocks");
            this._motorPictureBox.Paint += new System.Windows.Forms.PaintEventHandler(this.MotorPicPaint);
            this._motorPictureBox.MouseDown += new System.Windows.Forms.MouseEventHandler(this.MotorPictureBoxMouseDown);
            this._motorPictureBox.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MotorPictureBoxMouseMove);
            this._motorPictureBox.MouseUp += new System.Windows.Forms.MouseEventHandler(this.MotorPictureBoxMouseUp);
            this._motorPictureBox.Resize += new System.EventHandler(this.MotorPictureBoxResize);
            // 
            // _selectContextMenu
            // 
            this._selectContextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._selectPointContextMenuItem,
            this._selectBlockContextMenuItem,
            this._shapeToothToolStripMenuItem,
            this._shapeLobeToolStripMenuItem,
            this._makeUniformStatorToothToolStripMenuItem,
            this._makeUniformRotorLobeToolStripMenuItem1});
            this._selectContextMenu.Name = "_selectContextMenu";
            this._selectContextMenu.Size = new System.Drawing.Size(171, 158);
            this._selectContextMenu.Closed += new System.Windows.Forms.ToolStripDropDownClosedEventHandler(this.SelectContextMenuClosed);
            this._selectContextMenu.Opening += new System.ComponentModel.CancelEventHandler(this._selectContextMenu_Opening);
            // 
            // _selectPointContextMenuItem
            // 
            this._selectPointContextMenuItem.Name = "_selectPointContextMenuItem";
            this._selectPointContextMenuItem.Size = new System.Drawing.Size(170, 22);
            this._selectPointContextMenuItem.Text = "Select PointVector";
            this._selectPointContextMenuItem.Click += new System.EventHandler(this._selectPointContextMenuItem_Click);
            // 
            // _selectBlockContextMenuItem
            // 
            this._selectBlockContextMenuItem.Name = "_selectBlockContextMenuItem";
            this._selectBlockContextMenuItem.Size = new System.Drawing.Size(170, 22);
            this._selectBlockContextMenuItem.Text = "Select Block";
            this._selectBlockContextMenuItem.Click += new System.EventHandler(this._selectBlockContextMenuItem_Click);
            // 
            // _shapeToothToolStripMenuItem
            // 
            this._shapeToothToolStripMenuItem.Name = "_shapeToothToolStripMenuItem";
            this._shapeToothToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this._shapeToothToolStripMenuItem.Text = "Shape Tooth";
            this._shapeToothToolStripMenuItem.Visible = false;
            this._shapeToothToolStripMenuItem.Click += new System.EventHandler(this.ShapeToothToolStripMenuItemClick);
            // 
            // _shapeLobeToolStripMenuItem
            // 
            this._shapeLobeToolStripMenuItem.Name = "_shapeLobeToolStripMenuItem";
            this._shapeLobeToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this._shapeLobeToolStripMenuItem.Text = "Shape Lobe";
            this._shapeLobeToolStripMenuItem.Visible = false;
            this._shapeLobeToolStripMenuItem.Click += new System.EventHandler(this._shapeLobeToolStripMenuItem_Click);
            // 
            // _lblErrorMessage
            // 
            this._lblErrorMessage.AutoSize = true;
            this._lblErrorMessage.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this._lblErrorMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._lblErrorMessage.ForeColor = System.Drawing.Color.Red;
            this._lblErrorMessage.Location = new System.Drawing.Point(3, 9);
            this._lblErrorMessage.Name = "_lblErrorMessage";
            this._lblErrorMessage.Size = new System.Drawing.Size(135, 16);
            this._lblErrorMessage.TabIndex = 1;
            this._lblErrorMessage.Text = "Unable to draw Motor";
            // 
            // _txtRotorAngle
            // 
            this._txtRotorAngle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._txtRotorAngle.Location = new System.Drawing.Point(573, 621);
            this._txtRotorAngle.Name = "_txtRotorAngle";
            this._txtRotorAngle.Size = new System.Drawing.Size(66, 20);
            this._txtRotorAngle.TabIndex = 3;
            // 
            // _setAngle
            // 
            this._setAngle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._setAngle.Location = new System.Drawing.Point(477, 621);
            this._setAngle.Name = "_setAngle";
            this._setAngle.Size = new System.Drawing.Size(90, 23);
            this._setAngle.TabIndex = 4;
            this._setAngle.Text = "Set Angle (deg)";
            this._setAngle.UseVisualStyleBackColor = true;
            this._setAngle.Click += new System.EventHandler(this.SetAngleClick);
            // 
            // _lblMessage
            // 
            this._lblMessage.AutoSize = true;
            this._lblMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._lblMessage.Location = new System.Drawing.Point(3, 9);
            this._lblMessage.Name = "_lblMessage";
            this._lblMessage.Size = new System.Drawing.Size(0, 18);
            this._lblMessage.TabIndex = 5;
            this._lblMessage.Visible = false;
            // 
            // _lblPos
            // 
            this._lblPos.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._lblPos.AutoSize = true;
            this._lblPos.Location = new System.Drawing.Point(474, 14);
            this._lblPos.Name = "_lblPos";
            this._lblPos.Size = new System.Drawing.Size(62, 13);
            this._lblPos.TabIndex = 6;
            this._lblPos.Text = "Position = ()";
            // 
            // _makeUniformStatorToothToolStripMenuItem
            // 
            this._makeUniformStatorToothToolStripMenuItem.Name = "_makeUniformStatorToothToolStripMenuItem";
            this._makeUniformStatorToothToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this._makeUniformStatorToothToolStripMenuItem.Text = "Make Uniform";
            this._makeUniformStatorToothToolStripMenuItem.Visible = false;
            this._makeUniformStatorToothToolStripMenuItem.Click += new System.EventHandler(this._makeUniformStatorToothToolStripMenuItem_Click);
            // 
            // _makeUniformRotorLobeToolStripMenuItem1
            // 
            this._makeUniformRotorLobeToolStripMenuItem1.Name = "_makeUniformRotorLobeToolStripMenuItem1";
            this._makeUniformRotorLobeToolStripMenuItem1.Size = new System.Drawing.Size(170, 22);
            this._makeUniformRotorLobeToolStripMenuItem1.Text = "Make Uniform";
            this._makeUniformRotorLobeToolStripMenuItem1.Visible = false;
            this._makeUniformRotorLobeToolStripMenuItem1.Click += new System.EventHandler(this.makeUniformRotorLobeToolStripMenuItem1_Click);
            // 
            // MotorPic
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this._lblPos);
            this.Controls.Add(this._lblMessage);
            this.Controls.Add(this._setAngle);
            this.Controls.Add(this._txtRotorAngle);
            this.Controls.Add(this._lblErrorMessage);
            this.Controls.Add(this._motorPictureBox);
            this.Name = "MotorPic";
            this.Size = new System.Drawing.Size(642, 644);
            this.Load += new System.EventHandler(this.MotorPicLoad);
            ((System.ComponentModel.ISupportInitialize)(this._motorPictureBox)).EndInit();
            this._selectContextMenu.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox _motorPictureBox;
        private System.Windows.Forms.Label _lblErrorMessage;
        private System.Windows.Forms.TextBox _txtRotorAngle;
        private System.Windows.Forms.Button _setAngle;
        private System.Windows.Forms.Label _lblMessage;
        private System.Windows.Forms.Label _lblPos;
        private System.Windows.Forms.ContextMenuStrip _selectContextMenu;
        private System.Windows.Forms.ToolStripMenuItem _selectPointContextMenuItem;
        private System.Windows.Forms.ToolStripMenuItem _selectBlockContextMenuItem;
        private System.Windows.Forms.ToolTip _helpToolTip;
        private System.Windows.Forms.ToolStripMenuItem _shapeToothToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem _shapeLobeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem _makeUniformStatorToothToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem _makeUniformRotorLobeToolStripMenuItem1;
    }
}
