using System.Runtime.InteropServices;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RobloxExecutor;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}

internal sealed class MainForm : Form
{
    private readonly TabControl tabs = new();
    private readonly RichTextBox console = new();
    private readonly Label status = new();
    private readonly Button executeButton = new();
    private IntPtr runtimeHandle = IntPtr.Zero;
    private bool running;

    private RichTextBox CurrentEditor =>
        tabs.SelectedTab?.Controls.OfType<RichTextBox>().FirstOrDefault()
        ?? throw new InvalidOperationException("No script tab is open.");

    public MainForm()
    {
        Text = "RobloxExecutor | Luau Workbench";
        MinimumSize = new Size(850, 580);
        Size = new Size(1120, 760);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(17, 19, 26);
        ForeColor = Color.Gainsboro;
        Font = new Font("Segoe UI", 9F);
        BuildLayout();
        AddTab("Script 1", "-- Standalone Luau workbench\n-- This is not connected to the Roblox client.\n\nprint(\"Hello from Luau!\")\n");
        try
        {
            var result = NativeLuau.Luau_Create(out runtimeHandle);
            if (result != 0 || runtimeHandle == IntPtr.Zero)
                throw new InvalidOperationException($"LuauModule.dll initialization failed ({result}).");
            SetStatus("Standalone Luau ready");
        }
        catch (Exception ex)
        {
            SetStatus("Runtime unavailable");
            AppendConsole("Runtime initialization error: " + ex.Message);
        }
    }

    private void BuildLayout()
    {
        var top = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.FromArgb(24, 27, 37), Padding = new Padding(12, 9, 12, 8) };
        var brand = new Label { Text = "ROBLOXEXECUTOR", AutoSize = true, Font = new Font("Segoe UI Semibold", 13F), ForeColor = Color.White, Location = new Point(14, 15) };
        top.Controls.Add(brand);

        var newButton = MakeButton("New", 205, 10, 76);
        var openButton = MakeButton("Open", 288, 10, 76);
        var saveButton = MakeButton("Save", 371, 10, 76);
        executeButton.Text = "▶  Execute";
        executeButton.Location = new Point(462, 9);
        executeButton.Size = new Size(112, 36);
        StyleButton(executeButton, Color.FromArgb(104, 85, 220));
        var clearButton = MakeButton("Clear", 582, 10, 76);
        newButton.Click += (_, _) => AddTab($"Script {tabs.TabCount + 1}", "-- New Luau script\n");
        openButton.Click += (_, _) => OpenScript();
        saveButton.Click += (_, _) => SaveScript();
        executeButton.Click += async (_, _) => await ExecuteScriptAsync();
        clearButton.Click += (_, _) => CurrentEditor.Clear();
        top.Controls.AddRange(new Control[] { newButton, openButton, saveButton, executeButton, clearButton });

        tabs.Dock = DockStyle.Fill;
        tabs.Padding = new Point(14, 5);
        tabs.BackColor = Color.FromArgb(17, 19, 26);

        var lower = new Panel { Dock = DockStyle.Bottom, Height = 205, BackColor = Color.FromArgb(21, 24, 33), Padding = new Padding(12, 8, 12, 8) };
        var consoleHeader = new Label { Text = "OUTPUT CONSOLE", Dock = DockStyle.Top, Height = 24, ForeColor = Color.FromArgb(165, 170, 190), Font = new Font("Segoe UI Semibold", 8.5F) };
        console.Dock = DockStyle.Fill;
        console.ReadOnly = true;
        console.BackColor = Color.FromArgb(13, 15, 21);
        console.ForeColor = Color.FromArgb(195, 220, 195);
        console.BorderStyle = BorderStyle.None;
        console.Font = new Font("Consolas", 9.5F);
        console.WordWrap = false;
        lower.Controls.Add(console);
        lower.Controls.Add(consoleHeader);

        var bottom = new StatusStrip { BackColor = Color.FromArgb(24, 27, 37), SizingGrip = false };
        status.Text = "Ready";
        status.ForeColor = Color.Gainsboro;
        bottom.Items.Add(new ToolStripControlHost(status) { Margin = new Padding(8, 2, 0, 2) });

        Controls.Add(tabs);
        Controls.Add(lower);
        Controls.Add(bottom);
        Controls.Add(top);
    }

    private Button MakeButton(string text, int x, int y, int width)
    {
        var button = new Button { Text = text, Location = new Point(x, y), Size = new Size(width, 36) };
        StyleButton(button, Color.FromArgb(43, 48, 63));
        return button;
    }

    private static void StyleButton(Button button, Color color)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.BackColor = color;
        button.ForeColor = Color.White;
        button.Font = new Font("Segoe UI Semibold", 9F);
        button.Cursor = Cursors.Hand;
    }

    private void AddTab(string title, string contents)
    {
        var page = new TabPage(title) { BackColor = Color.FromArgb(17, 19, 26), ForeColor = Color.Gainsboro };
        var editor = new RichTextBox
        {
            Dock = DockStyle.Fill,
            AcceptsTab = true,
            BackColor = Color.FromArgb(13, 15, 21),
            ForeColor = Color.FromArgb(225, 228, 238),
            BorderStyle = BorderStyle.None,
            Font = new Font("Consolas", 11F),
            WordWrap = false,
            DetectUrls = false,
            Text = contents,
            HideSelection = false
        };
        page.Controls.Add(editor);
        tabs.TabPages.Add(page);
        tabs.SelectedTab = page;
        editor.Focus();
    }

    private void OpenScript()
    {
        using var dialog = new OpenFileDialog { Filter = "Luau/Lua files (*.luau;*.lua)|*.luau;*.lua|Text files (*.txt)|*.txt|All files (*.*)|*.*" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            AddTab(Path.GetFileName(dialog.FileName), File.ReadAllText(dialog.FileName));
            AppendConsole($"Opened {dialog.FileName}");
        }
        catch (Exception ex) { AppendConsole("Open error: " + ex.Message); }
    }

    private void SaveScript()
    {
        using var dialog = new SaveFileDialog { Filter = "Luau files (*.luau)|*.luau|Lua files (*.lua)|*.lua|Text files (*.txt)|*.txt", DefaultExt = "luau", FileName = tabs.SelectedTab?.Text ?? "script.luau" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            File.WriteAllText(dialog.FileName, CurrentEditor.Text, new UTF8Encoding(false));
            if (tabs.SelectedTab != null) tabs.SelectedTab.Text = Path.GetFileName(dialog.FileName);
            AppendConsole($"Saved {dialog.FileName}");
        }
        catch (Exception ex) { AppendConsole("Save error: " + ex.Message); }
    }

    private Task ExecuteScriptAsync()
    {
        if (running) return Task.CompletedTask;
        if (runtimeHandle == IntPtr.Zero)
        {
            AppendConsole("LuauModule.dll is unavailable. Build the native DLL and place it next to RobloxExecutor.exe.");
            SetStatus("Runtime missing");
            return Task.CompletedTask;
        }

        running = true;
        executeButton.Enabled = false;
        try
        {
            SetStatus("Running Luau...");
            AppendConsole("> Running standalone Luau script");
            byte[] source = Encoding.UTF8.GetBytes(CurrentEditor.Text);
            byte[] error = new byte[8192];
            int result = NativeLuau.Luau_Execute(runtimeHandle, source, (UIntPtr)source.Length, error, (UIntPtr)error.Length);
            string diagnostic = Encoding.UTF8.GetString(error).TrimEnd('\0');
            if (result == 0)
            {
                AppendConsole("> Finished");
                SetStatus("Finished");
            }
            else
            {
                AppendConsole("[Luau] " + (string.IsNullOrWhiteSpace(diagnostic) ? $"Execution failed ({result})" : diagnostic));
                SetStatus($"Finished with errors ({result})");
            }
        }
        catch (Exception ex)
        {
            AppendConsole("Execution error: " + ex.Message);
            SetStatus("Execution failed");
        }
        finally
        {
            running = false;
            executeButton.Enabled = true;
        }
        return Task.CompletedTask;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        if (runtimeHandle != IntPtr.Zero)
        {
            NativeLuau.Luau_Destroy(runtimeHandle);
            runtimeHandle = IntPtr.Zero;
        }
        base.OnFormClosed(e);
    }

    private void AppendConsole(string line)
    {
        if (console.InvokeRequired)
        {
            console.BeginInvoke(new Action(() => AppendConsole(line)));
            return;
        }
        console.AppendText(line + Environment.NewLine);
        console.SelectionStart = console.TextLength;
        console.ScrollToCaret();
    }

    private void SetStatus(string value) => status.Text = value;
}


internal static class NativeLuau
{
    [DllImport("LuauModule.dll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    internal static extern int Luau_Create(out IntPtr runtime);

    [DllImport("LuauModule.dll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    internal static extern int Luau_Execute(IntPtr runtime, byte[] source, UIntPtr sourceLength, byte[] errorBuffer, UIntPtr errorCapacity);

    [DllImport("LuauModule.dll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    internal static extern void Luau_Destroy(IntPtr runtime);
}
