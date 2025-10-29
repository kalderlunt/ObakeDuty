using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

public class TempleGenerator : NetworkBehaviour
{
    [SerializeField] private int rows = 7;
    [SerializeField] private int columns = 7;
    [SerializeField] private float roomSize = 10f;
    
    private bool isInitialized = false;
    
    private WaveFunctionCollapseScript wfcScript;
    private List<List<EntropyCell>> templeGrid = new();
    
    public void OnServerInitialized()
    {
        if  (!IsServer) return;
        
        wfcScript = GetComponent<WaveFunctionCollapseScript>();
        if (wfcScript == null)
        {
            Debug.LogError("WaveFunctionCollapseScript component not found on the GameObject.");
        }
        
        if (wfcScript == null) return;

        wfcScript.rows = rows;
        wfcScript.columns = columns;
        
        templeGrid = wfcScript.InitializeEmptyGrid(rows, columns);
        
        templeGrid = GenerateArtefactsRoom(templeGrid);
        
        templeGrid = wfcScript.WaveFunctionCollapse(templeGrid);
        GenerateRoomsClientRpc();
        isInitialized = true;
    }

    public void OnServerShutdown()
    {
        if (isInitialized) return;
        GenerateRoomsClientRpc();
        isInitialized = true;
    }
    
    private List<List<EntropyCell>> GenerateArtefactsRoom(List<List<EntropyCell>> grid)
    {
        List<List<int>> weightedPositions = FloodFillWeight(0,(columns-1) / 2);
        
        int maxWeight = -1;
        
        List<List<(int,int)>> paths = new();
        
        for (int _ = 0; _ < 3; _++) // 3 artefact rooms
        {
            List<(int, int)> queue = new List<(int, int)>();
            queue.Add((0, (columns-1) / 2));
            maxWeight = 0;
            
            int distanceFromBegin = Random.Range(rows - 1, rows -1 + columns / 2);

            for (int i = 0; i < distanceFromBegin; i++)
            {
                List<(int,int)> possibleNextSteps = new();
                int currentRow = queue[^1].Item1;;
                int currentColumn = queue[^1].Item2;
                int[] dRows = { -1, 1, 0, 0 };
                int[] dCols = { 0, 0, -1, 1 };
                
                for (int j = 0; j < 4; j++)
                {
                    int newRow = currentRow + dRows[j];
                    int newColumn = currentColumn + dCols[j];
                    
                    if (newRow >= 0 && newRow < rows && newColumn >= 0 && newColumn < columns)
                    {
                        if (weightedPositions[newRow][newColumn] >= maxWeight)
                        {
                            possibleNextSteps.Add((newRow, newColumn));
                        }
                    }
                }
                
                if (possibleNextSteps.Count == 0)
                {
                    Debug.Log("No possible steps found");
                    break; // No more possible steps
                }
                
                (int nextRow, int nextColumn) = possibleNextSteps[Random.Range(0, possibleNextSteps.Count)];
                queue.Add((nextRow, nextColumn));
                maxWeight++;
            }

            while (paths.Any(q => q[^1] == queue[^1]))
            {
                queue.RemoveAt(queue.Count - 1);
            }
            grid[queue[^1].Item1][queue[^1].Item2].isArtefactRoom = true;
            paths.Add(queue);
        }
        
        grid = wfcScript.ForcePathsRooms(grid, paths);

        return grid;
    }

    private List<List<int>> FloodFillWeight(int rowBegin, int columnBegin)
    {
        List<List<int>> weightedPositions = new();
        
        for (int i = 0; i < rows; i++)
        {
            weightedPositions.Add(new List<int>());
            for (int j = 0; j < columns; j++)
            {
                weightedPositions[i].Add(-1);
            }
        }
        
        Queue<(int row, int column)> queue = new();
        queue.Enqueue((rowBegin, columnBegin));
        weightedPositions[rowBegin][columnBegin] = 0;
        
        int[] dRows = { -1, 1, 0, 0 };
        int[] dCols = { 0, 0, -1, 1 };
        
        while (queue.Count > 0)
        {
            (int currentRow, int currentColumn) = queue.Dequeue();
            int currentWeight = weightedPositions[currentRow][currentColumn];
            
            for (int i = 0; i < 4; i++)
            {
                int newRow = currentRow + dRows[i];
                int newColumn = currentColumn + dCols[i];
                
                if (newRow >= 0 && newRow < rows && newColumn >= 0 && newColumn < columns)
                {
                    if (weightedPositions[newRow][newColumn] == -1)
                    {
                        //Debug.Log("Setting weight at: " + newRow + "," + newColumn + " to " + (currentWeight + 1));
                        weightedPositions[newRow][newColumn] = currentWeight + 1;
                        queue.Enqueue((newRow, newColumn));
                    }
                }
            }
        }
        
        return weightedPositions;
    }

    [ClientRpc]
    private void GenerateRoomsClientRpc()
    {
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                EntropyCell cell = templeGrid[i][j];
                if (cell.collapsed && cell.finalRoom.prefab != null)
                {
                    Vector3 position = new Vector3((j * roomSize) - (columns /2) * roomSize, 0, i * roomSize); // assuming each room is 10x10 units
                    Quaternion rotation = Quaternion.Euler(0, cell.rotationOffset.y, 0);
                    GameObject room = Instantiate(cell.finalRoom.prefab[Random.Range(0, cell.finalRoom.prefab.Count - 1)], transform);
                    room.transform.localScale = new Vector3(roomSize, roomSize, roomSize);
                    room.transform.localPosition = position;
                    room.transform.localRotation = rotation;
                    RoomScript roomScript = room.GetComponent<RoomScript>();
                    if (roomScript)
                    {
                        roomScript.cell = cell;
                    }
                }
            }
        }
    }
}
