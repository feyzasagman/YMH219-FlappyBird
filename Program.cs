using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
static class Program { [STAThread] static void Main(){ ApplicationConfiguration.Initialize(); Application.Run(new GameForm()); } }
class Bird { public float Y=180, Velocity; public RectangleF Bounds => new(90,Y,30,25); public void Step(){Velocity+=0.45f;Y+=Velocity;} }
class Pipe { public float X; public int Gap; public bool Passed; public Pipe(float x){X=x;Gap=Random.Shared.Next(90,250);} }
class GameForm:Form {
 Bird bird=new(); List<Pipe> pipes=new(); int score; bool over; readonly System.Windows.Forms.Timer timer=new(){Interval=20};
 public GameForm(){Text="Flappy Bird";ClientSize=new(640,480);DoubleBuffered=true;KeyPreview=true; var restart=new Button{Text="Yeni oyun",Location=new(510,8),Size=new(120,30)};Controls.Add(restart);restart.Click+=(s,e)=>Reset();timer.Tick+=(s,e)=>TickGame();Reset();}

 protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
 {
     if (keyData != Keys.Space || over)
         return base.ProcessCmdKey(ref msg, keyData);

     bird.Velocity = -7;
     return true;
 }
 void Reset(){bird=new();pipes=new(){new(350),new(650)};score=0;over=false;timer.Start();Invalidate();}
 void TickGame(){bird.Step();foreach(var p in pipes){p.X-=4;if(p.X+65<90&&!p.Passed){p.Passed=true;score++;}if(p.X+65<0){p.X=pipes.Max(q=>q.X)+300;p.Gap=Random.Shared.Next(90,250);p.Passed=false;}if(bird.Bounds.IntersectsWith(new RectangleF(p.X,0,65,p.Gap))||bird.Bounds.IntersectsWith(new RectangleF(p.X,p.Gap+145,65,435-p.Gap-145)))over=true;}if(bird.Y<0||bird.Y+25>=435)over=true;if(over)timer.Stop();Invalidate();}
 protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);var g=e.Graphics;g.Clear(Color.LightSkyBlue);foreach(var p in pipes){g.FillRectangle(Brushes.SeaGreen,p.X,0,65,p.Gap);g.FillRectangle(Brushes.SeaGreen,p.X,p.Gap+145,65,435-p.Gap-145);}g.FillRectangle(Brushes.SandyBrown,0,435,640,45);g.FillEllipse(Brushes.Gold,bird.Bounds);g.DrawString($"Skor: {score} | SPACE: Zıpla",Font,Brushes.Black,10,10);if(over){using var gameOverFont=new Font(Font.FontFamily,22);g.DrawString("GAME OVER - Yeni oyun",gameOverFont,Brushes.DarkRed,140,200);}}
}