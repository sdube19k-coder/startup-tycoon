using System;
using System.Drawing;
using System.Drawing.Imaging;
class Import {
 static void Main(){
 var a=new Bitmap("ref0.png");var b=new Bitmap("ref1.png");var c=new Bitmap("ref3.png");
 int[,] boxes={{14,172,96,258},{411,170,85,261},{785,169,104,261},{1178,171,87,259},{21,614,89,260},{397,616,109,252},{792,613,85,257},{1170,615,99,255},{354,108,90,211},{1122,104,102,215},{362,341,74,214},{1118,341,102,214},{361,575,83,199},{1120,574,94,201},{360,792,90,213},{1124,791,89,215}};
 for(int i=0;i<16;i++){
 var p=(i<8?a:b).Clone(new Rectangle(boxes[i,0],boxes[i,1],boxes[i,2],boxes[i,3]),PixelFormat.Format32bppArgb);
 for(int y=0;y<p.Height;y++)for(int x=0;x<p.Width;x++){
 var t=p.GetPixel(x,y);
 if(t.R>155 && t.B>=t.R-5 && Math.Abs(t.R-t.G)<23 && t.B-t.R<35 && (t.R<243 || i!=9))p.SetPixel(x,y,Color.Transparent);
 }
 p.Save("npc"+i+".png",ImageFormat.Png);
 }
 c.Clone(new Rectangle(19,8,88,88),PixelFormat.Format32bppArgb).Save("face.png",ImageFormat.Png);
 c.Clone(new Rectangle(1218,480,450,249),PixelFormat.Format32bppArgb).Save("store.png",ImageFormat.Png);
 if(!System.IO.File.Exists("hero.png"))return;
 var h=new Bitmap("hero.png");
 for(int i=0;i<4;i++){
 int l=h.Width,r=0,u=h.Height,d=0;
 for(int x=i*h.Width/4;x<(i+1)*h.Width/4;x++)for(int y=0;y<h.Height;y++)if(h.GetPixel(x,y).A>90){l=Math.Min(x,l);r=Math.Max(x,r);u=Math.Min(u,y);d=Math.Max(y,d);}
 var f=h.Clone(new Rectangle(l,u,r-l+1,d-u+1),PixelFormat.Format32bppArgb);if(i==1)f.RotateFlip(RotateFlipType.RotateNoneFlipX);f.Save("h"+i+".png",ImageFormat.Png);
 }
 }
}

