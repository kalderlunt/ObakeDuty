using System.Collections.Generic;
using UnityEngine;

public class EntropyCell // Can't be a Struct because i need reference semantics
{
    public Vector2Int position;
    public SO_Room finalRoom;
    public List<SO_Room> possibleRooms;
    public bool collapsed => finalRoom != null;
}

public class WFCTest : MonoBehaviour
{
    public int columns = 7;
    public int rows = 7;
    public List<SO_Room> rooms = new List<SO_Room>();
    
    private List<List<EntropyCell>> entropyGrid = new();
    private List<EntropyCell> nextCollapse = new();

    public void Start()
    {
        for (int i = 0; i < rows; i++)
        {
            entropyGrid.Add(new List<EntropyCell>());
            for (int j = 0; j < columns; j++)
            {
                EntropyCell cell = new EntropyCell
                {
                    position = new Vector2Int(j, i),
                    finalRoom = null,
                    possibleRooms = new List<SO_Room>(rooms)
                };
                entropyGrid[i].Add(cell);
            }
        }
        
        WaveFunctionCollapse();
        //Print result
        string text = "";
        for (int i = rows - 1; i >= 0; i--)
        {
            text += " ";
            for (int j = 0; j < columns; j++)
            {
                EntropyCell cell = entropyGrid[i][j];
                if (cell.collapsed)
                {
                    text += cell.finalRoom.roomName + "\t";
                }
                else
                {
                    text += "NULL\t";
                }
            }
            text += "\n";
        }
        Debug.Log(text);
    }

    private void WaveFunctionCollapse()
    {
        ResetGrid();
        nextCollapse.Clear();

        //entrance
        entropyGrid[rows-1][(columns-1) / 2].finalRoom = rooms[0];

        nextCollapse.Add(entropyGrid[rows - 1][(columns - 1) / 2 + 1]);
        nextCollapse.Add(entropyGrid[rows - 1][(columns - 1) / 2 - 1]);
        nextCollapse.Add(entropyGrid[rows - 2][(columns - 1) / 2]);
        
        int maxIterations = (columns-1) * (rows-1) * 10;
        while (nextCollapse.Count > 0 && maxIterations > 0)
        {
            maxIterations--;
            int index = Random.Range(0, nextCollapse.Count);
            EntropyCell cell = nextCollapse[index];
            nextCollapse.RemoveAt(index);

            if (cell.collapsed)
            {
                Debug.Log("Already collapsed cell in nextCollapse, skipping");
                continue;
            }
            
            UpdatePosibleRooms(cell);

            if (cell.collapsed) continue;
            
            
            int roomIndex = Random.Range(0, cell.possibleRooms.Count);
            cell.finalRoom = cell.possibleRooms[roomIndex];
            nextCollapse.RemoveAll(c => c == cell);
            UpdateNeighbors(cell);
        }
        
        if (maxIterations <= 0)
        {
            Debug.LogError("Max iterations reached in WaveFunctionCollapse, possible infinite loop");
        }
    }

    private void ResetGrid()
    {
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                EntropyCell cell = entropyGrid[i][j];
                cell.finalRoom = null;
                cell.possibleRooms = new List<SO_Room>(rooms);
            }
        }
    }
    
    private int GetNeighborsDoors(Vector2Int pos)
    {
        int doors = 0;
        //top
        if (pos.y < rows - 2 && entropyGrid[pos.y + 1][pos.x].collapsed)
        {
            doors += entropyGrid[pos.y + 1][pos.x].finalRoom.doorBottom ? 1 : 0;
        }
        //bottom
        if (pos.y > 0 && entropyGrid[pos.y - 1][pos.x].collapsed)
        {
            doors += entropyGrid[pos.y - 1][pos.x].finalRoom.doorTop ? 1 : 0;
        }
        //left
        if (pos.x > 0 && entropyGrid[pos.y][pos.x - 1].collapsed)
        {
            doors += entropyGrid[pos.y][pos.x - 1].finalRoom.doorRight ? 1 : 0;
        }
        //right
        if (pos.x < columns - 2 && entropyGrid[pos.y][pos.x + 1].collapsed)
        {
            doors += entropyGrid[pos.y][pos.x + 1].finalRoom.doorLeft ? 1 : 0;
        }

        return doors;
    }
    
    private void UpdatePosibleRooms(EntropyCell cell)
    {
        //check neighbors
        int neighborsDoors = GetNeighborsDoors(cell.position);
            
        //filter possible rooms
        int nbRoomRemoved = cell.possibleRooms.RemoveAll(r => r.nbDoors < neighborsDoors);

        if (nbRoomRemoved > 0 && !nextCollapse.Contains(cell))
        {
            nextCollapse.Add(cell);
        }
        
        if (cell.possibleRooms.Count == 0)
        {
            Debug.LogError("No possible rooms for cell at " + cell.position + " after filtering by neighbors doors");
            return;
        }
        if (cell.possibleRooms.Count == 1)
        {
            cell.finalRoom = cell.possibleRooms[0];
            nextCollapse.RemoveAll(c => c == cell);
        }
        
        if (cell.collapsed)
        {
            UpdateNeighbors(cell);
        }
    }

    private void UpdateNeighbors(EntropyCell cell)
    {
        EntropyCell neighbor;

        if (cell.position.y < rows - 1) // Top neighbor
        {
            neighbor = entropyGrid[cell.position.y + 1][cell.position.x];
            if (!neighbor.collapsed)
                UpdatePosibleRooms(neighbor);
        }
        if (cell.position.y > 0) // Bottom neighbor
        {
            neighbor = entropyGrid[cell.position.y - 1][cell.position.x];
            if (!neighbor.collapsed)
                UpdatePosibleRooms(neighbor);
        }
        if (cell.position.x < columns - 1) // Right neighbor
        {
            neighbor = entropyGrid[cell.position.y][cell.position.x + 1];
            if (!neighbor.collapsed)
                UpdatePosibleRooms(neighbor);
        }
        if (cell.position.x > 0) // Left neighbor
        {                
            neighbor = entropyGrid[cell.position.y][cell.position.x - 1];
            if (!neighbor.collapsed)
                UpdatePosibleRooms(neighbor);
        }
    }
}
