using System.Diagnostics;
using System.Reflection;

namespace ArtVisualLauncher;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}

internal sealed class MainForm : Form
{
    private readonly Label status = new()
    {
        AutoSize = false,
        Height = 48,
        Dock = DockStyle.Top,
        TextAlign = ContentAlignment.MiddleCenter,
        ForeColor = Color.FromArgb(180, 220, 240),
        Text = "Визуальный клиент для Minecraft Java 1.21.1"
    };

    public MainForm()
    {
        Text = "ART VISUAL — Setup";
        Width = 440;
        Height = 310;
        MinimumSize = new Size(440, 310);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(8, 15, 28);
        ForeColor = Color.White;

        var title = new Label
        {
            Text = "ART VISUAL",
            Dock = DockStyle.Top,
            Height = 70,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            ForeColor = Color.FromArgb(85, 217, 255)
        };
        Controls.Add(status);
        Controls.Add(title);
        Controls.Add(MakeButton("УСТАНОВИТЬ МОДЫ", 128, InstallMods));
        Controls.Add(MakeButton("ОТКРЫТЬ ПАПКУ MODS", 174, OpenMods));
        Controls.Add(MakeButton("ЗАПУСТИТЬ MINECRAFT", 220, LaunchMinecraft));
    }

    private Button MakeButton(string caption, int top, Action action)
    {
        var button = new Button
        {
            Text = caption,
            Width = 260,
            Height = 34,
            Left = (ClientSize.Width - 260) / 2,
            Top = top,
            Anchor = AnchorStyles.Top,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(18, 38, 58),
            ForeColor = Color.White
        };
        button.FlatAppearance.BorderColor = Color.FromArgb(85, 217, 255);
        button.Click += (_, _) => action();
        return button;
    }

    private static string ModsPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        ".minecraft", "mods");

    private void InstallMods()
    {
        try
        {
            Directory.CreateDirectory(ModsPath);
            Extract("ArtVisualLauncher.art-visual.jar", Path.Combine(ModsPath, "art-visual-1.0.0.jar"));
            Extract("ArtVisualLauncher.fabric-api.jar", Path.Combine(ModsPath, "fabric-api.jar"));
            status.Text = "Готово! Моды установлены. Нужен профиль Fabric 1.21.1.";
            MessageBox.Show("ART VISUAL и Fabric API установлены в папку mods.\nТеперь выбери профиль Fabric 1.21.1 в Minecraft Launcher.",
                "ART VISUAL", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            status.Text = "Не удалось установить файлы.";
            MessageBox.Show(ex.Message, "Ошибка установки", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static void Extract(string resourceName, string destination)
    {
        using Stream source = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException("В установщике отсутствует файл: " + resourceName);
        using var target = File.Create(destination);
        source.CopyTo(target);
    }

    private void OpenMods()
    {
        Directory.CreateDirectory(ModsPath);
        Process.Start(new ProcessStartInfo("explorer.exe", ModsPath) { UseShellExecute = true });
    }

    private void LaunchMinecraft()
    {
        try
        {
            Process.Start(new ProcessStartInfo("minecraft://") { UseShellExecute = true });
        }
        catch
        {
            MessageBox.Show("Не найден Minecraft Launcher. Установи официальный Launcher и профиль Fabric 1.21.1.",
                "ART VISUAL", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
