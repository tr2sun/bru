namespace BRUTAL
{
	// Token: 0x0200005F RID: 95
	public partial class Form8 : global::System.Windows.Forms.Form
	{
		// Token: 0x060001C1 RID: 449 RVA: 0x0001AF47 File Offset: 0x00019147
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0001AF68 File Offset: 0x00019168
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::BRUTAL.Form8));
			this.guna2BorderlessForm1 = new global::Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
			this.guna2Panel1 = new global::Guna.UI2.WinForms.Guna2Panel();
			this.guna2Panel9 = new global::Guna.UI2.WinForms.Guna2Panel();
			this.Status = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.guna2Button1 = new global::Guna.UI2.WinForms.Guna2Button();
			this.User = new global::Guna.UI2.WinForms.Guna2TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.guna2Separator1 = new global::Guna.UI2.WinForms.Guna2Separator();
			this.guna2Panel1.SuspendLayout();
			this.guna2Panel9.SuspendLayout();
			base.SuspendLayout();
			this.guna2BorderlessForm1.ContainerControl = this;
			this.guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6;
			this.guna2BorderlessForm1.ShadowColor = global::System.Drawing.Color.White;
			this.guna2BorderlessForm1.TransparentWhileDrag = true;
			this.guna2Panel1.BackColor = global::System.Drawing.Color.FromArgb(25, 25, 25);
			this.guna2Panel1.BorderColor = global::System.Drawing.Color.White;
			this.guna2Panel1.BorderThickness = 2;
			this.guna2Panel1.Controls.Add(this.guna2Panel9);
			this.guna2Panel1.Controls.Add(this.guna2Button1);
			this.guna2Panel1.Controls.Add(this.User);
			this.guna2Panel1.Controls.Add(this.label1);
			this.guna2Panel1.Controls.Add(this.guna2Separator1);
			this.guna2Panel1.Location = new global::System.Drawing.Point(0, 0);
			this.guna2Panel1.Name = "guna2Panel1";
			this.guna2Panel1.Size = new global::System.Drawing.Size(295, 200);
			this.guna2Panel1.TabIndex = 5;
			this.guna2Panel1.Paint += new global::System.Windows.Forms.PaintEventHandler(this.guna2Panel1_Paint);
			this.guna2Panel9.BackColor = global::System.Drawing.Color.FromArgb(22, 22, 24);
			this.guna2Panel9.BorderColor = global::System.Drawing.Color.White;
			this.guna2Panel9.BorderThickness = 2;
			this.guna2Panel9.Controls.Add(this.Status);
			this.guna2Panel9.Controls.Add(this.label2);
			this.guna2Panel9.Location = new global::System.Drawing.Point(10, 149);
			this.guna2Panel9.Name = "guna2Panel9";
			this.guna2Panel9.Size = new global::System.Drawing.Size(276, 41);
			this.guna2Panel9.TabIndex = 20;
			this.Status.AutoSize = true;
			this.Status.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 11.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Status.ForeColor = global::System.Drawing.Color.FromArgb(224, 224, 224);
			this.Status.Location = new global::System.Drawing.Point(64, 12);
			this.Status.Name = "Status";
			this.Status.Size = new global::System.Drawing.Size(145, 18);
			this.Status.TabIndex = 1;
			this.Status.Text = "Successful Or Failed";
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 11.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = global::System.Drawing.Color.FromArgb(224, 224, 224);
			this.label2.Location = new global::System.Drawing.Point(8, 12);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(58, 18);
			this.label2.TabIndex = 0;
			this.label2.Text = "Status :";
			this.guna2Button1.DisabledState.BorderColor = global::System.Drawing.Color.DarkGray;
			this.guna2Button1.DisabledState.CustomBorderColor = global::System.Drawing.Color.DarkGray;
			this.guna2Button1.DisabledState.FillColor = global::System.Drawing.Color.FromArgb(169, 169, 169);
			this.guna2Button1.DisabledState.ForeColor = global::System.Drawing.Color.FromArgb(141, 141, 141);
			this.guna2Button1.FillColor = global::System.Drawing.Color.FromArgb(34, 86, 128);
			this.guna2Button1.Font = new global::System.Drawing.Font("Segoe UI", 9f);
			this.guna2Button1.ForeColor = global::System.Drawing.Color.White;
			this.guna2Button1.Location = new global::System.Drawing.Point(10, 103);
			this.guna2Button1.Name = "guna2Button1";
			this.guna2Button1.Size = new global::System.Drawing.Size(276, 38);
			this.guna2Button1.TabIndex = 19;
			this.guna2Button1.Text = "Login ";
			this.guna2Button1.Click += new global::System.EventHandler(this.guna2Button1_Click);
			this.User.BorderColor = global::System.Drawing.Color.White;
			this.User.BorderThickness = 2;
			this.User.Cursor = global::System.Windows.Forms.Cursors.IBeam;
			this.User.DefaultText = "";
			this.User.DisabledState.BorderColor = global::System.Drawing.Color.FromArgb(208, 208, 208);
			this.User.DisabledState.FillColor = global::System.Drawing.Color.FromArgb(226, 226, 226);
			this.User.DisabledState.ForeColor = global::System.Drawing.Color.FromArgb(138, 138, 138);
			this.User.DisabledState.PlaceholderForeColor = global::System.Drawing.Color.FromArgb(138, 138, 138);
			this.User.FillColor = global::System.Drawing.Color.FromArgb(20, 20, 24);
			this.User.FocusedState.BorderColor = global::System.Drawing.Color.White;
			this.User.Font = new global::System.Drawing.Font("Segoe UI", 9f);
			this.User.ForeColor = global::System.Drawing.Color.White;
			this.User.HoverState.BorderColor = global::System.Drawing.Color.FromArgb(20, 20, 24);
			this.User.Location = new global::System.Drawing.Point(10, 55);
			this.User.Name = "User";
			this.User.PlaceholderForeColor = global::System.Drawing.Color.White;
			this.User.PlaceholderText = "License Key";
			this.User.SelectedText = "";
			this.User.Size = new global::System.Drawing.Size(276, 40);
			this.User.TabIndex = 18;
			this.User.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.User.TextChanged += new global::System.EventHandler(this.User_TextChanged);
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 18f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.FromArgb(224, 224, 224);
			this.label1.Location = new global::System.Drawing.Point(27, 9);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(243, 29);
			this.label1.TabIndex = 17;
			this.label1.Text = "DinhNamVN - Login";
			this.label1.Click += new global::System.EventHandler(this.label1_Click);
			this.guna2Separator1.BackColor = global::System.Drawing.Color.Transparent;
			this.guna2Separator1.FillColor = global::System.Drawing.Color.White;
			this.guna2Separator1.Location = new global::System.Drawing.Point(10, 41);
			this.guna2Separator1.Name = "guna2Separator1";
			this.guna2Separator1.Size = new global::System.Drawing.Size(276, 10);
			this.guna2Separator1.TabIndex = 16;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.Color.Black;
			base.ClientSize = new global::System.Drawing.Size(295, 200);
			base.Controls.Add(this.guna2Panel1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.Name = "Form8";
			this.Text = "LOGIN";
			this.guna2Panel1.ResumeLayout(false);
			this.guna2Panel1.PerformLayout();
			this.guna2Panel9.ResumeLayout(false);
			this.guna2Panel9.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04000380 RID: 896
		private global::System.ComponentModel.IContainer components;

		// Token: 0x04000381 RID: 897
		private global::Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;

		// Token: 0x04000382 RID: 898
		private global::Guna.UI2.WinForms.Guna2Panel guna2Panel1;

		// Token: 0x04000383 RID: 899
		private global::Guna.UI2.WinForms.Guna2TextBox User;

		// Token: 0x04000384 RID: 900
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000385 RID: 901
		private global::Guna.UI2.WinForms.Guna2Separator guna2Separator1;

		// Token: 0x04000386 RID: 902
		private global::Guna.UI2.WinForms.Guna2Button guna2Button1;

		// Token: 0x04000387 RID: 903
		private global::Guna.UI2.WinForms.Guna2Panel guna2Panel9;

		// Token: 0x04000388 RID: 904
		private global::System.Windows.Forms.Label Status;

		// Token: 0x04000389 RID: 905
		private global::System.Windows.Forms.Label label2;
	}
}
