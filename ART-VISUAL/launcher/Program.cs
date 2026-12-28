using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Reflection;

namespace ArtVisualLauncher;

internal static class Program
{
    [STAThread] static void Main(){ApplicationConfiguration.Initialize();Application.Run(new MainForm());}
}

internal sealed class MainForm : Form
{
    private readonly ComboBox version = new(){DropDownStyle=ComboBoxStyle.DropDownList,Width=250,Font=new Font("Segoe UI",10)};
    private readonly Label status = new(){AutoSize=false,Height=48,Dock=DockStyle.Bottom,TextAlign=ContentAlignment.MiddleLeft,Padding=new Padding(22,0,0,0),ForeColor=Color.FromArgb(150,190,210),Text="ГОТОВ К УСТАНОВКЕ  •  Выбери версию Minecraft"};
    private readonly Label pageTitle = new(){Text="Главная",AutoSize=false,Height=42,Font=new Font("Segoe UI",17,FontStyle.Bold),ForeColor=Color.White,Left=235,Top=92,Width=440};
    private readonly Panel content = new(){Left=235,Top=145,Width=430,Height=270,BackColor=Color.FromArgb(12,24,40)};
    private readonly string gameDir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),".minecraft");
    private string ModsPath=>Path.Combine(gameDir,"mods");
    private Color cyan=Color.FromArgb(70,220,255);
    public MainForm(){
        Text="ART VISUAL • CONTROL CENTER";ClientSize=new Size(700,470);MinimumSize=new Size(700,470);StartPosition=FormStartPosition.CenterScreen;
        BackColor=Color.FromArgb(6,11,22);ForeColor=Color.White;Font=new Font("Segoe UI",9);
        var sidebar=new Panel{Dock=DockStyle.Left,Width=205,BackColor=Color.FromArgb(9,19,34)};Controls.Add(sidebar);
        var logo=new Label{Text="ART\nVISUAL",Left=24,Top=22,Width=160,Height=80,Font=new Font("Segoe UI",24,FontStyle.Bold),ForeColor=cyan};sidebar.Controls.Add(logo);
        var sub=new Label{Text="CLIENT CONTROL CENTER",Left=26,Top=104,Width=165,ForeColor=Color.FromArgb(110,145,170),Font=new Font("Segoe UI",8,FontStyle.Bold)};sidebar.Controls.Add(sub);
        AddNav(sidebar,"ОБЗОР",145,()=>ShowPage("Главная","Управление клиентом ART VISUAL","Выбери версию игры и установи клиент.\nМеню в игре открывается клавишей RIGHT SHIFT."));
        AddNav(sidebar,"УСТАНОВКА",190,()=>ShowPage("Установка","Установка модификации","Установщик помещает нужные файлы в .minecraft\\mods.\nДля запуска выбери профиль Fabric в TLauncher."));
        AddNav(sidebar,"ПРОФИЛИ",235,()=>ShowPage("Профили","Профиль запуска","Рекомендуемый профиль: Fabric Loader.\nНе удаляй другие моды — ART VISUAL устанавливается отдельно."));
        AddNav(sidebar,"НАСТРОЙКИ",280,()=>ShowPage("Настройки","Параметры клиента","Текущая версия установщика: 2.0 • Тема: NEON CYBER\nНастройки HUD меняются внутри Minecraft."));
        var footer=new Label{Text="ART VISUAL  /  BUILD 2.0",Left=20,Top=425,Width=180,ForeColor=Color.FromArgb(80,115,140),Font=new Font("Segoe UI",8)};sidebar.Controls.Add(footer);
        Controls.Add(pageTitle);Controls.Add(content);
        var hero=new Panel{Left=235,Top=20,Width=430,Height=58,BackColor=Color.FromArgb(12,27,45)};Controls.Add(hero);
        hero.Controls.Add(new Label{Text="NEON CYBER EDITION",Left=16,Top=8,Width=240,ForeColor=cyan,Font=new Font("Segoe UI",11,FontStyle.Bold)});
        hero.Controls.Add(new Label{Text="FABRIC  •  CLIENT MOD",Left=17,Top=32,Width=240,ForeColor=Color.FromArgb(130,160,185),Font=new Font("Segoe UI",8)});
        version.Items.AddRange(new object[]{"Minecraft 1.21.4","Minecraft 1.16.5"});version.SelectedIndex=0;version.Left=245;version.Top=430;version.Width=180;Controls.Add(version);
        var install=Button("УСТАНОВИТЬ",445,426,cyan);install.Width=150;install.Click+=(_,_)=>Install();Controls.Add(install);
        Controls.Add(status);ShowPage("Главная","Управление клиентом ART VISUAL","Выбери версию игры и установи клиент.\nМеню в игре открывается клавишей RIGHT SHIFT.");
    }
    private void AddNav(Control parent,string label,int y,Action action){var b=Button(label,15,y,Color.FromArgb(18,36,55));b.Width=175;b.Height=34;b.TextAlign=ContentAlignment.MiddleLeft;b.Padding=new Padding(12,0,0,0);b.Click+=(_,_)=>action();parent.Controls.Add(b);}
    private Button Button(string text,int x,int y,Color color){var b=new Button{Text=text,Left=x,Top=y,Width=200,Height=38,FlatStyle=FlatStyle.Flat,BackColor=color,ForeColor=Color.White,Font=new Font("Segoe UI",9,FontStyle.Bold),Cursor=Cursors.Hand};b.FlatAppearance.BorderColor=Color.FromArgb(42,95,120);b.FlatAppearance.MouseOverBackColor=Color.FromArgb(25,65,88);return b;}
    private void ShowPage(string title,string heading,string body){pageTitle.Text=title;content.Controls.Clear();content.Controls.Add(new Label{Text=heading,Left=22,Top=22,Width=385,Height=38,Font=new Font("Segoe UI",13,FontStyle.Bold),ForeColor=cyan});content.Controls.Add(new Label{Text=body,Left=22,Top=72,Width=380,Height=100,Font=new Font("Segoe UI",10),ForeColor=Color.FromArgb(190,210,225)});content.Controls.Add(new Label{Text="●  Fabric client     ●  HUD & modules     ●  Two game versions",Left=22,Top=205,Width=390,Height=25,ForeColor=Color.FromArgb(115,170,190)});}
    private void Install(){try{Directory.CreateDirectory(ModsPath);string v=version.SelectedIndex==0?"1.21.4":"1.16.5";foreach(var f in Directory.GetFiles(ModsPath,"art-visual-*.jar"))File.Delete(f);Extract($"ArtVisualLauncher.art-visual-{v}.jar",Path.Combine(ModsPath,$"art-visual-{v}.jar"));Extract($"ArtVisualLauncher.fabric-api-{v}.jar",Path.Combine(ModsPath,$"fabric-api-{v}.jar"));status.Text=$"УСТАНОВЛЕНО • Minecraft {v} • Запусти Fabric-профиль в TLauncher";MessageBox.Show(status.Text,"ART VISUAL",MessageBoxButtons.OK,MessageBoxIcon.Information);}catch(Exception ex){MessageBox.Show(ex.Message,"Ошибка установки",MessageBoxButtons.OK,MessageBoxIcon.Error);}}
    private static void Extract(string resource,string destination){using Stream s=Assembly.GetExecutingAssembly().GetManifestResourceStream(resource)??throw new InvalidOperationException("В установщике отсутствует "+resource);using var d=File.Create(destination);s.CopyTo(d);}
}
