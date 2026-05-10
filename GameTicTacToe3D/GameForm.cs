namespace GameTicTacToe3D;

public partial class GameForm : Form
{
    private readonly GameMode _mode;
    private readonly Button[,,] _buttons;
    private readonly MiniMax _miniMax =  new MiniMax(4);
    
    private Game _game;
    private GameRenderer _renderer;
    
    public GameForm(GameMode gameMode)
    {
        _mode = gameMode;
        InitializeComponent();
        _buttons = new Button[3, 3, 3];

        var allButtons = new Button[]
        {
            button1, button2, button3,
            button4, button5, button6,
            button7, button8, button9,
            button10, button11, button12,
            button13, button14, button15,
            button16, button17, button18,
            button19, button20, button21,
            button22, button23, button24,
            button25, button26, button27
        };

        foreach (var button in allButtons)
        {
            var (x, y, z) = ParsePosition((string)button.Tag!);
            _buttons[x, y, z] = button;
        }
        
        _renderer = new GameRenderer(pictureBox1);
        NewGame();
    }

    private void WriteLog(byte winner)
    {
        string log = "Початок гри\n";
        for (int i = 0; i < _moves.Count; i++)
        {
            var move = _moves[i];
            log += $"- Хід {(i % 2 == 0 ? "Х" : "0")}: [{move.x}, {move.y}, {move.z}]\n";
        }

        switch (winner)
        {
            case Game.Cross:
                log += "- Перемога хрестиків\n\n";
                break;
            case Game.Zero:
                log += "- Перемога нуликів\n\n";
                break;
            default:
                log += "- Нічия\n\n";
                break;
        }
        
        File.AppendAllText(@"logs.txt", log);
    }
    
    private void UpdateUi()
    {
        var winner = _game.WillWin();
        bool buttonsEnabled = IsPlayersMove() && winner == Game.None;
        for (int x = 0; x < 3; x++)
        {
            for (int y = 0; y < 3; y++)
            {
                for (int z = 0; z < 3; z++)
                {
                    switch (_game.Field[x, y, z])
                    {
                        case Game.Cross:
                            _buttons[x, y, z].Text = "X";
                            _buttons[x, y, z].BackColor = Color.Salmon;
                            break;
                        case Game.Zero:
                            _buttons[x, y, z].Text = "0";
                            _buttons[x, y, z].BackColor = Color.LightSkyBlue;
                            break;
                        default:
                            _buttons[x, y, z].Text = "-";
                            _buttons[x, y, z].BackColor = SystemColors.Control;
                            break;
                    }
                    _buttons[x, y, z].Enabled = buttonsEnabled && _game.Field[x, y, z] == Game.None;
                }
            }
        }
        
        _renderer.Redraw();
        
        if (winner != Game.None)
        {
            label1.Text = winner == Game.Zero ? "-- Перемога нуликів --" : "-- Перемога хрестиків --";
            WriteLog(winner);
        }
        else if (_game.GetAvailableMoves().Count <= 0)
        {
            label1.ForeColor = Color.Black;
            label1.Text = "-- Нічия --";
            WriteLog(Game.None);
        }
        else
        {
            label1.ForeColor = _isZero ? Color.LightSkyBlue : Color.Salmon;
            label1.Text = _isZero ? "Хід нуликів" : "Хід хрестиків";
        }
    }

    private (int x, int y, int z) ParsePosition(string position)
    {
        string[] pos = position.Split(',');
        return (int.Parse(pos[0]), int.Parse(pos[1]), int.Parse(pos[2]));
    }

    private void button28_Click(object sender, EventArgs e)
    {
        NewGame();
    }

    private void button29_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void UpdateRotation()
    {
        _renderer.SetRotation(trackBar1.Value);
        label2.Text = $@"{trackBar1.Value}°";
    }

    private void trackBar1_Scroll(object sender, EventArgs e)
    {
        UpdateRotation();
    }

    private void button30_Click(object sender, EventArgs e)
    {
        ResetRotation();
    }

    private void ResetRotation()
    {
        trackBar1.Value = 0;
        UpdateRotation();
    }

    private bool _isZero;
    private readonly List<(int x, int y, int z)> _moves = new List<(int x, int y, int z)>();
    
    private void HandleMoveClick(object sender, EventArgs e)
    {
        Button button = (Button)sender;
        var (x, y, z) = ParsePosition((string)button.Tag!);
        MakePlayerMove(x, y, z);
    }

    private void MakeMove(int x, int y, int z)
    {
        _game.Move(_isZero ? Game.Zero : Game.Cross, x, y, z);
        _isZero = !_isZero;
        _moves.Add((x, y, z));
        UpdateUi();
    }
    
    private void MakePlayerMove(int x, int y, int z)
    {
        if (!IsPlayersMove())
        {
            return;
        }

        MakeMove(x, y, z);
        CheckComputerMove();
    }

    private bool IsPlayersMove()
    {
        switch (_mode)
        {
            case GameMode.PlayerVsPlayer:
                return true;
            case GameMode.PlayerVsComputer:
                return !_isZero;
            case GameMode.ComputerVsPlayer:
                return _isZero;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    private void CheckComputerMove()
    {
        if (IsPlayersMove() || _game.WillWin() != Game.None || _game.GetAvailableMoves().Count <= 0)
        {
            return;
        }

        Refresh();
        var bestMove = _miniMax.GetBestMove(_game, _isZero); 
        
        MakeMove(bestMove.x, bestMove.y, bestMove.z);
    }
    
    private void NewGame()
    {
        _game = new Game();
        _renderer.Game = _game;
        _isZero = false;
        _moves.Clear();
        UpdateUi();
        ResetRotation();
        
        if (_mode == GameMode.ComputerVsPlayer)
        {
            Random random = new Random();
            MakeMove(random.Next(0, 3), random.Next(0, 3), random.Next(0, 3));
        }
        else
        {
            CheckComputerMove();
        }
    }
}