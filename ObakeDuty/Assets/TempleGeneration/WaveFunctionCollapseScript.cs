using System.Collections.Generic;
using UnityEngine;

public class WaveFunctionCollapseScript : MonoBehaviour
{
    public int columns;
    public int rows;
    public List<SO_Room> rooms = new List<SO_Room>();
    public SO_Room artefactRoom;
    public SO_Room entranceRoom;
    
    private List<List<EntropyCell>> entropyGrid = new();
    private List<EntropyCell> nextCollapse = new();
    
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
    
    
    /// <summary>
    /// Uses wave function collapse algorithm to generate a grid of rooms
    /// </summary>
    public List<List<EntropyCell>> WaveFunctionCollapse(List<List<EntropyCell>> Grid = null)
    {
        nextCollapse.Clear();
        
        if (Grid == null)
        {
            entropyGrid = InitializeEmptyGrid(rows, columns);
            
            //entrance
            entropyGrid[0][(columns-1) / 2].finalRoom = entranceRoom;
            entropyGrid[0][(columns - 1) / 2].rotationOffset = Vector2.zero;
            UpdateNeighbors(entropyGrid[0][(columns - 1) / 2]);
        }
        else // if not reset, get every collapsed cell and update its neighbors
        {
            entropyGrid = Grid;
            //entrance
            entropyGrid[0][(columns-1) / 2].finalRoom = entranceRoom;
            entropyGrid[0][(columns - 1) / 2].rotationOffset = Vector2.zero;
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
                //Debug.Log("Already collapsed cell in nextCollapse, skipping");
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
        return entropyGrid;
    }
    
    /// <summary>
    /// Collapse the cell to the first possible room that fits with neighbors
    /// </summary>
    /// <param name="cell"></param>
    private void CollapseCell(EntropyCell cell)
    {
        if (cell.collapsed || cell.possibleRooms.Count == 0)
        {
            return;
        }
        
        //filter rooms with less doors than neighbors (calculate number of doors from doorsHash)
        int neighborsDoors = (cell.doorsHash & 1) + ((cell.doorsHash & 2) >> 1) + ((cell.doorsHash & 4) >> 2) + ((cell.doorsHash & 8) >> 3);
        cell.possibleRooms.RemoveAll(r => r.nbDoors < neighborsDoors);
        
        //find the orientation that fits with neighbors
        bool found = false;
        SO_Room resultRoom = null;

        if (cell.isArtefactRoom)
        {
            resultRoom = artefactRoom;
            for (int i = 0; i < 360; i += 90) //check every rotation
            {
                byte rotatedDoorHash = resultRoom.doorsHash;

                //rotate door hash
                int rotations = i / 90;
                for (int r = 0; r < rotations; r++)
                {
                    rotatedDoorHash =
                        (byte)(((rotatedDoorHash & 1) << 3) | (rotatedDoorHash >> 1)); //rotate bits to the right
                }

                if ((rotatedDoorHash & cell.doorsHash) ==
                    cell.doorsHash) // all neighbor doors are matched (can have more doors)
                {
                    //this room can fit with this rotation
                    cell.rotationOffset = new Vector2Int(0, -i);
                    cell.doorsHash = rotatedDoorHash;
                    found = true;
                    break;
                }
            }
        }
        else
        {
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
                        rotatedDoorHash =
                            (byte)(((rotatedDoorHash & 1) << 3) | (rotatedDoorHash >> 1)); //rotate bits to the right
                    }

                    if ((rotatedDoorHash & cell.doorsHash) ==
                        cell.doorsHash) // all neighbor doors are matched (can have more doors)
                    {
                        //this room can fit with this rotation
                        cell.rotationOffset = new Vector2Int(0, -i);
                        cell.doorsHash = rotatedDoorHash;
                        found = true;
                        break;
                    }
                }

                if (found) break;

                cell.possibleRooms.Remove(resultRoom); //remove room if it doesn't fit
            }
        }
        
        if (!found)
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
            doors += entropyGrid[pos.y + 1][pos.x].doorBottom ? 1 : 0;
        }
        //bottom
        if (pos.y > 0 && entropyGrid[pos.y - 1][pos.x].collapsed)
        {
            doors += entropyGrid[pos.y - 1][pos.x].doorTop ? 1 : 0;
        }
        //left
        if (pos.x > 0 && entropyGrid[pos.y][pos.x - 1].collapsed)
        {
            doors += entropyGrid[pos.y][pos.x - 1].doorRight ? 1 : 0;
        }
        //right
        if (pos.x < columns - 2 && entropyGrid[pos.y][pos.x + 1].collapsed)
        {
            doors += entropyGrid[pos.y][pos.x + 1].doorLeft ? 1 : 0;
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
            doors |= (byte)(entropyGrid[pos.y + 1][pos.x].doorBottom ? 1 : 0);
        }
        //right
        if (pos.x < columns - 1 && entropyGrid[pos.y][pos.x + 1].collapsed)
        {
            doors |= (byte)(entropyGrid[pos.y][pos.x + 1].doorLeft ? 2 : 0);
        }
        //bottom
        if (pos.y > 0 && entropyGrid[pos.y - 1][pos.x].collapsed)
        {
            doors |= (byte)(entropyGrid[pos.y - 1][pos.x].doorTop ? 4 : 0);
        }
        //left
        if (pos.x > 0 && entropyGrid[pos.y][pos.x - 1].collapsed)
        {
            doors |= (byte)(entropyGrid[pos.y][pos.x - 1].doorRight ? 8 : 0);
        }

        return doors;
    }
    
    private void UpdatePosibleRooms(EntropyCell cell)
    {
        //check neighbors
        int neighborsDoors = GetNeighborsDoors(cell.position);
            
        //filter rooms with less doors than neighbors
        cell.possibleRooms.RemoveAll(r => r.nbDoors < neighborsDoors);
        
        //Update cell doors based on neighbors
        cell.doorsHash = GetNeighborsDoorHash(cell);
        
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
            {
                neighbor.doorBottom = true;
                UpdatePosibleRooms(neighbor);
            }
        }
        if (cell.position.y > 0) // Bottom neighbor
        {
            neighbor = entropyGrid[cell.position.y - 1][cell.position.x];
            if (!neighbor.collapsed)
            {
                neighbor.doorTop = true;
                UpdatePosibleRooms(neighbor);
            }
        }
        if (cell.position.x < columns - 1) // Right neighbor
        {
            neighbor = entropyGrid[cell.position.y][cell.position.x + 1];
            if (!neighbor.collapsed)
            {
                neighbor.doorLeft = true;
                UpdatePosibleRooms(neighbor);
            }
        }
        if (cell.position.x > 0) // Left neighbor
        {                
            neighbor = entropyGrid[cell.position.y][cell.position.x - 1];
            if (!neighbor.collapsed)
            {
                neighbor.doorRight = true;
                UpdatePosibleRooms(neighbor);
            }
        }
    }

    public List<List<EntropyCell>> InitializeEmptyGrid(int rows, int columns)
    {
        List<List<EntropyCell>> grid = new List<List<EntropyCell>>();
        for (int i = 0; i < rows; i++)
        {
            grid.Add(new List<EntropyCell>());
            for (int j = 0; j < columns; j++)
            {
                EntropyCell cell = new EntropyCell
                {
                    position = new Vector2Int(j, i),
                    finalRoom = null,
                    possibleRooms = new List<SO_Room>(rooms),
                    doorsHash = 0
                };
                grid[i].Add(cell);
            }
        }
        return grid;
    }
    
    public List<List<EntropyCell>> ForcePathsRooms(List<List<EntropyCell>> grid, List<List<(int,int)>> paths)
    {
        foreach (List<(int row, int column)> path in paths)// first pass to add doors to tiles in paths
        {
            Stack<(int,int)> tempPath = new Stack<(int, int)>(path);
            
            (int previousRow, int previousColumn) = (-1,-1);
            (int currentRow, int currentColumn) = tempPath.Pop();
            (int nextRow, int nextColumn) = tempPath.Pop();
            
            for (int i = 0; i < path.Count; i++)
            {
                EntropyCell cell = grid[currentRow][currentColumn];

                if (i != 0)
                {
                    //determine direction from previous to current
                    if (previousRow > currentRow) // came from top
                    {
                        cell.doorTop = true; // add top door
                    }
                    else if (previousColumn > currentColumn) // came from right
                    {
                        cell.doorRight = true; // add right door
                    }
                    else if (previousRow < currentRow) // came from bottom
                    {
                        cell.doorBottom = true; // add bottom door
                    }
                    else if (previousColumn < currentColumn) // came from left
                    {
                        cell.doorLeft = true; // add left door
                    }
                }

                if (i == path.Count - 1) break; // Skips the check for next because it's the end
                
                //determine direction from current to next
                if (nextRow > currentRow) // going to top
                {
                    cell.doorTop = true; // add top door
                }
                else if (nextColumn > currentColumn) // going to right
                {
                    cell.doorRight = true; // add right door
                }
                else if (nextRow < currentRow) // going to bottom
                {
                    cell.doorBottom = true; // add bottom door
                }
                else if (nextColumn < currentColumn) // going to left
                {
                    cell.doorLeft = true; // add left door
                }
                
                
                (previousRow, previousColumn) = (currentRow, currentColumn);
                (currentRow, currentColumn) = (nextRow, nextColumn);
                
                if (i < path.Count - 2) //Sanity check, but skip the last one and others if an error occurs
                {
                    (nextRow, nextColumn) = tempPath.Pop();
                }
            }
        }
        
        foreach (List<(int row, int column)> path in paths)// second pass to collapse cells in paths
        {
            Stack<(int,int)> tempPath = new Stack<(int,int)>(path);
            while (tempPath.Count > 0)
            {
                (int row, int column) = tempPath.Pop();
                EntropyCell cell = grid[row][column];
                CollapseCell(cell);
            }
        }

        return grid;
    }
}
