using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
	[SerializeField] private GameObject tilePrefab;
	public Tile[,] grid;
	public int width = 20, height = 20;
	public float wallPercent = 0.3f; 
	public Vector2Int startPos;
	public Vector2Int goalPos;

	private void Start()
	{
		grid = new Tile[width, height];
		GenerateGrid();
		AdjustCamera();
		GetComponent<Pathfinding>().FindPath(startPos, goalPos);
	}
	void GenerateGrid()
	{
		float offsetX = width / 2f;
		float offsetY = height / 2f;
		for (int y = 0; y < height; y++)
		{
			for (int x = 0; x < width; x++)
			{
				Vector3 pos = new Vector3(x - offsetX, -(y - offsetY), 0);
				var obj = Instantiate(tilePrefab, pos, Quaternion.identity, transform);
				var tile = obj.GetComponent<Tile>();
				grid[x, y] = tile;

				// random wall
				if (Random.value < wallPercent)
				{
					tile.SetType(Tile.TileType.Wall);
				}
				else
				{
					tile.SetType(Tile.TileType.Empty);
				}
			}
		}

		// đặt start & goal
		startPos = new Vector2Int(0, 0);
		goalPos = new Vector2Int(width - 1, height - 1);

		// đảm bảo start & goal không bị wall
		grid[startPos.x, startPos.y].SetType(Tile.TileType.Empty);
		grid[goalPos.x, goalPos.y].SetType(Tile.TileType.Empty);

		// đảm bảo start & goal không bị block
		grid[startPos.x, startPos.y].SetType(Tile.TileType.Start);
		grid[goalPos.x, goalPos.y].SetType(Tile.TileType.Goal);
	}
	void AdjustCamera()
	{
		Camera cam = Camera.main;
		cam.orthographic = true;
		cam.orthographicSize = Mathf.Max(width, height) / 2f + 1;
		cam.transform.position = new Vector3(0, 0, -10);
	}
}
