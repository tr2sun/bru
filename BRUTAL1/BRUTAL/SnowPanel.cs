using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

// Token: 0x02000003 RID: 3
public class SnowPanel : Panel
{
	// Token: 0x06000007 RID: 7 RVA: 0x00002184 File Offset: 0x00000384
	public SnowPanel()
	{
		this.DoubleBuffered = true;
		this.BackColor = Color.Transparent;
		this.InitParticles();
		Timer timer = new Timer();
		timer.Interval = 16;
		timer.Tick += delegate(object s, EventArgs e)
		{
			this.UpdateParticles();
			base.Invalidate();
		};
		timer.Start();
	}

	// Token: 0x06000008 RID: 8 RVA: 0x00002208 File Offset: 0x00000408
	private void InitParticles()
	{
		for (int i = 0; i < 25; i++)
		{
			this.pos[i] = new PointF((float)this.r.Next(base.Width), (float)this.r.Next(base.Height));
			this.vel[i] = new PointF((float)(this.r.NextDouble() * 0.5 - 0.25), (float)(this.r.NextDouble() * 1.0 + 1.0));
			this.size[i] = 1f + (float)this.r.NextDouble() * 1f;
		}
	}

	// Token: 0x06000009 RID: 9 RVA: 0x000022D0 File Offset: 0x000004D0
	private void UpdateParticles()
	{
		for (int i = 0; i < 25; i++)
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

	// Token: 0x0600000A RID: 10 RVA: 0x000023FC File Offset: 0x000005FC
	protected override void OnPaint(PaintEventArgs e)
	{
		e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
		for (int i = 0; i < 25; i++)
		{
			this.DrawSnowflake(e.Graphics, this.pos[i], this.size[i]);
		}
	}

	// Token: 0x0600000B RID: 11 RVA: 0x00002444 File Offset: 0x00000644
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

	// Token: 0x04000003 RID: 3
	private const int ParticleCount = 25;

	// Token: 0x04000004 RID: 4
	private readonly Random r = new Random();

	// Token: 0x04000005 RID: 5
	private PointF[] pos = new PointF[25];

	// Token: 0x04000006 RID: 6
	private PointF[] vel = new PointF[25];

	// Token: 0x04000007 RID: 7
	private float[] size = new float[25];
}
