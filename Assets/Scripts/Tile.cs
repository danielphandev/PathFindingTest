using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tile : MonoBehaviour
{
	/* Empty: ô trống, NPC có thể đi qua (màu trắng).
       Wall: tường, NPC không đi qua (màu xám).
       Start: vị trí NPC ban đầu (màu xanh lá).
       Goal: vị trí đích đến (màu đỏ).
       Path: đường đi tối ưu được tìm thấy (màu cyan).
       Visited: các ô đã được thuật toán duyệt qua trong quá trình tìm đường (màu vàng) */
	public enum TileType { Empty, Wall, Start, Goal, Path, Visited }
	public TileType Type;
	private SpriteRenderer sr;

	private void Awake()
	{
		sr = GetComponent<SpriteRenderer>();
	}

	public void SetType(TileType type)
	{
		Type = type;
		switch (type)
		{
			case TileType.Empty: sr.color = Color.white; break;
			case TileType.Wall: sr.color = Color.gray; break;
			case TileType.Start: sr.color = Color.green; break;
			case TileType.Goal: sr.color = Color.red; break;
			case TileType.Path: sr.color = Color.cyan; break;
			case TileType.Visited: sr.color = Color.yellow; break;
		}
	}
}
