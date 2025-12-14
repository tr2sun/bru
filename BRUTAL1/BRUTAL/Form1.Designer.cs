namespace BRUTAL
{
	// Token: 0x02000038 RID: 56
	public partial class Form1 : global::System.Windows.Forms.Form
	{
		// Token: 0x060000EE RID: 238 RVA: 0x00006FD4 File Offset: 0x000051D4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00006FF4 File Offset: 0x000051F4
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::BRUTAL.Form1));
			this.guna2BorderlessForm1 = new global::Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
			this.guna2Panel1 = new global::Guna.UI2.WinForms.Guna2Panel();
			this.guna2Panel7 = new global::Guna.UI2.WinForms.Guna2Panel();
			this.pictureBox5 = new global::System.Windows.Forms.PictureBox();
			this.guna2Panel6 = new global::Guna.UI2.WinForms.Guna2Panel();
			this.pictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.guna2Panel5 = new global::Guna.UI2.WinForms.Guna2Panel();
			this.label2 = new global::System.Windows.Forms.Label();
			this.guna2Panel4 = new global::Guna.UI2.WinForms.Guna2Panel();
			this.pictureBox3 = new global::System.Windows.Forms.PictureBox();
			this.guna2Panel3 = new global::Guna.UI2.WinForms.Guna2Panel();
			this.label1 = new global::System.Windows.Forms.Label();
			this.guna2Panel2 = new global::Guna.UI2.WinForms.Guna2Panel();
			this.pictureBox2 = new global::System.Windows.Forms.PictureBox();
			this.guna2Panel1.SuspendLayout();
			this.guna2Panel7.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.pictureBox5).BeginInit();
			this.guna2Panel6.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
			this.guna2Panel5.SuspendLayout();
			this.guna2Panel4.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.pictureBox3).BeginInit();
			this.guna2Panel3.SuspendLayout();
			this.guna2Panel2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.pictureBox2).BeginInit();
			base.SuspendLayout();
			this.guna2BorderlessForm1.ContainerControl = this;
			this.guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6;
			this.guna2BorderlessForm1.ShadowColor = global::System.Drawing.Color.White;
			this.guna2BorderlessForm1.TransparentWhileDrag = true;
			this.guna2Panel1.BackColor = global::System.Drawing.Color.FromArgb(25, 25, 25);
			this.guna2Panel1.BorderColor = global::System.Drawing.Color.White;
			this.guna2Panel1.BorderThickness = 2;
			this.guna2Panel1.Controls.Add(this.guna2Panel7);
			this.guna2Panel1.Controls.Add(this.guna2Panel6);
			this.guna2Panel1.Controls.Add(this.guna2Panel5);
			this.guna2Panel1.Controls.Add(this.guna2Panel4);
			this.guna2Panel1.Controls.Add(this.guna2Panel3);
			this.guna2Panel1.Controls.Add(this.guna2Panel2);
			this.guna2Panel1.Location = new global::System.Drawing.Point(0, 0);
			this.guna2Panel1.Name = "guna2Panel1";
			this.guna2Panel1.Size = new global::System.Drawing.Size(332, 64);
			this.guna2Panel1.TabIndex = 0;
			this.guna2Panel1.Paint += new global::System.Windows.Forms.PaintEventHandler(this.guna2Panel1_Paint);
			this.guna2Panel7.BackColor = global::System.Drawing.Color.Transparent;
			this.guna2Panel7.BorderColor = global::System.Drawing.Color.White;
			this.guna2Panel7.BorderRadius = 8;
			this.guna2Panel7.BorderThickness = 2;
			this.guna2Panel7.Controls.Add(this.pictureBox5);
			this.guna2Panel7.Location = new global::System.Drawing.Point(276, 10);
			this.guna2Panel7.Name = "guna2Panel7";
			this.guna2Panel7.Size = new global::System.Drawing.Size(47, 43);
			this.guna2Panel7.TabIndex = 5;
			this.pictureBox5.BackColor = global::System.Drawing.Color.Transparent;
			this.pictureBox5.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("pictureBox5.Image");
			this.pictureBox5.Location = new global::System.Drawing.Point(-5, -4);
			this.pictureBox5.Name = "pictureBox5";
			this.pictureBox5.Size = new global::System.Drawing.Size(56, 50);
			this.pictureBox5.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox5.TabIndex = 6;
			this.pictureBox5.TabStop = false;
			this.pictureBox5.Click += new global::System.EventHandler(this.pictureBox5_Click);
			this.guna2Panel6.BackColor = global::System.Drawing.Color.Transparent;
			this.guna2Panel6.BorderColor = global::System.Drawing.Color.White;
			this.guna2Panel6.BorderRadius = 8;
			this.guna2Panel6.BorderThickness = 2;
			this.guna2Panel6.Controls.Add(this.pictureBox1);
			this.guna2Panel6.Location = new global::System.Drawing.Point(223, 10);
			this.guna2Panel6.Name = "guna2Panel6";
			this.guna2Panel6.Size = new global::System.Drawing.Size(47, 43);
			this.guna2Panel6.TabIndex = 4;
			this.pictureBox1.BackColor = global::System.Drawing.Color.Transparent;
			this.pictureBox1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("pictureBox1.Image");
			this.pictureBox1.Location = new global::System.Drawing.Point(6, 5);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new global::System.Drawing.Size(35, 31);
			this.pictureBox1.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox1.TabIndex = 0;
			this.pictureBox1.TabStop = false;
			this.pictureBox1.Click += new global::System.EventHandler(this.pictureBox1_Click);
			this.guna2Panel5.BackColor = global::System.Drawing.Color.Transparent;
			this.guna2Panel5.BorderColor = global::System.Drawing.Color.White;
			this.guna2Panel5.BorderRadius = 8;
			this.guna2Panel5.BorderThickness = 2;
			this.guna2Panel5.Controls.Add(this.label2);
			this.guna2Panel5.Location = new global::System.Drawing.Point(169, 10);
			this.guna2Panel5.Name = "guna2Panel5";
			this.guna2Panel5.Size = new global::System.Drawing.Size(47, 43);
			this.guna2Panel5.TabIndex = 3;
			this.guna2Panel5.Paint += new global::System.Windows.Forms.PaintEventHandler(this.guna2Panel5_Paint);
			this.label2.AutoSize = true;
			this.label2.BackColor = global::System.Drawing.Color.Transparent;
			this.label2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 21.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = global::System.Drawing.Color.White;
			this.label2.Location = new global::System.Drawing.Point(1, 3);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(48, 33);
			this.label2.TabIndex = 0;
			this.label2.Text = "\ud83d\udc41";
			this.label2.Click += new global::System.EventHandler(this.label2_Click);
			this.guna2Panel4.BackColor = global::System.Drawing.Color.Transparent;
			this.guna2Panel4.BorderColor = global::System.Drawing.Color.White;
			this.guna2Panel4.BorderRadius = 8;
			this.guna2Panel4.BorderThickness = 2;
			this.guna2Panel4.Controls.Add(this.pictureBox3);
			this.guna2Panel4.Location = new global::System.Drawing.Point(115, 10);
			this.guna2Panel4.Name = "guna2Panel4";
			this.guna2Panel4.Size = new global::System.Drawing.Size(47, 43);
			this.guna2Panel4.TabIndex = 2;
			this.pictureBox3.BackColor = global::System.Drawing.Color.Transparent;
			this.pictureBox3.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("pictureBox3.Image");
			this.pictureBox3.Location = new global::System.Drawing.Point(-6, -7);
			this.pictureBox3.Name = "pictureBox3";
			this.pictureBox3.Size = new global::System.Drawing.Size(60, 56);
			this.pictureBox3.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox3.TabIndex = 0;
			this.pictureBox3.TabStop = false;
			this.pictureBox3.Click += new global::System.EventHandler(this.pictureBox3_Click);
			this.guna2Panel3.BackColor = global::System.Drawing.Color.Transparent;
			this.guna2Panel3.BorderColor = global::System.Drawing.Color.White;
			this.guna2Panel3.BorderRadius = 8;
			this.guna2Panel3.BorderThickness = 2;
			this.guna2Panel3.Controls.Add(this.label1);
			this.guna2Panel3.Location = new global::System.Drawing.Point(62, 10);
			this.guna2Panel3.Name = "guna2Panel3";
			this.guna2Panel3.Size = new global::System.Drawing.Size(47, 43);
			this.guna2Panel3.TabIndex = 1;
			this.label1.AutoSize = true;
			this.label1.BackColor = global::System.Drawing.Color.Transparent;
			this.label1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 20.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.Transparent;
			this.label1.Location = new global::System.Drawing.Point(3, 5);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(44, 31);
			this.label1.TabIndex = 0;
			this.label1.Text = "\ud83d\udc80";
			this.label1.Click += new global::System.EventHandler(this.label1_Click);
			this.guna2Panel2.BackColor = global::System.Drawing.Color.Transparent;
			this.guna2Panel2.BorderColor = global::System.Drawing.Color.White;
			this.guna2Panel2.BorderRadius = 8;
			this.guna2Panel2.BorderThickness = 2;
			this.guna2Panel2.Controls.Add(this.pictureBox2);
			this.guna2Panel2.Location = new global::System.Drawing.Point(9, 10);
			this.guna2Panel2.Name = "guna2Panel2";
			this.guna2Panel2.Size = new global::System.Drawing.Size(47, 43);
			this.guna2Panel2.TabIndex = 0;
			this.pictureBox2.BackColor = global::System.Drawing.Color.Transparent;
			this.pictureBox2.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("pictureBox2.Image");
			this.pictureBox2.Location = new global::System.Drawing.Point(-19, -16);
			this.pictureBox2.Name = "pictureBox2";
			this.pictureBox2.Size = new global::System.Drawing.Size(85, 75);
			this.pictureBox2.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox2.TabIndex = 0;
			this.pictureBox2.TabStop = false;
			this.pictureBox2.Click += new global::System.EventHandler(this.pictureBox2_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.Color.Black;
			base.ClientSize = new global::System.Drawing.Size(332, 65);
			base.Controls.Add(this.guna2Panel1);
			this.ForeColor = global::System.Drawing.SystemColors.ActiveCaptionText;
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.Name = "Form1";
			this.Text = "HOME";
			base.Load += new global::System.EventHandler(this.Form1_Load);
			this.guna2Panel1.ResumeLayout(false);
			this.guna2Panel7.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.pictureBox5).EndInit();
			this.guna2Panel6.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
			this.guna2Panel5.ResumeLayout(false);
			this.guna2Panel5.PerformLayout();
			this.guna2Panel4.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.pictureBox3).EndInit();
			this.guna2Panel3.ResumeLayout(false);
			this.guna2Panel3.PerformLayout();
			this.guna2Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.pictureBox2).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x0400014D RID: 333
		private global::System.ComponentModel.IContainer components;

		// Token: 0x0400014E RID: 334
		private global::Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;

		// Token: 0x0400014F RID: 335
		private global::Guna.UI2.WinForms.Guna2Panel guna2Panel1;

		// Token: 0x04000150 RID: 336
		private global::Guna.UI2.WinForms.Guna2Panel guna2Panel2;

		// Token: 0x04000151 RID: 337
		private global::Guna.UI2.WinForms.Guna2Panel guna2Panel6;

		// Token: 0x04000152 RID: 338
		private global::Guna.UI2.WinForms.Guna2Panel guna2Panel5;

		// Token: 0x04000153 RID: 339
		private global::Guna.UI2.WinForms.Guna2Panel guna2Panel4;

		// Token: 0x04000154 RID: 340
		private global::Guna.UI2.WinForms.Guna2Panel guna2Panel3;

		// Token: 0x04000155 RID: 341
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000156 RID: 342
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000157 RID: 343
		private global::System.Windows.Forms.PictureBox pictureBox1;

		// Token: 0x04000158 RID: 344
		private global::System.Windows.Forms.PictureBox pictureBox2;

		// Token: 0x04000159 RID: 345
		private global::System.Windows.Forms.PictureBox pictureBox3;

		// Token: 0x0400015A RID: 346
		private global::Guna.UI2.WinForms.Guna2Panel guna2Panel7;

		// Token: 0x0400015B RID: 347
		private global::System.Windows.Forms.PictureBox pictureBox5;
	}
}
