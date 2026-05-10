using System.Diagnostics;

namespace GameTicTacToe3D;

public partial class MainMenuForm : Form
{
    public GameMode SelectedMode { get; private set; }
    
    public MainMenuForm()
    {
        InitializeComponent();
    }

    private void button1_Click(object sender, EventArgs e)
    {
        SelectedMode = GameMode.PlayerVsPlayer;
        DialogResult = DialogResult.OK;
    }

    private void button2_Click(object sender, EventArgs e)
    {
        using (var computerOrderSelectForm = new ComputerOrderSelectForm())
        {
            if (computerOrderSelectForm.ShowDialog() == DialogResult.OK)
            {
                SelectedMode = computerOrderSelectForm.SelectedMode;
                DialogResult = DialogResult.OK;
            }
        }
    }

    private void button3_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void button4_Click(object sender, EventArgs e)
    {
        Process.Start("notepad.exe", "logs.txt");
    }
}