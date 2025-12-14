using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

// Token: 0x02000004 RID: 4
public class SnowPanel1 : Panel
{
	// Token: 0x0600000D RID: 13 RVA: 0x00002528 File Offset: 0x00000728
	public SnowPanel1()
	{
		this.DoubleBuffered = true;
		this.BackColor = Color.Transparent;
		base.HandleCreated += delegate(object s, EventArgs e)
		{
			if (!this.initialized)
			{
				this.InitParticles();
				this.initialized = true;
			}
		};
		base.Resize += delegate(object s, EventArgs e)
		{
			this.InitParticles();
		};
		Timer timer = new Timer();
		timer.Interval = 16;
		timer.Tick += delegate(object s, EventArgs e)
		{
			this.UpdateParticles();
			base.Invalidate();
		};
		timer.Start();
	}

	// Token: 0x0600000E RID: 14 RVA: 0x000025D4 File Offset: 0x000007D4
	private void InitParticles()
	{
		if (base.Width <= 0 || base.Height <= 0)
		{
			return;
		}
		for (int i = 0; i < 150; i++)
		{
			this.pos[i] = new PointF((float)this.r.Next(base.Width), (float)this.r.Next(base.Height));
			this.vel[i] = new PointF((float)(this.r.NextDouble() * 0.5 - 0.25), (float)(this.r.NextDouble() * 1.0 + 1.0));
			this.size[i] = 1f + (float)this.r.NextDouble() * 1f;
		}
	}

	// Token: 0x0600000F RID: 15 RVA: 0x000026B0 File Offset: 0x000008B0
	private void UpdateParticles()
	{
		for (int i = 0; i < 150; i++)
		{
			PointF[] array = this.pos;
			int num = i;
			array[num].X = array[num].X + this.vel[i].X;
			PointF[] array2 = this.pos;
			int num2 = i;
			array2[num2].Y = array2[num2].Y + this.vel[i].Y;
			if (this.pos[i].Y > (float)base.Height)
			{
				this.pos[i].Y = -this.size[i];
				this.pos[i].X = (float)this.r.Next(base.Width);
			}
			if (this.pos[i].X < 0f)
			{
				this.pos[i].X = (float)base.Width;
			}
			if (this.pos[i].X > (float)base.Width)
			{
				this.pos[i].X = 0f;
			}
		}
	}

	// Token: 0x06000010 RID: 16 RVA: 0x000027DC File Offset: 0x000009DC
	protected override void OnPaint(PaintEventArgs e)
	{
		e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
		for (int i = 0; i < 150; i++)
		{
			this.DrawSnowflake(e.Graphics, this.pos[i], this.size[i]);
		}
	}

	// Token: 0x06000011 RID: 17 RVA: 0x00002828 File Offset: 0x00000A28
	private void DrawSnowflake(Graphics g, PointF p, float s)
	{
		for (int i = 0; i < 3; i++)
		{
			int alpha = 30 - i * 10;
			float num = s + (float)(i * 2);
			using (SolidBrush solidBrush = new SolidBrush(Color.FromArgb(alpha, 255, 255, 255)))
			{
				g.FillEllipse(solidBrush, p.X - num / 2f, p.Y - num / 2f, num, num);
			}
		}
		using (SolidBrush solidBrush2 = new SolidBrush(Color.White))
		{
			g.FillEllipse(solidBrush2, p.X - s / 2f, p.Y - s / 2f, s, s);
		}
	}

	// Token: 0x04000008 RID: 8
	private const int ParticleCount = 150;

	// Token: 0x04000009 RID: 9
	private readonly Random r = new Random();

	// Token: 0x0400000A RID: 10
	private PointF[] pos = new PointF[150];

	// Token: 0x0400000B RID: 11
	private PointF[] vel = new PointF[150];

	// Token: 0x0400000C RID: 12
	private float[] size = new float[150];

	// Token: 0x0400000D RID: 13
	private bool initialized;
}
