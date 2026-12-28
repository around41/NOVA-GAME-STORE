using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Text.Json;

namespace ArtVisualLauncher;

internal static class Program
{
    [STAThread] static void Main(){ApplicationConfiguration.Initialize();Application.Run(new MainForm());}
}
internal sealed class UserSettings { public string GamePath {get;set;}=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),".minecraft"); public string Version {get;set;}="1.21.4"; public string Accent {get;set;}="CYAN"; }
internal sealed class MainForm : Form
{
    readonly string settingsFile=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"ART VISUAL","settings.json");
    UserSettings cfg=new();
    readonly Color bg=Color.FromArgb(8,12,22),panel=Color.FromArgb(15,23,39),panel2=Color.FromArgb(20,32,51),muted=Color.FromArgb(139,158,183);
    Color Accent=>cfg.Accent switch{"PINK"=>Color.FromArgb(255,87,190),"LIME"=>Color.FromArgb(157,255,104),_=>Color.FromArgb(69,216,255)};
    Panel side=new(),body=new(),top=new(); Label status=new(); ComboBox version=new(); TextBox gamePath=new(); string page="Главная";
    string ModsPath=>Path.Combine(cfg.GamePath,"mods");
    public MainForm(){
      LoadSettings();Text="ART VISUAL";StartPosition=FormStartPosition.CenterScreen;MinimumSize=new Size(980,650);Size=new Size(1120,740);BackColor=bg;ForeColor=Color.White;Font=new Font("Segoe UI",9);DoubleBuffered=true;
      side=new Panel{Dock=DockStyle.Left,Width=225,BackColor=Color.FromArgb(10,17,30),Padding=new Padding(16)};Controls.Add(side);
      var logo=new Label{Text="ART VISUAL",Dock=DockStyle.Top,Height=65,Font=new Font("Segoe UI",23,FontStyle.Bold),ForeColor=Accent,TextAlign=ContentAlignment.MiddleLeft};side.Controls.Add(logo);
      var sub=new Label{Text="MINECRAFT CLIENT  /  CONTROL HUB",Dock=DockStyle.Top,Height=30,ForeColor=muted,Font=new Font("Segoe UI",7,FontStyle.Bold)};side.Controls.Add(sub);
      var nav=new FlowLayoutPanel{Dock=DockStyle.Top,Height=330,FlowDirection=FlowDirection.TopDown,WrapContents=false,Padding=new Padding(0,22,0,0),BackColor=Color.Transparent};side.Controls.Add(nav);
      foreach(var item in new[]{("⌂","Главная"),("◈","Модули"),("▦","Профили"),("⬇","Установка"),("⚙","Настройки")}){var b=Nav(item.Item1+"     "+item.Item2);b.Click+=(_,_)=>ShowPage(item.Item2);nav.Controls.Add(b);}
      var sideBottom=new Label{Text="ART VISUAL  •  DESKTOP\nBUILD 3.0  /  NEON UI",Dock=DockStyle.Bottom,Height=55,ForeColor=Color.FromArgb(90,115,145),Font=new Font("Segoe UI",8)};side.Controls.Add(sideBottom);
      var right=new Panel{Dock=DockStyle.Fill,Padding=new Padding(25,18,25,18),BackColor=bg};Controls.Add(right);
      top=new Panel{Dock=DockStyle.Top,Height=65,BackColor=panel};right.Controls.Add(top);
      top.Controls.Add(new Label{Text="CLIENT CONTROL CENTER",Left=18,Top=11,Width=300,Height=22,ForeColor=Accent,Font=new Font("Segoe UI",10,FontStyle.Bold)});
      top.Controls.Add(new Label{Text="Ваш игровой центр",Left=18,Top=34,Width=300,Height=20,ForeColor=muted});
      var openFolder=SmallButton("ОТКРЫТЬ .MINECRAFT");openFolder.SetBounds(700,15,160,34);openFolder.Anchor=AnchorStyles.Top|AnchorStyles.Right;openFolder.Click+=(_,_)=>OpenPath(cfg.GamePath);top.Controls.Add(openFolder);
      body=new Panel{Dock=DockStyle.Fill,Padding=new Padding(0,20,0,0),BackColor=bg,AutoScroll=true};right.Controls.Add(body);
      status=new Label{Dock=DockStyle.Bottom,Height=36,ForeColor=muted,TextAlign=ContentAlignment.MiddleLeft,Text="●  ART VISUAL готов к настройке"};right.Controls.Add(status);
      ShowPage("Главная");
    }
    void LoadSettings(){try{if(File.Exists(settingsFile))cfg=JsonSerializer.Deserialize<UserSettings>(File.ReadAllText(settingsFile))??new();}catch{}}
    void SaveSettings(){Directory.CreateDirectory(Path.GetDirectoryName(settingsFile)!);File.WriteAllText(settingsFile,JsonSerializer.Serialize(cfg,new JsonSerializerOptions{WriteIndented=true}));}
    Button Nav(string text)=>new(){Text=text,Width=190,Height=44,FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(16,28,46),ForeColor=Color.White,TextAlign=ContentAlignment.MiddleLeft,Padding=new Padding(14,0,0,0),Font=new Font("Segoe UI",10,FontStyle.Bold),Margin=new Padding(0,5,0,5),Cursor=Cursors.Hand};
    Button SmallButton(string text)=>new(){Text=text,FlatStyle=FlatStyle.Flat,BackColor=panel2,ForeColor=Color.White,Font=new Font("Segoe UI",8,FontStyle.Bold),Cursor=Cursors.Hand};
    Label Header(string t,string d){var l=new Label{Text=t+"\n"+d,AutoSize=false,Height=68,Dock=DockStyle.Top,ForeColor=Color.White,Font=new Font("Segoe UI",17,FontStyle.Bold)};return l;}
    Panel Card(int x,int y,int w,int h){var p=new Panel{Left=x,Top=y,Width=w,Height=h,BackColor=panel};p.Paint+=(_,e)=>{using var pen=new Pen(Color.FromArgb(35,57,82));e.Graphics.DrawRectangle(pen,0,0,p.Width-1,p.Height-1);};return p;}
    void ShowPage(string p){page=p;body.Controls.Clear();body.SuspendLayout();switch(p){case "Главная":Home();break;case "Модули":Modules();break;case "Профили":Profiles();break;case "Установка":InstallPage();break;case "Настройки":SettingsPage();break;}body.ResumeLayout();}
    void Home(){
      body.Controls.Add(Header("Добро пожаловать в ART VISUAL","Твой Minecraft. Твой стиль. Полный контроль."));
      var hero=Card(0,88,body.ClientSize.Width-28,185);hero.Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right;body.Controls.Add(hero);
      hero.Controls.Add(new Label{Text="ART\nVISUAL",Left=24,Top=20,Width=245,Height=110,ForeColor=Accent,Font=new Font("Segoe UI",34,FontStyle.Bold)});
      hero.Controls.Add(new Label{Text="NEON CYBER CLIENT  •  FABRIC EDITION\nЛёгкий клиент с настраиваемым HUD и игровыми модулями.",Left=275,Top=34,Width=470,Height=55,ForeColor=Color.FromArgb(195,210,230),Font=new Font("Segoe UI",11)});
      var go=SmallButton("ПЕРЕЙТИ К УСТАНОВКЕ  →");go.SetBounds(278,112,220,38);go.BackColor=Accent;go.Click+=(_,_)=>ShowPage("Установка");hero.Controls.Add(go);
      var c1=Card(0,290,210,112);var c2=Card(225,290,210,112);var c3=Card(450,290,210,112);foreach(var c in new[]{c1,c2,c3})body.Controls.Add(c);
      Stat(c1,"ВЕРСИИ","1.16.5  /  1.21.4");Stat(c2,"МЕНЮ В ИГРЕ","RIGHT SHIFT");Stat(c3,"ПАПКА ИГРЫ",Directory.Exists(cfg.GamePath)?"НАЙДЕНА":"НЕ НАЙДЕНА");
      var note=Card(0,420,body.ClientSize.Width-28,90);note.Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right;body.Controls.Add(note);note.Controls.Add(new Label{Text="БЫСТРЫЙ СТАРТ",Left=18,Top=14,ForeColor=Accent,Font=new Font("Segoe UI",10,FontStyle.Bold)});note.Controls.Add(new Label{Text="1. Выбери версию в разделе «Установка».   2. Установи файлы.   3. Открой TLauncher и запусти соответствующий профиль Fabric.",Left=18,Top=42,Width=body.ClientSize.Width-70,Height=34,ForeColor=muted});
    }
    void Stat(Panel p,string a,string b){p.Controls.Add(new Label{Text=a,Left=15,Top=18,Width=180,ForeColor=muted,Font=new Font("Segoe UI",8,FontStyle.Bold)});p.Controls.Add(new Label{Text=b,Left=15,Top=47,Width=185,ForeColor=Accent,Font=new Font("Segoe UI",13,FontStyle.Bold)});}
    void Modules(){body.Controls.Add(Header("Библиотека модулей","Включай только те элементы интерфейса, которые тебе нужны."));
      string[] names={"FPS Counter","Coordinates","Active Modules","Clean HUD","Neon Accent","Compact Status"};string[] desc={"Отображение кадров в секунду","Координаты игрока XYZ","Список активных компонентов","Минималистичный игровой HUD","Неоновая цветовая тема","Компактная информационная панель"};
      for(int i=0;i<names.Length;i++){int y=85+i*72;var card=Card(0,y,body.ClientSize.Width-28,60);card.Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right;body.Controls.Add(card);card.Controls.Add(new Label{Text=names[i],Left=16,Top=9,Width=230,ForeColor=Color.White,Font=new Font("Segoe UI",10,FontStyle.Bold)});card.Controls.Add(new Label{Text=desc[i],Left=16,Top=32,Width=430,ForeColor=muted});var state=new Label{Text=i<3?"В ИГРОВОМ МЕНЮ":"СКОРО",Left=card.Width-150,Top=20,Width=120,ForeColor=i<3?Accent:muted,TextAlign=ContentAlignment.MiddleRight};state.Anchor=AnchorStyles.Top|AnchorStyles.Right;card.Controls.Add(state);}
    }
    void Profiles(){body.Controls.Add(Header("Игровые профили","Проверь установленные версии Minecraft и папки профилей."));
      var card=Card(0,90,body.ClientSize.Width-28,230);card.Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right;body.Controls.Add(card);var found=Directory.Exists(Path.Combine(cfg.GamePath,"versions"))?Directory.GetDirectories(Path.Combine(cfg.GamePath,"versions")).Select(Path.GetFileName).ToArray():Array.Empty<string>();card.Controls.Add(new Label{Text="НАЙДЕННЫЕ ПРОФИЛИ",Left=20,Top=18,ForeColor=Accent,Font=new Font("Segoe UI",10,FontStyle.Bold)});card.Controls.Add(new Label{Text=found.Length==0?"Папка versions пуста или ещё не создана.\nОткрой TLauncher и установи нужную версию Minecraft.":string.Join("\n",found.Take(12)),Left=20,Top=52,Width=500,Height=155,ForeColor=Color.White,Font=new Font("Segoe UI",10)});var refresh=SmallButton("ОБНОВИТЬ СПИСОК");refresh.SetBounds(20,185,170,30);refresh.Click+=(_,_)=>ShowPage("Профили");card.Controls.Add(refresh);
    }
    void InstallPage(){body.Controls.Add(Header("Установка клиента","Выбери версию Minecraft и каталог игры."));
      var card=Card(0,90,body.ClientSize.Width-28,230);card.Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right;body.Controls.Add(card);
      card.Controls.Add(new Label{Text="ВЕРСИЯ MINECRAFT",Left=20,Top=20,ForeColor=muted});version=new ComboBox{Left=20,Top=48,Width=240,DropDownStyle=ComboBoxStyle.DropDownList,BackColor=panel2,ForeColor=Color.White,FlatStyle=FlatStyle.Flat};version.Items.AddRange(new object[]{"1.21.4","1.16.5"});version.SelectedItem=cfg.Version; if(version.SelectedIndex<0)version.SelectedIndex=0;card.Controls.Add(version);
      card.Controls.Add(new Label{Text="ПАПКА MINECRAFT",Left=20,Top=95,ForeColor=muted});gamePath=new TextBox{Left=20,Top=122,Width=body.ClientSize.Width-220,Text=cfg.GamePath,BackColor=panel2,ForeColor=Color.White,BorderStyle=BorderStyle.FixedSingle,Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right};card.Controls.Add(gamePath);
      var browse=SmallButton("ОБЗОР");browse.SetBounds(card.Width-170,120,125,30);browse.Anchor=AnchorStyles.Top|AnchorStyles.Right;browse.Click+=(_,_)=>{using var d=new FolderBrowserDialog{SelectedPath=gamePath.Text,Description="Выбери папку .minecraft"};if(d.ShowDialog()==DialogResult.OK)gamePath.Text=d.SelectedPath;};card.Controls.Add(browse);
      var install=SmallButton("УСТАНОВИТЬ ART VISUAL");install.SetBounds(20,170,240,38);install.BackColor=Accent;install.Click+=(_,_)=>DoInstall();card.Controls.Add(install);
      card.Controls.Add(new Label{Text="Установка не запускает неизвестные ссылки minecraft://. После установки открой TLauncher и выбери профиль Fabric.",Left=280,Top=177,Width=card.Width-310,Height=45,ForeColor=muted});
    }
    void SettingsPage(){body.Controls.Add(Header("Настройки приложения","Настрой внешний вид и расположение Minecraft."));
      var card=Card(0,90,body.ClientSize.Width-28,210);card.Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right;body.Controls.Add(card);card.Controls.Add(new Label{Text="АКЦЕНТНЫЙ ЦВЕТ",Left=20,Top=22,ForeColor=muted});int x=20;foreach(string c in new[]{"CYAN","PINK","LIME"}){var b=SmallButton(c);b.SetBounds(x,55,110,34);b.Click+=(_,_)=>{cfg.Accent=c;SaveSettings();ShowPage("Настройки");};card.Controls.Add(b);x+=125;}var reset=SmallButton("ОТКРЫТЬ ПАПКУ НАСТРОЕК");reset.SetBounds(20,115,230,34);reset.Click+=(_,_)=>OpenPath(Path.GetDirectoryName(settingsFile)!);card.Controls.Add(reset);
    }
    void DoInstall(){try{cfg.Version=version.SelectedItem?.ToString()??"1.21.4";cfg.GamePath=gamePath.Text.Trim();if(!Directory.Exists(cfg.GamePath))throw new DirectoryNotFoundException("Папка Minecraft не найдена. Укажи существующую папку .minecraft.");SaveSettings();string v=cfg.Version;Directory.CreateDirectory(ModsPath);string mod=Path.Combine(ModsPath,$"art-visual-{v}.jar"),api=Path.Combine(ModsPath,$"fabric-api-{v}.jar");Extract($"ArtVisualLauncher.art-visual-{v}.jar",mod);Extract($"ArtVisualLauncher.fabric-api-{v}.jar",api);status.Text=$"УСТАНОВЛЕНО • Minecraft {v} • Теперь запусти Fabric {v} в TLauncher";MessageBox.Show(status.Text,"ART VISUAL",MessageBoxButtons.OK,MessageBoxIcon.Information);}catch(Exception ex){MessageBox.Show(ex.Message,"ART VISUAL — установка",MessageBoxButtons.OK,MessageBoxIcon.Warning);}}
    static void Extract(string resource,string destination){using Stream s=Assembly.GetExecutingAssembly().GetManifestResourceStream(resource)??throw new InvalidOperationException("В сборке отсутствует файл: "+resource);using var d=File.Create(destination);s.CopyTo(d);}
    void OpenPath(string p){try{if(Directory.Exists(p))Process.Start(new ProcessStartInfo("explorer.exe",p){UseShellExecute=true});else MessageBox.Show("Папка не найдена: "+p);}catch(Exception e){MessageBox.Show(e.Message);}}
}
