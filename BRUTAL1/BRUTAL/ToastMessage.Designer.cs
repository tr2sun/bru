// Token: 0x02000005 RID: 5
public partial class ToastMessage : global::System.Windows.Forms.Form
{
	// Token: 0x06000017 RID: 23 RVA: 0x00002AE8 File Offset: 0x00000CE8
	private void InitializeComponent()
	{
		this.components = new global::System.ComponentModel.Container();
		this.guna2BorderlessForm1 = new global::Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
		base.SuspendLayout();
		this.guna2BorderlessForm1.ContainerControl = this;
		this.guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6;
		this.guna2BorderlessForm1.ShadowColor = global::System.Drawing.Color.White;
		this.guna2BorderlessForm1.TransparentWhileDrag = true;
		base.ClientSize = new global::System.Drawing.Size(284, 261);
		base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
		base.Name = "ToastMessage";
		base.Load += new global::System.EventHandler(this.ToastMessage_Load);
		base.ResumeLayout(false);
	}

	// Token: 0x0400000F RID: 15
	private global::Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;

	// Token: 0x04000010 RID: 16
	private global::System.ComponentModel.IContainer components;
}
