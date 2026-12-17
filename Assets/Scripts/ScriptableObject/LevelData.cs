using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Level", menuName = "CarLevels")]
public class LevelData : ScriptableObject
{
    public int colorCount = 3; //How many colors to use
    public int seed = 0; //Randomize the objects on the board

    //C = Car, W = Wall
    public string[] rows = { "CCC", "CCC", "CCC" };

    //A message for if theres something wrong with the level design
    public string FindProblems()
    {
        foreach (string row in rows)
        {
            if (row.Length != rows[0].Length)
            {
                return "All rows need to have 7 letters each.";
            }
        }

        if (rows.Length == 0)
        {
            return "There are no rows";
        }

        bool[,] reached = new bool[rows[0].Length, rows.Length];
        for(int x= 0; x < rows[0].Length; x++)
        {
            Spread(x, rows.Length - 1, reached);
        }

        //for car that has no way out
        string problems = "";
        int carCount = 0;
        for(int y = 0; y < rows.Length; y++)
        {
            for(int x= 0; x < rows[y].Length; x++)
            {
                bool isCar = rows[y][x] == 'C' || rows[y][x] == '?';
                if (isCar)
                {
                    carCount++;
                }
                if(isCar && !reached[x, y])
                {
                    problems += "Element " + y + ", letter " + (x + 1) + ": This car is block by a wall. \n";
                }
            }
            
        }
        if(carCount % 3 != 0)
        {
            problems += "There are " + carCount + " cars. It must be dividable by 3";
        }
        return problems;
    }

    private void Spread(int x, int y, bool[,] reached)
    {
        if (x<0 || x >= rows[0].Length || y <0 || y >= rows.Length)
        {
            return;
        }
        if (rows[y][x] == 'W' || reached[x, y])
        {
            return;
        }

        reached[x, y] = true;
        Spread(x-1, y, reached);
        Spread(x+1, y, reached);
        Spread(x, y-1, reached);
        Spread(x, y+1, reached);
    }

    public int CountMoves()
    {
        int moves = 0;
        foreach(char symbol in string.Concat(rows))
        {
            if(symbol == 'C' || symbol == '?')
            {
                moves++;
            }
            
        }
        return moves;
    }
}
