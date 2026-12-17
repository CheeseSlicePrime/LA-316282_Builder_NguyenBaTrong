using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Board : MonoBehaviour
{
    [Header("Prefabs")]
    public Cars[] carPrefabs; // for all the type of prefab there is
    public GameObject mysteryBoxtPrefab;
    public GameObject wallPrefab;

    [Header("Distance betwee cars")]
    public float cellSize = 1.0f;
    public float cellDepth = 0.95f;

    [Header("Big walls around the board")]
    public Transform leftWall;
    public Transform rightWall;
    public Transform backWall;

    //All cars that are still on board
    [HideInInspector] public List<Cars> carList = new List<Cars>();

    private int width;
    private int height;
    private bool[,] blocked; // if true = a car or wall is in the way

    public void Build(LevelData level)
    {
        // reset the level
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
        carList.Clear();

        string[] rows = level.rows;
        width = rows[0].Length;
        height = rows.Length;
        blocked = new bool[width, height];

        if(level.seed != 0)
        {
            Random.InitState(level.seed);
        }
        List<int> colors = MakeColors(string.Concat(rows), level.colorCount); // this is to combine all strings for MakeColors to read

        for (int y = 0; y < height; y++) // create y as a comparison for height if height = 3 (Upper row) then that explains y<height
        {
            string row = rows[height - 1 - y]; //last line is row 0

            for (int x = 0; x < width && x < row.Length; x++) //Checking which row it is at 0 leftest row
            {
                char symbol = row[x];
                if (symbol == 'W') //checking the symbols set in LevelData
                {
                    CreateObject(wallPrefab, x, y); //Create a wall
                    blocked[x, y] = true;
                }

                if((symbol == 'C' || symbol == '?') && colors.Count > 0)
                {
                    int pick = Random.Range(0, colors.Count);
                    CreateCar(colors[pick], x, y, symbol == '?');
                    colors.RemoveAt(pick);
                    blocked[x, y] = true;
                }
            }
        }
        MoveBigWalls();
        OpenMysteryBoxes();
        UpdateHeadLights();
    }

    //Section for the three 3 color logic, 3 of same color
    private List<int> MakeColors(string text, int colorCount)
    {
        int carCount = 0;
        foreach(char symbol in text)
        {
            if(symbol == 'C' || symbol == '?')
            {
                carCount++;
            }
        }
        if (carCount % 3 != 0)
        {
            Debug.LogWarning("This level cannot be finish since the " + carCount + "is not dividable by 3");
        }

        colorCount = Mathf.Min(colorCount, carPrefabs.Length); //incase of an error that might mess up the car color

        List<int> colors = new List<int>();
        for(int i = 0; i < carCount / 3; i++) //calculating if its correct
        {
            int color = i % colorCount;
            colors.Add(color); // this is for placing it in rows, example Blue, Blue, Blue
            colors.Add(color);
            colors.Add(color);
        }
        return colors;
    }

    private void CreateCar(int color, int x, int y, bool isMystery)
    {
        GameObject carObject = CreateObject(carPrefabs[color].gameObject, x, y);
        carObject.transform.rotation = Quaternion.Euler(0, 180, 0); //Face the road

        Cars car = carObject.GetComponent<Cars>();
        car.color = color;
        car.cell = new Vector2Int(x, y);
        carList.Add(car);

        if (isMystery)
        {
            car.box = CreateObject(mysteryBoxtPrefab, x, y);
            carObject.SetActive(false);
        }
    }

    private GameObject CreateObject(GameObject prefab, int x, int y)
    {
        Vector3 position = CellToWorld(x, y);
        position.y += prefab.transform.position.y; //use the height saved in prefab
        return Instantiate(prefab, position, prefab.transform.rotation, transform);
    }

    private Vector3 CellToWorld(int x, int y)
    {
        float middle = (width - 1) / 2f;
        return transform.position + new Vector3((x - middle) * cellSize, 0, y * cellDepth);
    }

    //Push big walls against board, so all level fits
    private void MoveBigWalls()
    {
        float side = width * cellSize / 2f;
        float back = (height - 0.5f) * cellDepth;
        Vector3 center = transform.position;

        if(leftWall != null)
        {
            leftWall.position = new Vector3(center.x - side, leftWall.position.y, leftWall.position.z);
        }
        if (rightWall != null)
        {
            rightWall.position = new Vector3(center.x + side, rightWall.position.y, rightWall.position.z);
        }
        if (backWall != null)
        {
            backWall.position = new Vector3(center.x, backWall.position.y, backWall.position.z + back);
        }
    }

    public void RemoveCar(Cars car)
    {
        carList.Remove(car);
        blocked[car.cell.x, car.cell.y] = false; //new empty spot
        if(car.box != null) //if have a box
        {
            Destroy(car.box);
            car.box = null;
            car.gameObject.SetActive(true);
        }
        OpenMysteryBoxes();
        car.headLights.SetActive(false);
        UpdateHeadLights();
    }
    private void UpdateHeadLights()
    {
        foreach(Cars car in carList)
        {
            bool canLeave = FindPath(car) != null;
            car.headLights.SetActive(canLeave);
        }

    }
    private void OpenMysteryBoxes()
    {
        foreach(Cars car in carList)
        {
            if(car.box != null && FindPath(car) != null)
            {
                Destroy(car.box);
                car.box = null;
                car.gameObject.SetActive(true);
            }
        }
        UpdateHeadLights();
    }

    //draws a path the car can go to reach the road
    public List<Vector3> FindPath(Cars car)
    {
        Vector2Int[] directions =
        {
            Vector2Int.down, Vector2Int.left, Vector2Int.right, Vector2Int.up
        };

        Queue<Vector2Int> toCheck = new Queue<Vector2Int>();
        Dictionary<Vector2Int, Vector2Int> cameFrom = new Dictionary<Vector2Int, Vector2Int>(); //use dictionary to make car remember where they came from

        toCheck.Enqueue(car.cell); //check square first
        cameFrom[car.cell] = car.cell; //remember where car position is at currently

        while (toCheck.Count > 0)
        {
            Vector2Int cell = toCheck.Dequeue();

            //reach front row
            if (cell.y == 0)
            {
                List<Vector3> path = new List<Vector3>();
                path.Add(CellToWorld(cell.x, -1)); //add the way out to the end
                
                while (cell != car.cell)
                {
                    path.Insert(0, CellToWorld(cell.x, cell.y)); //put the position at the front so car drive correct path
                    cell = cameFrom[cell];
                }
                return path;
            }

            foreach (Vector2Int direction in directions) // checking all 4 squares surrounding car
            {
                Vector2Int next = cell + direction;

                if(IsFree(next) && !cameFrom.ContainsKey(next))
                {
                    cameFrom[next] = cell; //remember where car came from
                    toCheck.Enqueue(next); // check it later
                }
            }

        }
        return null;

    }

    private bool IsFree(Vector2Int cell)
    {
        if(cell.x < 0 || cell.x >= width)
        {
            return false; // if return false means its too far left or right, so its outside grid
        }
        if(cell.y < 0 || cell.y >= height)
        {
            return false; // maybe too far forward or backward
        }
        return !blocked[cell.x, cell.y]; //inside grid, thats good
    }

    //To make the undo work
    public void ReturnCar(Cars car)
    {
        List<Vector3> path = FindPath(car); //get the square it came from
        if(path == null)
        {
            path = new List<Vector3>();
        }
        path.Reverse(); // now it goes from road to original square
        path.Add(CellToWorld(car.cell.x, car.cell.y));
        car.Drive(path);

        carList.Add(car);
        blocked[car.cell.x, car.cell.y] = true; //this holds info to know if a cell is taken or not
        UpdateHeadLights();
    }

    //Shuffle ability: car swap position
    public void ShuffleCars()
    {
        List<Cars> toShuffle = new List<Cars>();
        foreach (Cars car in carList)
        {
            if (car.box == null)
            {
                toShuffle.Add(car);
            }
        }

        for (int i = 0; i < toShuffle.Count; i++)
        {
            //swap with other cars
            int other = Random.Range(i, toShuffle.Count);
            Vector2Int oldCell = toShuffle[i].cell;
            toShuffle[i].cell = toShuffle[other].cell;
            toShuffle[other].cell = oldCell;
        }

        foreach(Cars car in toShuffle)
        {
            List<Vector3> path = new List<Vector3>();
            path.Add(CellToWorld(car.cell.x, car.cell.y));
            car.Drive(path);
        }
        UpdateHeadLights();
    }

    //Magnet
    public Cars FindNearestCar(int color, Vector3 position)
    {
        Cars nearest = null;
        float nearestDistance = float.MaxValue;

        foreach(Cars car in carList)
        {
            float distance = Vector3.Distance(car.transform.position, position);
            if(car.color == color && distance < nearestDistance) //check for the nearest car with same color
            {
                nearest = car;
                nearestDistance = distance;
            }
        }
        return nearest;
    }
}
