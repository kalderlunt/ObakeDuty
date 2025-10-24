using System.Collections.Generic;
using UnityEngine;

public class EntropyCell // Can't be a Struct because i need reference semantics
{
    public Vector2Int position;
    public Vector2 rotationOffset = Vector2.zero;
    public SO_Room finalRoom;
    public List<SO_Room> possibleRooms;
    
    public bool collapsed => finalRoom != null;
}

public class WaveFunctionCollapseScript : MonoBehaviour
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
        
        // //Print result
        // PrintGrid();
        
        //Instantiate rooms
        GenerateRooms();
    }
    
    private void PrintGrid()
    {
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
    
    private void GenerateRooms()
    {
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                EntropyCell cell = entropyGrid[i][j];
                if (cell.collapsed && cell.finalRoom.prefab != null)
                {
                    Vector3 position = new Vector3(j * 10, -10, i * 10); // assuming each room is 10x10 units
                    Quaternion rotation = Quaternion.Euler(0, cell.rotationOffset.y, 0);
                    Instantiate(cell.finalRoom.prefab, position, rotation, transform);
                }
            }
        }
    }

    
    /// <summary>
    /// Uses wave function collapse algorithm to generate a grid of rooms
    /// </summary>
    /// <param name="reset">if the grid should be reset</param>
    private void WaveFunctionCollapse(bool reset = true)
    {
        nextCollapse.Clear();
        
        if (reset)
        {
            ResetGrid();
            
            //entrance
            entropyGrid[0][(columns-1) / 2].finalRoom = rooms[0];
            UpdateNeighbors(entropyGrid[0][(columns - 1) / 2]);
        }
        else // if not reset, get every collapsed cell and update its neighbors
        {
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    EntropyCell cell = entropyGrid[i][j];
                    if (cell.collapsed)
                    {
                        UpdateNeighbors(cell);
                    }
                }
            }
        }
        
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
            
            
            CollapseCell(cell);
            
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
    
    /// <summary>
    /// Collapse the cell to the first possible room that fits with neighbors
    /// </summary>
    /// <param name="cell"></param>
    private void CollapseCell(EntropyCell cell)
    {
        if (cell.collapsed || cell.possibleRooms.Count == 0) return;
        
        //find the orientation that fits with neighbors
        byte neighborsDoorHash = GetNeighborsDoorHash(cell);
        bool found = false;
        SO_Room resultRoom = null;

        for (int _ = 0; _ < cell.possibleRooms.Count; _++)
        {
            resultRoom = cell.possibleRooms[Random.Range(0, cell.possibleRooms.Count)];
            
            for (int i = 0; i < 360; i += 90) //check every rotation
            {
                byte rotatedDoorHash = resultRoom.doorsHash;
                
                //rotate door hash
                int rotations = i / 90;
                for (int r = 0; r < rotations; r++)
                {
                    rotatedDoorHash = (byte)(((rotatedDoorHash & 1) << 3) | (rotatedDoorHash >> 1)); //rotate bits to the right
                }
                
                if ((rotatedDoorHash & neighborsDoorHash) == neighborsDoorHash) // all neighbor doors are matched (can have more doors)
                {
                    //this room can fit with this rotation
                    cell.rotationOffset = new Vector2Int(0, i);
                    found = true;
                    break;
                }
            }
            if (found) break;
            
            cell.possibleRooms.Remove(resultRoom); //remove room if it doesn't fit
        }
        
        if (!found || resultRoom == null)
        {
            Debug.LogError("Collapse Failed: No possible rooms for cell at " + cell.position + " after checking rotations");
            return;
        }
        
        //collapse to the found room
        cell.finalRoom = resultRoom;
        
        nextCollapse.RemoveAll(c => c == cell);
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

    private byte GetNeighborsDoorHash(EntropyCell cell)
    {
        byte doors = 0;
        Vector2Int pos = cell.position;
        //top
        if (pos.y < rows - 1 && entropyGrid[pos.y + 1][pos.x].collapsed)
        {
            doors |= (byte)(entropyGrid[pos.y + 1][pos.x].finalRoom.doorBottom ? 1 : 0);
        }
        //bottom
        if (pos.y > 0 && entropyGrid[pos.y - 1][pos.x].collapsed)
        {
            doors |= (byte)(entropyGrid[pos.y - 1][pos.x].finalRoom.doorTop ? 4 : 0);
        }
        //left
        if (pos.x > 0 && entropyGrid[pos.y][pos.x - 1].collapsed)
        {
            doors |= (byte)(entropyGrid[pos.y][pos.x - 1].finalRoom.doorRight ? 8 : 0);
        }
        //right
        if (pos.x < columns - 1 && entropyGrid[pos.y][pos.x + 1].collapsed)
        {
            doors |= (byte)(entropyGrid[pos.y][pos.x + 1].finalRoom.doorLeft ? 2 : 0);
        }

        return doors;
    }
    
    private void UpdatePosibleRooms(EntropyCell cell)
    {
        //check neighbors
        int neighborsDoors = GetNeighborsDoors(cell.position);
            
        //filter rooms with less doors than neighbors
        cell.possibleRooms.RemoveAll(r => r.nbDoors < neighborsDoors);
        
        
        // Should work without this, but leaving it commented for now
        /*
        //filter rooms that don't have doors where neighbors have doors (check rotation)
        byte neighborsDoorHash = GetNeighborsDoorHash(cell);
        List<SO_Room> remaining = new List<SO_Room>();
        
        for (int i = 0; i < 360; i += 90) //check every rotation
        {
            foreach (SO_Room room in cell.possibleRooms)
            {
                if (remaining.Contains(room)) continue; //already added
                
                byte rotatedDoorHash = room.doorsHash;
                
                //rotate door hash
                int rotations = i / 90;
                for (int r = 0; r < rotations; r++)
                {
                    rotatedDoorHash = (byte)(((rotatedDoorHash & 1) << 3) | (rotatedDoorHash >> 1)); //rotate bits to the right
                }
                if ((rotatedDoorHash & neighborsDoorHash) == neighborsDoorHash) // all neighbor doors are matched (can have more doors)
                {
                    //this room can fit with this rotation
                    remaining.Add(room);
                    break;
                }
            }
        }
        
        cell.possibleRooms = remaining;
        */
        
        if (!nextCollapse.Contains(cell))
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
            CollapseCell(cell);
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
