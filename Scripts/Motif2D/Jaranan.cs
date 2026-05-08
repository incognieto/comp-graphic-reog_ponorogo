namespace Godot.Motif2D;

using Godot;
using System;
using Godot.Core;
using Godot.Utils;
using System.Collections.Generic;

public partial class Jaranan : Node2D
{
	private BentukDasar _bentukDasar = new BentukDasar();
	private TransformasiFast _transformasi = new TransformasiFast();
	
	public bool EnableFill { get; set; } = false;
	public bool EnableAnimation { get; set; } = false;
		
	private Vector2 _center = new Vector2();
	
	private List<ObjectUtils> Rambut = new List<ObjectUtils>();
	private List<ObjectUtils> Badan = new List<ObjectUtils>();
	private List<ObjectUtils> Ekor = new List<ObjectUtils>();
	
	// Animation parameters
	public float AnimationSpeed { get; set; } = 1f; // Dynamic Value
	public float VerticalRange { get; set; } = 50f; // Dynamic Value
	public float MaxRotation { get; set; } = Mathf.Pi / 30f; // Dynamic Value Rotation

	private float _rotationAngle = 0f;
	private float _verticalOffset = 0f;
	private float _animationTime = 0f;
		
	public override void _Ready()
	{
		int axis = (int)Math.Ceiling(DisplayServer.WindowGetSize().X / 2.0);  // Tengah sumbu X
		int ordinat = (int)Math.Ceiling(DisplayServer.WindowGetSize().Y / 2.0);  // Tengah sumbu Y

		_center.X = axis + 424;
		_center.Y = ordinat - (-232);
		
		ScreenUtils.Initialize(GetViewport());

		InisialisasiRambut();
		InisialisasiBadan();
		InisialisasiEkor();
	}
		
	public override void _Process(double delta)
	{
		float deltaFloat = (float)delta;
		_animationTime += deltaFloat;
		
		UpdateAnimasi((float)delta);
		QueueRedraw();
	}
		
	public override void _Draw()
	{
		// Create the transformation matrix
		System.Numerics.Matrix4x4 transformMatrix = System.Numerics.Matrix4x4.Identity;

		// Apply animation transformations first
		if (EnableAnimation)
		{
			ApplyAnimationTransform(ref transformMatrix);
		}

		// Ensure the final transform matrix is applied correctly before drawing
		DrawJaranan(transformMatrix);
	}

	private void DrawJaranan(System.Numerics.Matrix4x4 transformMatrix)
	{
		foreach (ObjectUtils component in Rambut)
		{
			List<Vector2> transformedPoints = EnableAnimation
				? _transformasi.GetTransformPoint(transformMatrix, component.Bentuk)
				: component.Bentuk;
			
			// Make sure drawing works correctly
			if (EnableFill == true)
			{
				DrawColoredPolygon(transformedPoints.ToArray(), component.Warna); // Draw with fill
			}
			else
			{
				GraphicsUtils.PutPixelAll(this, transformedPoints, color: component.Warna); // Draw outline
			}
		}

		foreach (ObjectUtils component in Badan)
		{
			List<Vector2> transformedPoints = EnableAnimation
				? _transformasi.GetTransformPoint(transformMatrix, component.Bentuk)
				: component.Bentuk;

			if (EnableFill == true)
			{
				DrawColoredPolygon(transformedPoints.ToArray(), component.Warna); // Draw with fill
			}
			else
			{
				GraphicsUtils.PutPixelAll(this, transformedPoints, color: component.Warna); // Draw outline
			}
		}

		foreach (ObjectUtils component in Ekor)
		{
			List<Vector2> transformedPoints = EnableAnimation
				? _transformasi.GetTransformPoint(transformMatrix, component.Bentuk)
				: component.Bentuk;

			if (EnableFill == true)
			{
				DrawColoredPolygon(transformedPoints.ToArray(), component.Warna); // Draw with fill
			}
			else
			{
				GraphicsUtils.PutPixelAll(this, transformedPoints, color: component.Warna); // Draw outline
			}
		}
	}
	
	/// <summary>
	/// Jaranan Thek Parts : Rambut
	/// </summary>
	private void InisialisasiRambut()
	{
		if (EnableFill == true){
			Rambut.Add(new ObjectUtils(_bentukDasar.PolygonizedEllipse(new Vector2(337, -123), 82, 40), new Color("#4c97ce"))); // rambut_atas | biru
			Rambut.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(260, -200, 65, -85, -100), new Color("#4c97ce"))); // rambut_leher | biru
			Rambut.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(266, -230, 65, -85, -58), new Color("#4c97ce"))); // rambut_kepala | biru
			Rambut.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(350, -199, 65, -85, 100), new Color("#4c97ce"))); // rambut_belakang | biru
			Rambut.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(344, -229, 65, -85, 58), new Color("#4c97ce"))); // rambut_punduk | biru
		}
		else{
			Rambut.Add(new ObjectUtils(_bentukDasar.Elips(new Vector2(337, -123), 82, 40), new Color("#ff33ff")));
			Rambut.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(260, -200, 65, -85, -100), new Color("#ff33ff")));
			Rambut.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(266, -230, 65, -85, -58), new Color("#ff33ff")));
			Rambut.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(350, -199, 65, -85, 100), new Color("#ff33ff")));
			Rambut.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(344, -229, 65, -85, 58), new Color("#ff33ff")));
		}
	}
	
	/// <summary>
	/// Jaranan Thek Parts : Ekor
	/// </summary>
	private void InisialisasiEkor()
	{
		if (EnableFill == true){
			Ekor.Add(new ObjectUtils(_bentukDasar.PolygonizedEllipse(new Vector2(510, -172), 48, 16), new Color("#4E53B3"))); //pantat | toska
			Ekor.Add(new ObjectUtils(_bentukDasar.PolygonizedRectangle(555, -252, 28, 40), new Color("4c97ce"))); //-- batang_ekor | biru
			Ekor.Add(new ObjectUtils(_bentukDasar.PolygonizedRightTriangle(583, -212, -28, 32), new Color("4c97ce"))); //-- ujung_ekor_atas | biru
			Ekor.Add(new ObjectUtils(_bentukDasar.PolygonizedRightTriangle(583, -252, -28, -32), new Color("4c97ce"))); //-- ujung_ekor_bawah | biru
			Ekor.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(549, -196, 24, -40, 48), new Color("4c97ce"))); //-- triangle_ekor | biru
			Ekor.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(485, -204, 52, -60, -67), new Color("#4E53B3"))); //-- triangle_tulang_ekor| toska
		}
		else{
			Ekor.Add(new ObjectUtils(_bentukDasar.Elips(new Vector2(510, -172), 48, 16), new Color("fe9900"))); //pantat
			Ekor.Add(new ObjectUtils(_bentukDasar.PersegiPanjang(555, -252, 28, 40), new Color("fe9900"))); //-- batang_ekor
			Ekor.Add(new ObjectUtils(_bentukDasar.SegitigaSiku(583, -212, -28, 32), new Color("fe9900"))); //-- ujung_ekor_atas
			Ekor.Add(new ObjectUtils(_bentukDasar.SegitigaSiku(583, -252, -28, -32), new Color("fe9900"))); //-- ujung_ekor_bawah
			Ekor.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(549, -196, 24, -40, 48), new Color("fe9900"))); //-- triangle_ekor
			Ekor.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(485, -204, 52, -60, -67), new Color("fe9900"))); //-- triangle_tulang_ekor
		}
	}
	
	/// <summary>
	/// Jaranan Thek Parts : Badan
	/// </summary>
	public void InisialisasiBadan()
	{	
		if (EnableFill == true){
			Badan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(305, -214), 27), new Color("#4E53B3"))); //-- tengkorak_kepala | toska
			Badan.Add(new ObjectUtils(_bentukDasar.PolygonizedRightTriangle(322, -237, 13, 43), new Color("#4E53B3"))); //dagu | toska
			Badan.Add(new ObjectUtils(_bentukDasar.PolygonizedEllipse(new Vector2(291, -169), 27, 63), new Color("#4E53B3"))); //leher_belakang | toska
			Badan.Add(new ObjectUtils(_bentukDasar.PolygonizedEllipse(new Vector2(377, -189), 35, 85), new Color("#4E53B3")));  //badan_utama | toska
			Badan.Add(new ObjectUtils(_bentukDasar.PolygonizedEllipse(new Vector2(472, -218), 20, 55), new Color("#4E53B3"))); // pantat | toska
			Badan.Add(new ObjectUtils(_bentukDasar.PolygonizedEllipse(new Vector2(336, -132), 65, 40), new Color("#4E53B3"))); //Leher | toska
			Badan.Add(new ObjectUtils(_bentukDasar.PolygonizedEllipse(new Vector2(336, -114), 60, 20), new Color("#004aad"))); //aksesoris_Leher | biru tua
			Badan.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(276, -115, 120, 40, 0), new Color("#004aad"))); //-- aksesoris_Leher | biru tua
			Badan.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTrapezoid(240, -216, 35, 65, -15), new Color("#4E53B3"))); //Telinga | toska
			Badan.Add(new ObjectUtils(_bentukDasar.PolygonizedRightTrapezoid(335, -237, -45, -25, -38), new Color("#4E53B3"))); //moncong | toska
			Badan.Add(new ObjectUtils(_bentukDasar.PolygonizedRectangle(378, -272, 92, 80), new Color("#4E53B3"))); //badan | toska
			Badan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(300, -214), 10), new Color("#ffffff"))); //-- kornea_mata | putih
			Badan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(300, -214), 6), new Color("#4d1a26"))); //-- kornea_mata | coklat
			Badan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(300, -214), 3), new Color("#000000"))); //-- kornea_mata | hitam
			Badan.Add(new ObjectUtils(_bentukDasar.PolygonizedRightTriangle(420, -193, 33, -80), new Color("#004aad"))); //-- aksesoris tempat duduk | biru tua
			Badan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(336, -114), 8), new Color("#fce911"))); //aksesoris_Leher | kuning
			Badan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(366, -114), 8), new Color("#fce911"))); //aksesoris_Leher | kuning
			Badan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(306, -114), 8), new Color("#fce911"))); //aksesoris_Leher | kuning
		}
		else{
			Badan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(305, -214), 27), new Color("#fe9900"))); //-- tengkorak_kepala
			Badan.Add(new ObjectUtils(_bentukDasar.SegitigaSiku(322, -237, 13, 43), new Color("#fe9900"))); //-- dagu
			Badan.Add(new ObjectUtils(_bentukDasar.Elips(new Vector2(291, -169), 27, 63), new Color("#fe9900")));
			Badan.Add(new ObjectUtils(_bentukDasar.Elips(new Vector2(377, -189), 35, 85), new Color("#fe9900"))); 
			Badan.Add(new ObjectUtils(_bentukDasar.Elips(new Vector2(472, -218), 20, 55), new Color("#fe9900")));
			Badan.Add(new ObjectUtils(_bentukDasar.Elips(new Vector2(336, -132), 65, 40), new Color("#fe9900"))); //leher
			Badan.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(240, -216, 35, 65, -15), new Color("#fe9900"))); //telinga
			Badan.Add(new ObjectUtils(_bentukDasar.TrapesiumSiku(335, -237, -45, -25, -38), new Color("#fe9900"))); //moncong
			Badan.Add(new ObjectUtils(_bentukDasar.PersegiPanjang(378, -272, 92, 80), new Color("#fe9900"))); //badan
			Badan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(300, -214), 10), new Color("#ffffff"))); //-- kornea_mata | putih
			Badan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(300, -214), 6), new Color("#4d1a26"))); //-- kornea_mata | coklat
			Badan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(300, -214), 3), new Color("#000000"))); //-- kornea_mata | hitam
		}
	}
	
	private void UpdateAnimasi(float delta){
		_rotationAngle = Mathf.Sin(_animationTime * AnimationSpeed) * MaxRotation;
		_verticalOffset = Mathf.Sin(_animationTime * AnimationSpeed * 1.5f) * VerticalRange;
	}
	
	private void ApplyAnimationTransform(ref System.Numerics.Matrix4x4 matrix)
	{
		_transformasi.Translation(ref matrix, -_center.X, -_center.Y);	// Translasi objek ke titik pusat
		_transformasi.RotationClockwise(ref matrix, _rotationAngle, Vector2.Zero); // Rotasi objek
		_transformasi.Translation(ref matrix, 0, -_verticalOffset); // Pergerakan vertikal
		_transformasi.Translation(ref matrix, _center.X, _center.Y); // Kembalikan objek ke posisi aslinya
	}
}
