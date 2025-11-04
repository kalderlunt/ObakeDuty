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
    
    [SerializeField] private GameObject doorPrefab;

    private List<List<EntropyCell>> templeGrid = new();

    private CellData[] cellData;

    public void Start()
    {
        OnServerInitialized();
        NetworkManager.Singleton.OnServerStarted += OnServerInitialized;
    }

    public void OnServerInitialized()
    {
        if (!IsServer) 
            return;
        
        //Debug.Log("OnServerInitialized");
        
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
        
        cellData = FlatenGridToCellDataArray(templeGrid);
        
        cellData = GenerateDoors(cellData);
        
        GenerateRooms();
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
                    //Debug.Log("No possible steps found");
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
    
    private CellData[] FlatenGridToCellDataArray(List<List<EntropyCell>> grid)
    {
        List<CellData> cellDataList = new List<CellData>();
        
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                EntropyCell cell = grid[i][j];
                CellData cellData = null;
                
                if (cell.collapsed)
                {
                    cellData = new CellData
                    {
                        position = new Vector3((j * roomSize) - (columns / 2) * roomSize, 0, i * roomSize),
                        rotation = new Vector3(0, cell.rotationOffset.y, 0),
                        roomID = wfcScript.rooms.IndexOf(cell.finalRoom),
                        isArtefactRoom = cell.isArtefactRoom
                    };
                }
                cellDataList.Add(cellData);
            }
        }
        
        return cellDataList.ToArray();
    }
    
    private CellData[] GenerateDoors(CellData[] grid)
    {
        List<Vector3> doorLocations = new List<Vector3>();

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                CellData cell = grid[i * columns + j];

                if (cell == null)
                {
                    //Debug.Log("Skipping null cell at " + i + "," + j);
                    continue;
                }

                Vector3 roomPosition = cell.position; // assuming each room is 10x10 units

                SO_Room SOroom;
                if (wfcScript.rooms.Count <= cell.roomID)
                {
                    //Debug.LogError("Invalid roomID " + cell.roomID + " at cell " + i + "," + j);
                    continue;
                }

                if (cell.roomID == -1)
                {
                    SOroom = cell.isArtefactRoom ? wfcScript.artefactRoom : wfcScript.entranceRoom;
                }
                else
                {
                    SOroom = wfcScript.rooms[cell.roomID];
                }
                
                List<DoorData> doorDatas = new List<DoorData>();

                for (int d = 0; d < 4; d++)
                {
                    if (((SOroom.doorsHash >> d) & 1) == 1)
                    {
                        if (Random.Range(0, 3) != 0) continue; // 2 times out of 3, don't spawn a door

                        Vector3 doorPos = Vector3.zero;

                        switch (d)
                        {
                            case 0: //Forward (Top from a topview perspective)
                                doorPos = Vector3.forward / 2.0f;
                                break;
                            case 1: //Right
                                doorPos = Vector3.right / 2.0f;
                                break;
                            case 2: //Backward (Bottom from a topview perspective)
                                doorPos = Vector3.back / 2.0f;
                                break;
                            case 3: //Left
                                doorPos = Vector3.left / 2.0f;
                                break;
                            default:
                                //Debug.LogError("How ?");
                                break;
                        }
                        
                        if (doorLocations.Contains(doorPos * roomSize + roomPosition))
                        {
                            //Debug.Log("Skipping door at " + (doorPos.x * roomSize + roomPosition.x) + ";" + (doorPos.z * roomSize + roomPosition.z));
                            continue;
                        }

                        doorLocations.Add(doorPos * roomSize + roomPosition);
                        doorDatas.Add(new DoorData{position = doorPos, rotation = Vector3.up * (90 * d)});
                    }
                }
                grid[i * columns + j].doorDatas = doorDatas.ToArray();
            }
        }
        return grid;
    }
    
    private void GenerateRooms()
    {
        if (!IsServer) return; //Sanity Check
        
        if (wfcScript == null)
        {
            wfcScript = GetComponent<WaveFunctionCollapseScript>();
            if (wfcScript == null)
            {
                Debug.LogError("WaveFunctionCollapseScript component not found on the GameObject.");
                return;
            }
        }
        
        //Debug.Log("Checking for initialization..."); 
        if (isInitialized) return;
        isInitialized = true;
        
        //Debug.Log("initializing temple rooms..."); 
        if (cellData == null) return;
        
        //Debug.Log("Grid received with " + cellData.Length + " cells.");
        
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                CellData cell = cellData[i * columns + j];
                
                if (cell == null)
                {
                    //Debug.Log("Skipping null cell at " + i + "," + j); 
                    continue;
                }
                
                Vector3 position = cell.position; // assuming each room is 10x10 units
                Quaternion rotation = Quaternion.Euler(0, cell.rotation.y, 0);


                SO_Room SOroom;
                if (wfcScript.rooms.Count <= cell.roomID)
                {
                    Debug.LogError("Invalid roomID " + cell.roomID + " at cell " + i + "," + j);
                    continue;
                }
                
                if (cell.roomID == -1)
                {
                    SOroom = cell.isArtefactRoom ? wfcScript.artefactRoom : wfcScript.entranceRoom;
                }
                else
                {
                    SOroom = wfcScript.rooms[cell.roomID];
                }
                
                if (SOroom.prefab.Count == 0)
                {
                    //Debug.Log("Skipping cell at " + i + "," + j + " due to empty prefab list.");
                    continue;
                }

                
                GameObject room = Instantiate(SOroom.prefab[Random.Range(0, SOroom.prefab.Count - 1)], transform);
                room.transform.localScale = new Vector3(roomSize, roomSize, roomSize);
                room.transform.localPosition = position;
                room.transform.localRotation = rotation;
                room.GetComponent<NetworkObject>().Spawn();
                room.GetComponent<NetworkObject>().TrySetParent(transform);
                
                foreach (DoorData data in cell.doorDatas)
                {
                    GameObject door = Instantiate(doorPrefab, room.transform);
                    door.transform.localPosition = data.position;
                    door.transform.Rotate(data.rotation);

                    door.GetComponent<NetworkObject>().Spawn();
                    door.GetComponent<NetworkObject>().TrySetParent(room.transform);
                }
            
                RoomScript roomScript = room.GetComponent<RoomScript>();
                if (roomScript)
                {
                    roomScript.cell = new EntropyCell()
                    {
                        finalRoom = SOroom, 
                        isArtefactRoom = cell.isArtefactRoom, 
                        rotationOffset = rotation.eulerAngles, 
                        doorsHash = SOroom.doorsHash
                    };
                }
            }
        }
    }
}
