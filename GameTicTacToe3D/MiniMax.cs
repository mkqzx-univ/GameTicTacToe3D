namespace GameTicTacToe3D;

public class MiniMax
{
    private const int WinPoints = 10000000;
    private const int DepthPenalty = 1000;
    private readonly int _maxDepth;

    public MiniMax(int maxDepth)
    {
        _maxDepth = maxDepth;
    }
    
    public (int x, int y, int z, int score) GetBestMove(Game game, bool isZero)
    {
        return AlphaBeta(game, _maxDepth, int.MinValue, int.MaxValue, isZero);
    }

    private (int x, int y, int z, int score) AlphaBeta(Game game, int depth, int alpha, int beta, bool isZero)
    {
        byte winner = game.WillWin();
        
        if (winner == Game.Zero)
        {
            return (-1, -1, -1, -(WinPoints + depth * DepthPenalty) + EvaluateBoard(game));
        }
        if (winner == Game.Cross)
        {
            return (-1, -1, -1, (WinPoints + depth * DepthPenalty) + EvaluateBoard(game));
        }

        var moves = game.GetAvailableMoves();
        if (depth == 0 || moves.Count == 0)
        {
            return (-1, -1, -1, EvaluateBoard(game));
        }

        int bestX = -1;
        int bestY = -1;
        int bestZ = -1;

        if (!isZero)
        {
            int maxEval = int.MinValue;
            foreach (var (x, y, z) in moves)
            {
                game.Move(Game.Cross, x, y, z);
                var eval = AlphaBeta(game, depth - 1, alpha, beta, true).score;
                game.UndoMove(x, y, z);

                if (eval > maxEval)
                {
                    maxEval = eval;
                    bestX = x;
                    bestY = y;
                    bestZ = z;
                }
                alpha = Math.Max(alpha, eval);
                if (beta <= alpha)
                {
                    break;
                }
            }
            return (bestX, bestY, bestZ, maxEval);
        }
        else 
        {
            int minEval = int.MaxValue;
            foreach (var (x, y, z) in moves)
            {
                game.Move(Game.Zero, x, y, z);
                var eval = AlphaBeta(game, depth - 1, alpha, beta, false).score;
                game.UndoMove(x, y, z);

                if (eval < minEval)
                {
                    minEval = eval;
                    bestX = x;
                    bestY = y;
                    bestZ = z;
                }
                beta = Math.Min(beta, eval);
                if (beta <= alpha)
                {
                    break; 
                }
            }
            
            return (bestX, bestY, bestZ, minEval);
        }
    }
    
    private int EvaluateBoard(Game game)
    {
        int score = 0;
        var f = game.Field;
        
        score += EvaluateLine(f[0, 0, 0], f[1, 1, 1], f[2, 2, 2]);
        score += EvaluateLine(f[0, 0, 2], f[1, 1, 1], f[2, 2, 0]);
        score += EvaluateLine(f[0, 2, 2], f[1, 1, 1], f[2, 0, 0]);
        score += EvaluateLine(f[0, 2, 0], f[1, 1, 1], f[2, 0, 2]);

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                score += EvaluateLine(f[i, j, 0], f[i, j, 1], f[i, j, 2]); 
                score += EvaluateLine(f[i, 0, j], f[i, 1, j], f[i, 2, j]); 
                score += EvaluateLine(f[0, i, j], f[1, i, j], f[2, i, j]); 
            }
            
            score += EvaluateLine(f[0, 0, i], f[1, 1, i], f[2, 2, i]);
            score += EvaluateLine(f[2, 0, i], f[1, 1, i], f[0, 2, i]);
            score += EvaluateLine(f[i, 0, 0], f[i, 1, 1], f[i, 2, 2]);
            score += EvaluateLine(f[i, 0, 2], f[i, 1, 1], f[i, 2, 0]);
            score += EvaluateLine(f[0, i, 0], f[1, i, 1], f[2, i, 2]);
            score += EvaluateLine(f[0, i, 2], f[1, i, 1], f[2, i, 0]);
        }

        return score;
    }
    
    private int EvaluateLine(byte c1, byte c2, byte c3)
    {
        int crosses = 0;
        int zeros = 0;

        if (c1 == Game.Cross)
        {
            crosses++;
        }
        if (c2 == Game.Cross) 
        {
            crosses++;
        }
        if (c3 == Game.Cross)
        {
            crosses++;
        }
        
        if (c1 == Game.Zero) 
        {
            zeros++;
        }
        if (c2 == Game.Zero) 
        {
            zeros++;
        }
        if (c3 == Game.Zero) 
        {
            zeros++;
        }
        
        if (crosses > 0 && zeros > 0)
        {
            return 0; 
        }
        
        if (crosses == 2)
        {
            return 10; 
        }
        if (crosses == 1)
        {
            return 1; 
        }
        
        if (zeros == 2)
        {
            return -10; 
        }
        if (zeros == 1)
        {
            return -1; 
        }
        
        return 0;
    }
}
