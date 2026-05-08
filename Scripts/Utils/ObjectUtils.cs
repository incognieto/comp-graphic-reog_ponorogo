namespace Godot.Utils;

using Godot;
using System;
using System.Collections.Generic;

public partial class ObjectUtils
{
	 
	public List<Vector2> Bentuk { get; set; }
	public Color Warna { get; set; }
	public bool IsTransformable { get; set; } = false;

	public ObjectUtils(List<Vector2> bentuk, Color warna)
	{
		Bentuk = bentuk;
		Warna = warna;
	}
}
