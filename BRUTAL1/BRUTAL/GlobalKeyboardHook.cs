using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;

// Token: 0x02000002 RID: 2
public class GlobalKeyboardHook
{
	// Token: 0x14000001 RID: 1
	// (add) Token: 0x06000002 RID: 2 RVA: 0x00002058 File Offset: 0x00000258
	// (remove) Token: 0x06000003 RID: 3 RVA: 0x00002090 File Offset: 0x00000290
	public event Action<Keys> OnKeyPressed;

	// Token: 0x06000004 RID: 4
	[DllImport("user32.dll")]
	private static extern short GetAsyncKeyState(Keys vKey);

	// Token: 0x06000005 RID: 5 RVA: 0x000020C8 File Offset: 0x000002C8
	public void CheckKeys()
	{
		foreach (object obj in Enum.GetValues(typeof(Keys)))
		{
			Keys keys = (Keys)obj;
			if (((int)GlobalKeyboardHook.GetAsyncKeyState(keys) & 32768) != 0)
			{
				if (!this.pressedKeys.Contains(keys))
				{
					this.pressedKeys.Add(keys);
					Action<Keys> onKeyPressed = this.OnKeyPressed;
					if (onKeyPressed != null)
					{
						onKeyPressed(keys);
					}
				}
			}
			else
			{
				this.pressedKeys.Remove(keys);
			}
		}
	}

	// Token: 0x04000001 RID: 1
	private HashSet<Keys> pressedKeys = new HashSet<Keys>();
}
