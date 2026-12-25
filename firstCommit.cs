using System.Numerics;
using Raylib_cs;




Raylib.InitWindow(1280, 720, "Raylib C# Pathfinding");


bool inEditor = true;


int screenWidth = 1280;
int screenHeight = 720;

int tileWidth = 16;


//safety so that the tils scale properly. 
//if you dont want this. delete or comment out the following if statement 
if (screenWidth % tileWidth != 0 || screenHeight % tileWidth != 0)
{
    Console.WriteLine("Error: Window size must divide evenly by tileWidth!");
    return;   
}


int gridWidth = screenWidth / tileWidth;
int gridHeight = screenHeight / tileWidth;


Vector2 mousePosition;
int mousePositionGridX;
int mousePositionGridY;



FloorGrid floor = new FloorGrid(gridWidth, gridHeight, tileWidth);


int currentDrawMode = 1;


while (!Raylib.WindowShouldClose())
{
    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.RayWhite);
    
    mousePosition = Raylib.GetMousePosition();


    mousePositionGridX = (int)(mousePosition.X / tileWidth);
    mousePositionGridY = (int)(mousePosition.Y / tileWidth);


    if (Raylib.IsKeyPressed(KeyboardKey.One))
    {
        currentDrawMode = 1;            
    }
    else if (Raylib.IsKeyPressed(KeyboardKey.Two))
    {
        currentDrawMode = 2;
    }
    else if (Raylib.IsKeyPressed(KeyboardKey.Three))
    {
        currentDrawMode = 3;
    }
        
    if (inEditor)
    {
        if (Raylib.IsMouseButtonDown(MouseButton.Left))
        {
            if (currentDrawMode == 1)
            {
                floor.ClearValue(1);
                floor.SetTile(mousePositionGridX, mousePositionGridY, currentDrawMode);
            }
            else if (currentDrawMode == 2)
            {
                floor.ClearValue(2);
                floor.SetTile(mousePositionGridX, mousePositionGridY, currentDrawMode);
            }
            else if (currentDrawMode == 3)
            {
                floor.SetTile(mousePositionGridX, mousePositionGridY, currentDrawMode);
            }
            
        }
        else if (Raylib.IsMouseButtonDown(MouseButton.Right))
        {
            floor.SetTile(mousePositionGridX, mousePositionGridY, 0);
        }
        
    }

    
    
    floor.Draw();

    Raylib.EndDrawing();
}

Raylib.CloseWindow();



public class FloorGrid
{
    private int[,] tiles;
    public int[,] Tiles => tiles;
    private int height;
    private int width;
    private int tileSize;


    public void ClearValue(int value)
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (tiles[x, y] == value)
                {
                    tiles[x, y] = 0;
                }
            }
        }
    }


    public FloorGrid(int width, int height, int tileSize)
    {
        this.width = width;
        this.height = height;
        this.tileSize = tileSize;
        tiles = new int[width, height];
    }

    public void Clear()
    {
        tiles = new int[width, height];
    }

    public void Draw()
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                int posX = i * tileSize;
                int posY = j * tileSize;

                Color tileColor = Color.DarkGray;


                switch(tiles[i, j])
                {
                    case 0: //empty floor
                        tileColor = Color.DarkGray;
                        break;
                    case 1: //start
                        tileColor = Raylib.GetColor(0x00f736FF);
                        break;
                    case 2: //end
                        tileColor = Raylib.GetColor(0xf7002dFF);
                        break;
                    case 3: //walls
                        tileColor = Color.DarkBlue;
                        break;
                    
                }

                Raylib.DrawRectangle(posX, posY, tileSize - 1, tileSize - 1, tileColor);

            }

        }
    }

    public int Width => width;
    public int Height => height;

    public void SetTile(int x, int y, int value)
    {
        if (x >= 0 && x < width && y >= 0 && y < height)
        {
            tiles[x, y] = value;
        }
    }

    public int GetTile(int x, int y)
    {
        if (x >= 0 && x < width && y >= 0 && y < height)
        {
            return tiles[x, y];
        }
        
        return 0; 
    }

}




public class FlowField
{

    private int[,] normalTileGrid; 
    private Vector2[,] vectorTileGrid;

    private int[] startPos;
    private int[] endPos;

    private FloorGrid floor;
    private int flowFieldGridWidth;
    private int flowFieldGridHeight;

    private float[,] costGrid;
    public FlowField(FloorGrid floor)
    {
        normalTileGrid = floor.Tiles;
        this.floor = floor;

        flowFieldGridHeight = floor.Height;
        flowFieldGridWidth = floor.Width; 
        
        vectorTileGrid = new Vector2[flowFieldGridWidth, flowFieldGridHeight];
        costGrid = new float[flowFieldGridWidth, flowFieldGridHeight];
        for (int i = 0; i < flowFieldGridWidth; i++)
        {
            for (int j = 0; j < flowFieldGridHeight; j++)
            {
                costGrid[i, j] = float.MaxValue; 
            }
        }

        for (int i = 0; i < flowFieldGridWidth; i++)
        {
            for (int j = 0; j < flowFieldGridHeight; j++)
            {
                if (normalTileGrid[i, j] == 1)
                {
                    startPos = [i, j];
                } 
                else if (normalTileGrid[i, j] == 2)
                {
                    endPos = [i, j];
                }
            }
        }

        costGrid[endPos[0], endPos[1]] = 0f;
    }

    public void Vectorize()
    {
        for (int i = 0; i < flowFieldGridWidth; i++)
        {
            for (int j = 0; j < flowFieldGridHeight; j++)
            {
                
            }
        }
    }
    

}

