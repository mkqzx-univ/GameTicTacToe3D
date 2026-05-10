namespace GameTicTacToe3D;

public class Game
{
    public const byte None = 0;
    public const byte Cross = 1;
    public const byte Zero = 2;
    public readonly byte[,,] Field = new byte[3, 3, 3];
    

    public void Move(byte player, int x, int y, int z)
    {
        Field[x, y, z] = player;
    }
    
    public void UndoMove(int x, int y, int z)
    {
        Field[x, y, z] = None;
    }

    public List<(int x, int y, int z)> GetAvailableMoves()
    {
        var result = new List<(int x, int y, int z)>();
        for (int x = 0; x < 3; x++)
        {
            for (int y = 0; y < 3; y++)
            {
                for (int z = 0; z < 3; z++)
                {
                    if (Field[x, y, z] == None)
                    {
                        result.Add((x, y, z));
                    }
                }
            }
        }

        return result;
    }
    
    public byte WillWin()
    {
        if (Field[0, 0, 0] == Field[1, 1, 1] && Field[1, 1, 1] == Field[2, 2, 2] && Field[1, 1, 1] != None)
        {
            return Field[1, 1, 1];
        }
            
        if (Field[0, 0, 2] == Field[1, 1, 1] && Field[1, 1, 1] == Field[2, 2, 0] && Field[1, 1, 1] != None)
        {
            return Field[1, 1, 1];
        }
            
        if (Field[0, 2, 2] == Field[1, 1, 1] && Field[1, 1, 1] == Field[2, 0, 0] && Field[1, 1, 1] != None)
        {
            return Field[1, 1, 1];
        }
            
        if (Field[0, 2, 0] == Field[1, 1, 1] && Field[1, 1, 1] == Field[2, 0, 2] && Field[1, 1, 1] != None)
        {
            return Field[1, 1, 1];
        }
        
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                if (Field[i, j, 0] == Field[i, j, 1] && Field[i, j, 1] == Field[i, j, 2] && Field[i, j, 0] != None)
                {
                    return Field[i, j, 0];
                }

                if (Field[i, 0, j] == Field[i, 1, j] && Field[i, 1, j] == Field[i, 2, j] && Field[i, 0, j] != None)
                {
                    return Field[i, 0, j];
                }
                
                if (Field[0, i, j] == Field[1, i, j] && Field[1, i, j] == Field[2, i, j] && Field[0, i, j] != None)
                {
                    return Field[0, i, j];
                }
            }
            
            if (Field[i, 0, 0] == Field[i, 1, 1] && Field[i, 1, 1] == Field[i, 2, 2] && Field[i, 0, 0] != None)
            {
                return Field[i, 0, 0];
            }
            
            if (Field[i, 0, 2] == Field[i, 1, 1] && Field[i, 1, 1] == Field[i, 2, 0] && Field[i, 0, 2] != None)
            {
                return Field[i, 0, 2];
            }
            
            if (Field[0, i, 0] == Field[1, i, 1] && Field[1, i, 1] == Field[2, i, 2] && Field[0, i, 0] != None)
            {
                return Field[0, i, 0];
            }
            
            if (Field[0, i, 2] == Field[1, i, 1] && Field[1, i, 1] == Field[2, i, 0] && Field[0, i, 2] != None)
            {
                return Field[0, i, 2];
            }
            
            if (Field[0, 0, i] == Field[1, 1, i] && Field[1, 1, i] == Field[2, 2, i] && Field[0, 0, i] != None)
            {
                return Field[0, 0, i];
            }
            
            if (Field[2, 0, i] == Field[1, 1, i] && Field[1, 1, i] == Field[0, 2, i] && Field[2, 0, i] != None)
            {
                return Field[2, 0, i];
            }
        }

        return None;
    }
}