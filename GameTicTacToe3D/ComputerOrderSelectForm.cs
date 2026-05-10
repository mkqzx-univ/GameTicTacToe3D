namespace GameTicTacToe3D;

public partial class ComputerOrderSelectForm : Form
{
    public GameMode SelectedMode { get; private set; }
    
    public ComputerOrderSelectForm()
    {
        InitializeComponent();
    }
    
    private void button1_Click(object sender, EventArgs e)
    {
        SelectedMode = GameMode.PlayerVsComputer;
        DialogResult = DialogResult.OK;
    }

    private void button2_Click(object sender, EventArgs e)
    {
        SelectedMode = GameMode.ComputerVsPlayer;
        DialogResult = DialogResult.OK;
    }

    private void button3_Click(object sender, EventArgs e)
    {
        Close();
    }
}
