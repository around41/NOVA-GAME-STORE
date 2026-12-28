using System.Diagnostics;
using System.Reflection;

namespace ArtVisualLauncher;

internal static class Program
{
    [STAThread] static void Main(){ApplicationConfiguration.Initialize();Application.Run(new MainForm());}
}
internal sealed class MainForm : Form
{
    private readonly ComboBox version = new() { DropDownStyle=ComboBoxStyle.DropDownList, Width=260 };
    private readonly Label status = new() { AutoSize=false, Height=42, Dock=DockStyle.Bottom, TextAlign=ContentAlignment.MiddleCenter, ForeColor=Color.FromArgb(180,220,240), Text="Выбери версию Minecraft из TLauncher." };
    private static string GameDir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),".minecraft");
    private string ModsPath => Path.Combine(GameDir,"mods");
    public MainForm(){
        Text="ART VISUAL";Width=450;Height=300;StartPosition=FormStartPosition.CenterScreen;BackColor=Color.FromArgb(8,15,28);ForeColor=Color.White;
        Controls.Add(new Label{Text="ART VISUAL",Dock=DockStyle.Top,Height=70,TextAlign=ContentAlignment.MiddleCenter,Font=new Font("Segoe UI",22,FontStyle.Bold),ForeColor=Color.FromArgb(85,217,255)});
        version.Items.AddRange(new object[]{"Minecraft 1.16.5","Minecraft 1.21.4"});version.SelectedIndex=1;version.Left=85;version.Top=85;version.Anchor=AnchorStyles.Top;Controls.Add(version);
        Controls.Add(MakeButton("УСТАНОВИТЬ ДЛЯ ВЫБРАННОЙ ВЕРСИИ",125,Install));
        Controls.Add(MakeButton("ОТКРЫТЬ ПАПКУ MODS",170,OpenMods));
        Controls.Add(status);
    }
    private Button MakeButton(string text,int top,Action action){var b=new Button{Text=text,Width=320,Height=34,Left=55,Top=top,FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(18,38,58),ForeColor=Color.White};b.FlatAppearance.BorderColor=Color.FromArgb(85,217,255);b.Click+=(_,_)=>action();return b;}
    private void Install(){
        try{
            Directory.CreateDirectory(ModsPath);
            foreach(var f in Directory.GetFiles(ModsPath,"art-visual-*.jar"))File.Delete(f);
            foreach(var f in Directory.GetFiles(ModsPath,"fabric-api-*.jar"))File.Delete(f);
            bool old=version.SelectedIndex==0;string v=old?"1.16.5":"1.21.4";
            Extract($"ArtVisualLauncher.art-visual-{v}.jar",Path.Combine(ModsPath,$"art-visual-{v}.jar"));
            Extract($"ArtVisualLauncher.fabric-api-{v}.jar",Path.Combine(ModsPath,$"fabric-api-{v}.jar"));
            status.Text=$"Установлено для Minecraft {v}. Запусти эту версию с Fabric в TLauncher.";
            MessageBox.Show(status.Text,"ART VISUAL",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }catch(Exception ex){MessageBox.Show(ex.Message,"Ошибка",MessageBoxButtons.OK,MessageBoxIcon.Error);}
    }
    private static void Extract(string resource,string destination){using Stream s=Assembly.GetExecutingAssembly().GetManifestResourceStream(resource)??throw new InvalidOperationException("В установщике отсутствует "+resource);using var d=File.Create(destination);s.CopyTo(d);}
    private void OpenMods(){Directory.CreateDirectory(ModsPath);Process.Start(new ProcessStartInfo("explorer.exe",ModsPath){UseShellExecute=true});}
}
