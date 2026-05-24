using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

var bmp = new Bitmap(64, 64);
using (var g = Graphics.FromImage(bmp)) {
    g.Clear(Color.Teal);
    g.DrawString("L", new Font("Arial", 30, FontStyle.Bold), Brushes.White, 15, 10);
}
using var ms = new MemoryStream();
bmp.Save(ms, ImageFormat.Png);
byte[] pngBytes = ms.ToArray();

using var fs = new FileStream(@"d:\Likhoni\desktop-app\src\Lekhon.UI\icon.ico", FileMode.Create);
using var bw = new BinaryWriter(fs);
bw.Write((short)0);
bw.Write((short)1);
bw.Write((short)1);
bw.Write((byte)64);
bw.Write((byte)64);
bw.Write((byte)0);
bw.Write((byte)0);
bw.Write((short)1);
bw.Write((short)32);
bw.Write((int)pngBytes.Length);
bw.Write((int)22);
bw.Write(pngBytes);
