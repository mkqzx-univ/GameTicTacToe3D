namespace GameTicTacToe3D;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        MainMenuForm mainMenuForm = new MainMenuForm();
        while (true)
        {
            if (mainMenuForm.ShowDialog() != DialogResult.OK)
            {
                break;
            }

            using (GameForm gameForm = new GameForm(mainMenuForm.SelectedMode))
            {
                Application.Run(gameForm);
            }
        }
    }
}