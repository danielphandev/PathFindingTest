using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pathfinding : MonoBehaviour
{
	[SerializeField] private GameManager gameManager;

	private void Awake()
	{
		gameManager = GetComponent<GameManager>();
	}

	public void FindPath(Vector2Int start, Vector2Int goal)
	{
		Queue<Vector2Int> frontier = new Queue<Vector2Int>(); //danh sách ô cần duyệt (hàng đợi)
		frontier.Enqueue(start);

		Dictionary<Vector2Int, Vector2Int> cameFrom = new Dictionary<Vector2Int, Vector2Int>();  //lưu vết (cha của mỗi ô), để sau này reconstruct path
		cameFrom[start] = start;

		Vector2Int[] directions = {
			new Vector2Int(1,0), new Vector2Int(-1,0),
			new Vector2Int(0,1), new Vector2Int(0,-1)
		};

		//BFS loop
		while (frontier.Count > 0)
		{
			var current = frontier.Dequeue();

			if (current == goal) break;

			foreach (var dir in directions)
			{
				var next = current + dir;

				if (!IsInside(next)) continue;
				var tile = gameManager.grid[next.x, next.y];
				if (tile.Type == Tile.TileType.Wall) continue;
				if (cameFrom.ContainsKey(next)) continue;

				frontier.Enqueue(next);
				cameFrom[next] = current;
				if (tile.Type == Tile.TileType.Empty)
					tile.SetType(Tile.TileType.Visited);
			}
		}

		// reconstruct path
		if (!cameFrom.ContainsKey(goal))
		{
			Debug.Log("No path found!");
			return;
		}
		var path = new List<Vector2Int>();
		var cur = goal;
		while (cur != start)
		{
			path.Add(cur);
			cur = cameFrom[cur];
		}
		path.Reverse();

		foreach (var p in path)
		{
			if (gameManager.grid[p.x, p.y].Type == Tile.TileType.Empty ||
				gameManager.grid[p.x, p.y].Type == Tile.TileType.Visited)
				gameManager.grid[p.x, p.y].SetType(Tile.TileType.Path);
		}

	}

	private bool IsInside(Vector2Int pos)
	{
		return pos.x >= 0 && pos.x < gameManager.width &&
			   pos.y >= 0 && pos.y < gameManager.height;
	}
}
