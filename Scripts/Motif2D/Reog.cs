namespace Godot.Motif2D;

using Godot;
using System;
using Godot.Core;
using Godot.Utils;
using System.Collections.Generic;

public partial class Reog : Node2D
{
	private BentukDasar _bentukDasar = new BentukDasar();
	private TransformasiFast _transformasi = new TransformasiFast();
	
	public bool EnableFill { get; set; } = false;
	public bool EnableAnimation { get; set; } = false;
	
	private Vector2 _center = new Vector2();
	
	private List<ObjectUtils> ReogCrown = new List<ObjectUtils>();
	private List<ObjectUtils> ReogHeads = new List<ObjectUtils>();
	private List<ObjectUtils> ReogBarongan = new List<ObjectUtils>();
	private List<ObjectUtils> ReogCaplokan = new List<ObjectUtils>();
	private List<ObjectUtils> DadakMerak = new List<ObjectUtils>();
	
	// Animation parameters
	public float AnimationSpeed { get; set; } = 1f; //** Dynamic Value
	public float VerticalRange { get; set; } = 50f; //** Dynamic Value
	public float MaxRotation { get; set; } = Mathf.Pi / 30f; //** Dynamic Value
	
	private float _rotationAngle = 0f;
	private float _verticalOffset = 0f;
	private float _animationTime = 0f;
	
	public override void _Ready()
	{
		int axis = (int)Math.Ceiling(DisplayServer.WindowGetSize().X / 2.0);  // Tengah sumbu X
		int ordinat = (int)Math.Ceiling(DisplayServer.WindowGetSize().Y / 2.0);  // Tengah sumbu Y

		_center.X = axis + 0;
		_center.Y = ordinat - (0);
		
		ScreenUtils.Initialize(GetViewport());

		InisialisasiReogCrown();
		InisialisasiReogHeads();
		InisialisasiReogBarongan();
		InisialisasiReogCaplokan();
		InisialisasiDadakMerak();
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
		//Objek : Jaranan Thek
		System.Numerics.Matrix4x4 transformMatrix = System.Numerics.Matrix4x4.Identity;

		if (EnableAnimation)
		{
			ApplyAnimationTransform(ref transformMatrix);
		}
		
		DrawReog(transformMatrix);
	}

	private void DrawReog(System.Numerics.Matrix4x4 transformMatrix){
		foreach (ObjectUtils component in ReogBarongan)
		{
			List<Vector2> transformedPoints = EnableAnimation
				? _transformasi.GetTransformPoint(transformMatrix, component.Bentuk)
				: component.Bentuk;
			if (EnableFill == true)
			{
				DrawColoredPolygon(transformedPoints.ToArray(), component.Warna); //Warna
			}
			else
			{
				//GraphicsUtils.PutPixelAll(this, transformedPoints, color: ColorUtils.ColorStorage(12));
				GraphicsUtils.PutPixelAll(this, transformedPoints, color: component.Warna);
			}
		}
		
		foreach (ObjectUtils component in ReogCrown)
		{
			List<Vector2> transformedPoints = EnableAnimation
				? _transformasi.GetTransformPoint(transformMatrix, component.Bentuk)
				: component.Bentuk;
			if (EnableFill == true)
			{
				//GraphicsUtils.PutPixelAll(this, transformedPoints, color: ColorUtils.ColorStorage(12));
				DrawColoredPolygon(transformedPoints.ToArray(), component.Warna); //Warna
			}
			else
			{
				//GraphicsUtils.PutPixelAll(this, transformedPoints, color: ColorUtils.ColorStorage(12));
				GraphicsUtils.PutPixelAll(this, transformedPoints, color: component.Warna);
			}
		}
		
		foreach (ObjectUtils component in ReogHeads)
		{
			List<Vector2> transformedPoints = EnableAnimation
				? _transformasi.GetTransformPoint(transformMatrix, component.Bentuk)
				: component.Bentuk;
			if (EnableFill == true)
			{
				DrawColoredPolygon(transformedPoints.ToArray(), component.Warna); //Warna
			}
			else
			{
				//GraphicsUtils.PutPixelAll(this, transformedPoints, color: ColorUtils.ColorStorage(12));
				GraphicsUtils.PutPixelAll(this, transformedPoints, color: component.Warna);
			}
		}
		
		foreach (ObjectUtils component in ReogCaplokan)
		{
			List<Vector2> transformedPoints = EnableAnimation
				? _transformasi.GetTransformPoint(transformMatrix, component.Bentuk)
				: component.Bentuk;
			if (EnableFill == true)
			{
				DrawColoredPolygon(transformedPoints.ToArray(), component.Warna); //Warna
			}
			else
			{
				//GraphicsUtils.PutPixelAll(this, transformedPoints, color: ColorUtils.ColorStorage(12));
				GraphicsUtils.PutPixelAll(this, transformedPoints, color: component.Warna);
			}
		}
		
		foreach (ObjectUtils component in DadakMerak)
		{
			List<Vector2> transformedPoints = EnableAnimation
				? _transformasi.GetTransformPoint(transformMatrix, component.Bentuk)
				: component.Bentuk;
			if (EnableFill == true)
			{
				DrawColoredPolygon(transformedPoints.ToArray(), component.Warna); //Warna
			}
			else
			{
				//GraphicsUtils.PutPixelAll(this, transformedPoints, color: ColorUtils.ColorStorage(12));
				GraphicsUtils.PutPixelAll(this, transformedPoints, color: component.Warna);
			}
		}
	}
	
	/// <summary>
	/// Reog Parts : Caplokan
	/// </summary>
	private void InisialisasiReogCaplokan(){
		if (EnableFill == true){
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(47, -43), 30), new Color("#f8c516"))); //-- daun_telinga_kanan | Kuning Cerah
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(-48, -43), 30), new Color("#f8c516"))); //-- daun_telinga_kiri | Kuning Cerah
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(-20, -78, 25, 40, -40), new Color("#ecbc18"))); //-- batang_hidung | Kuning Tua
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(-20, -78, 40, 17, 0), new Color("#d0221f"))); //-- hidung | Merah Tua
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(-34, -78, 50, 69, -24), new Color("#ecbc18"))); //-- celah_hidung_bawah | Kuning tua
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(-30, -42, 50, 60, 12), new Color("#ecbc18"))); //-- celah_hidung_atas | kuning tua
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(-20, -8, 10, 40, 12), new Color("#137ccf"))); //-- aksesoris_dahi | Biru
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(38, -94), 18), new Color("#ecbc18"))); //-- kumis_kanan | kuning tua
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(-38, -94), 18), new Color("#ecbc18"))); //-- kumis_kiri | kuning tua
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(-45, -102, 90, 15, 180), new Color("#d0221f"))); //-- rahang_atas | merah tua
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(-47, -112, 78, 94, 54), new Color("#f8c516"))); //-- rahang-bawah | kuning tua
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(-35, -112, 55, 71, 54), new Color("#ffffff"))); //-- mulut dan gigi_atas | kuning tua
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(-40, -160, 80, 6, 180), new Color("#f8c516"))); //-- dagu_atas | kuning cerah
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.PolygonizedEllipse(new Vector2(0, -169), 30, 10), new Color("#f8c516"))); //-- batok_ellipse | kuning cerah
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(-29, -154, 45, 58, -37), new Color("#f8c516"))); //-- tenggorokan | kuning cerah
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.PolygonizedRightTriangle(25, -154, -12, 28), new Color("#ffffff"))); //-- gigi_right (WHITE/YELLOW)
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.PolygonizedRightTriangle(-25, -154, 12, 28), new Color("#ffffff"))); //-- gigi_left (WHITE/YELLOW)
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.PersegiPanjang(-15, -154, 30, 8), new Color("#ffffff"))); //-- gigi_bawah (WHITE/YELLOW)
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.TrapesiumSiku(42, -28, -25, -35, -14), new Color("#000000"))); //-- mata kanan | Hitam
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.TrapesiumSiku(-42, -28, 25, 35, -14), new Color("#000000"))); //-- mata kiri | Hitam
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(29, -34), 5), new Color("#ff3131"))); //-- kornea_mata kanan | Hitam
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(-28, -34), 5), new Color("#ff3131"))); //-- kornea_mata kiri | Hitam
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.TrapesiumSiku(56, -55, 7, 12, 30), new Color("#fe9900"))); //-- telinga_kanan | jingga
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.TrapesiumSiku(-56, -55, -7, -12, 30), new Color("#fe9900"))); //-- telinga_kiri | jingga
		}
		else{
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(47, -43), 30), new Color("#fe9900"))); //-- daun_telinga_kanan
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(-48, -43), 30), new Color("#fe9900"))); //-- daun_telinga_kiri
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(-20, -78, 25, 40, -40), new Color("#fe9900"))); //-- batang_hidung
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(-20, -78, 40, 17, 0), new Color("#fe9900"))); //-- hidung
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(-34, -78, 50, 69, -24), new Color("#fe9900"))); //-- celah_hidung_bawah
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(-30, -42, 50, 60, 12), new Color("#fe9900"))); //-- celah_hidung_atas
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(-20, -8, 10, 40, 12), new Color("#fe9900"))); //-- aksesoris_dahi
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(38, -94), 18), new Color("#fe9900"))); //-- kumis_kanan
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(-38, -94), 18), new Color("#fe9900"))); //-- kumis_kiri
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(-45, -102, 90, 15, 180), new Color("#fe9900"))); //-- rahang_atas
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(-47, -112, 78, 94, 54), new Color("#fe9900"))); //-- rahang-bawah
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(-35, -112, 55, 71, 54), new Color("#fe9900"))); //-- mulut
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(-40, -160, 80, 6, 180), new Color("#fe9900"))); //-- dagu_atas
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.Elips(new Vector2(0, -169), 30, 10), new Color("#fe9900"))); //-- batok_ellipse
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(-29, -154, 45, 58, -37), new Color("#fe9900"))); //-- tenggorokan
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.SegitigaSiku(25, -154, -12, 28), new Color("#fe9900"))); //-- gigi_right (WHITE/YELLOW)
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.SegitigaSiku(-25, -154, 12, 28), new Color("#fe9900"))); //-- gigi_left (WHITE/YELLOW)
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.PersegiPanjang(-15, -154, 30, 8), new Color("#fe9900"))); //-- gigi_bawah (WHITE/YELLOW)
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.TrapesiumSiku(42, -28, -25, -35, -14), new Color("#fe9900"))); //-- mata kanan
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.TrapesiumSiku(-42, -28, 25, 35, -14), new Color("#fe9900"))); //-- mata kiri
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.TrapesiumSiku(56, -55, 7, 12, 30), new Color("#fe9900"))); //-- telinga_kanan
			ReogCaplokan.Add(new ObjectUtils(_bentukDasar.TrapesiumSiku(-56, -55, -7, -12, 30), new Color("#fe9900"))); //-- telinga_kiri
		}
	}

	/// <summary>
	/// Reog Parts : Dadak Merak
	/// </summary>
	private void InisialisasiDadakMerak(){
		if (EnableFill == true){
			DadakMerak.Add(new ObjectUtils(_bentukDasar.PolygonizedEllipse(new Vector2(0, 80), 20, 40), new Color("#ffffff"))); //-- body_merak
			DadakMerak.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(0, 110, 150, 30, 20), new Color("#ffffff"))); //-- sayap_kanan // < ---------------- ini Fix!
			DadakMerak.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(-150, 110, 150, 30, -20), new Color("#ffffff"))); //-- sayap_kiri // < ---------------- ini Fix!
			DadakMerak.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(-120, 85, 240, 30, 0), new Color("#ffffff"))); //-- bagian_bawah_merak // < ---------------- ini Fix!
			DadakMerak.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(-10, 150, 20, 80, 0), new Color("#ffffff"))); //-- leher // < ---------------- ini Fix!
			DadakMerak.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(20, 200, 20, 60, 90), new Color("#ffffff"))); //-- paruh // < ---------------- ini Fix!
			DadakMerak.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(0, 168), 18), new Color("#ffffff"))); //-- kepala
		}
		else{
			DadakMerak.Add(new ObjectUtils(_bentukDasar.Elips(new Vector2(0, 80), 20, 40), new Color("#fe9900"))); //-- body_merak
			DadakMerak.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(0, 110, 150, 30, 20), new Color("#fe9900"))); //-- sayap_kanan
			DadakMerak.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(-150, 110, 150, 30, -20), new Color("#fe9900"))); //-- sayap_kiri
			DadakMerak.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(-120, 85, 240, 30, 0), new Color("#fe9900"))); //-- bagian_bawah_merak
			DadakMerak.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(-10, 150, 20, 80, 0), new Color("#fe9900"))); //-- leher
			DadakMerak.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(20, 200, 20, 60, 90), new Color("#fe9900"))); //-- paruh
			DadakMerak.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(0, 168), 18), new Color("#fe9900"))); //-- kepala
		}
	}

	/// <summary>
	/// Reog Parts : Barongan
	/// </summary>
	private void InisialisasiReogBarongan(){
		if (EnableFill == true){
			// SegitigaSamaKaki_Middle_Lvl_1
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(-29, 280, 58, 40, 180), new Color("#0b8d3b"))); //-- SegitigaSamaKaki_Middle_Lvl_1

			// SegitigaSamaKaki_Right_Lvl_1
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(47, 267, 58, 40, 160), new Color("#0b8d3b"))); //-- SegitigaSamaKaki_Right_Lvl_1
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(110, 236, 58, 40, 147), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(165, 190, 58, 40, 131), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(203, 133, 58, 40, 117), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(225, 60, 58, 40, 94), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(227, -15, 58, 40, 81), new Color("#0b8d3b")));

			// SegitigaSamaKaki_Left_Lvl_1
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(-102, 267, 58, 40, -160), new Color("#0b8d3b"))); //-- SegitigaSamaKaki_Left_Lvl_1
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(-165, 236, 58, 40, -147), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(-220, 190, 58, 40, -131), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(-258, 133, 58, 40, -117), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(-280, 60, 58, 40, -94), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(-282, -15, 58, 40, -81), new Color("#0b8d3b")));
			
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(0, 0), 230), new Color("#7ed957"))); //-- Level 1 - Circle

			//// Circle_Lvl_1 - Kelopak
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(0, 230), 29), new Color("#0b8d3b"))); //-- Circle_Lvl_1 - Kelopak
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(65, 220), 29), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(-65, 220), 29), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(123, 195), 29), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(-123, 195), 29), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(171, 152), 29), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(-171, 152), 29), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(205, 100), 29), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(-205, 100), 29), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(225, 37), 29), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(-225, 37), 29), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(227, -30), 29), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(-227, -30), 29), new Color("#0b8d3b")));
//
			//// Circle_Lvl_1
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(0, 230), 20), new Color("#f8c516"))); //-- Circle_Lvl_1
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(65, 220), 20), new Color("#f8c516")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(-65, 220), 20), new Color("#f8c516")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(123, 195), 20), new Color("#f8c516")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(-123, 195), 20), new Color("#f8c516")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(171, 152), 20), new Color("#f8c516")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(-171, 152), 20), new Color("#f8c516")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(205, 100), 20), new Color("#f8c516")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(-205, 100), 20), new Color("#f8c516")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(225, 37), 20), new Color("#f8c516")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(-225, 37), 20), new Color("#f8c516")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(227, -30), 20), new Color("#f8c516")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(-227, -30), 20), new Color("#f8c516")));
//
			//// Circle_Lvl_1 - Inti
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(0, 230), 10), new Color("#137ccf"))); //-- Circle_Lvl_1 - Inti
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(65, 220), 10), new Color("#137ccf")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(-65, 220), 10), new Color("#137ccf")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(123, 195), 10), new Color("#137ccf")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(-123, 195), 10), new Color("#137ccf")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(171, 152), 10), new Color("#137ccf")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(-171, 152), 10), new Color("#137ccf")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(205, 100), 10), new Color("#137ccf")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(-205, 100), 10), new Color("#137ccf")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(225, 37), 10), new Color("#137ccf")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(-225, 37), 10), new Color("#137ccf")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(227, -30), 10), new Color("#137ccf")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(-227, -30), 10), new Color("#137ccf")));

			// SegitigaSamaKaki_Middle_Lvl_2
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(-20, 200, 40, 30, 180), new Color("#0b8d3b"))); //-- SegitigaSamaKaki_Middle_Lvl_2

			// SegitigaSamaKaki_Right_Lvl_2
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(39, 187, 40, 30, 160), new Color("#0b8d3b"))); //-- SegitigaSamaKaki_Right_Lvl_2
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(87, 162, 38, 30, 140), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(123, 125, 36, 30, 130), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(155, 82, 34, 30, 117), new Color("#0b8d3b")));

			// SegitigaSamaKaki_Left_Lvl_2
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(-77, 187, 40, 30, -160), new Color("#0b8d3b"))); //-- SegitigaSamaKaki_Left_Lvl_2
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(-125, 162, 38, 30, -140), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(-158, 125, 36, 30, -130), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(-190, 82, 34, 30, -117), new Color("#0b8d3b")));

			//// Circle_Lvl_2 - Kelopak
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(0, 168), 20), new Color("#0b8d3b"))); //-- Circle_Lvl_2 - Kelopak
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(53, 158), 20), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(-53, 158), 20), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(95, 135), 19), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(-95, 135), 19), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(128, 100), 18), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(-128, 100), 18), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(157, 60), 17), new Color("#0b8d3b")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(-157, 60), 17), new Color("#0b8d3b")));
//
			//// Circle_Lvl_2 - Inti
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(0, 168), 10), new Color("#f8c516"))); //-- Circle_Lvl_2 - Inti
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(53, 158), 10), new Color("#f8c516")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(-53, 158), 10), new Color("#f8c516")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(95, 135), 9), new Color("#f8c516")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(-95, 135), 9), new Color("#f8c516")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(128, 100), 8), new Color("#f8c516")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(-128, 100), 8), new Color("#f8c516")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(157, 60), 7), new Color("#f8c516")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(-157, 60), 7), new Color("#f8c516")));
		}
		else{
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(0, 0), 230), new Color("#fe9900"))); //-- Level 1 - Circle

			// Circle_Lvl_1 - Kelopak
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(0, 230), 29), new Color("#fe9900"))); //-- Circle_Lvl_1 - Kelopak
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(65, 220), 29), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(-65, 220), 29), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(123, 195), 29), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(-123, 195), 29), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(171, 152), 29), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(-171, 152), 29), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(205, 100), 29), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(-205, 100), 29), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(225, 37), 29), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(-225, 37), 29), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(227, -30), 29), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(-227, -30), 29), new Color("#fe9900")));

			// Circle_Lvl_1
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(0, 230), 20), new Color("#fe9900"))); //-- Circle_Lvl_1
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(65, 220), 20), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(-65, 220), 20), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(123, 195), 20), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(-123, 195), 20), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(171, 152), 20), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(-171, 152), 20), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(205, 100), 20), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(-205, 100), 20), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(225, 37), 20), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(-225, 37), 20), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(227, -30), 20), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(-227, -30), 20), new Color("#fe9900")));

			// Circle_Lvl_1 - Inti
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(0, 230), 10), new Color("#fe9900"))); //-- Circle_Lvl_1 - Inti
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(65, 220), 10), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(-65, 220), 10), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(123, 195), 10), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(-123, 195), 10), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(171, 152), 10), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(-171, 152), 10), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(205, 100), 10), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(-205, 100), 10), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(225, 37), 10), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(-225, 37), 10), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(227, -30), 10), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(-227, -30), 10), new Color("#fe9900")));

			// SegitigaSamaKaki_Middle_Lvl_1
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(-29, 280, 58, 40, 180), new Color("#fe9900"))); //-- SegitigaSamaKaki_Middle_Lvl_1

			// SegitigaSamaKaki_Right_Lvl_1
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(47, 267, 58, 40, 160), new Color("#fe9900"))); //-- SegitigaSamaKaki_Right_Lvl_1
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(110, 236, 58, 40, 147), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(165, 190, 58, 40, 131), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(203, 133, 58, 40, 117), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(225, 60, 58, 40, 94), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(227, -15, 58, 40, 81), new Color("#fe9900")));

			// SegitigaSamaKaki_Left_Lvl_1
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(-102, 267, 58, 40, -160), new Color("#fe9900"))); //-- SegitigaSamaKaki_Left_Lvl_1
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(-165, 236, 58, 40, -147), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(-220, 190, 58, 40, -131), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(-258, 133, 58, 40, -117), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(-280, 60, 58, 40, -94), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(-282, -15, 58, 40, -81), new Color("#fe9900")));

			// SegitigaSamaKaki_Middle_Lvl_2
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(-20, 200, 40, 30, 180), new Color("#fe9900"))); //-- SegitigaSamaKaki_Middle_Lvl_2

			// SegitigaSamaKaki_Right_Lvl_2
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(39, 187, 40, 30, 160), new Color("#fe9900"))); //-- SegitigaSamaKaki_Right_Lvl_2
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(87, 162, 38, 30, 140), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(123, 125, 36, 30, 130), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(155, 82, 34, 30, 117), new Color("#fe9900")));

			// SegitigaSamaKaki_Left_Lvl_2
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(-77, 187, 40, 30, -160), new Color("#fe9900"))); //-- SegitigaSamaKaki_Left_Lvl_2
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(-125, 162, 38, 30, -140), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(-158, 125, 36, 30, -130), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(-190, 82, 34, 30, -117), new Color("#fe9900")));

			// Circle_Lvl_2 - Kelopak
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(0, 168), 20), new Color("#fe9900"))); //-- Circle_Lvl_2 - Kelopak
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(53, 158), 20), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(-53, 158), 20), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(95, 135), 19), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(-95, 135), 19), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(128, 100), 18), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(-128, 100), 18), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(157, 60), 17), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(-157, 60), 17), new Color("#fe9900")));

			// Circle_Lvl_2 - Inti
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(0, 168), 10), new Color("#fe9900"))); //-- Circle_Lvl_2 - Inti
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(53, 158), 10), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(-53, 158), 10), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(95, 135), 9), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(-95, 135), 9), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(128, 100), 8), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(-128, 100), 8), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(157, 60), 7), new Color("#fe9900")));
			ReogBarongan.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(-157, 60), 7), new Color("#fe9900")));
		}
	}
	
	/// <summary>
	/// Reog Parts : Heads
	/// </summary>
	private void InisialisasiReogHeads(){
		if (EnableFill == true){
			ReogHeads.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(0, -48), 100), new Color("#fe9900"))); //-- batok_circle | jingga
			ReogHeads.Add(new ObjectUtils(_bentukDasar.PolygonizedEllipse(new Vector2(0, 0), 80, 50), new Color("#fe9900"))); //-- batok_ellipse | jingga
			ReogHeads.Add(new ObjectUtils(_bentukDasar.TrapesiumSiku(57, -165, 20, 53, 82), new Color("#fe9900"))); //-- hair_right_bottom | jingga
			ReogHeads.Add(new ObjectUtils(_bentukDasar.TrapesiumSiku(-57, -165, -20, -53, 82), new Color("#fe9900"))); //-- hair_left_bottom | jingga
			ReogHeads.Add(new ObjectUtils(_bentukDasar.TrapesiumSiku(57, -83, 53, 20, 98), new Color("#fe9900"))); //-- hair_right_top | jingga
			ReogHeads.Add(new ObjectUtils(_bentukDasar.TrapesiumSiku(-57, -83, -53, -20, 98), new Color("#fe9900"))); //-- hair_left_top | jinggga
			ReogHeads.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(0, -123), 57), new Color("#ecbc18"))); //-- rahang | Kuning Tua
			ReogHeads.Add(new ObjectUtils(_bentukDasar.PersegiPanjang(-57, -130, 114, 122), new Color("#f8c516"))); //-- wajah (surface) | Kuning cerah
			ReogHeads.Add(new ObjectUtils(_bentukDasar.PersegiPanjang(-57, -27, 114, 31), new Color("#ecbc18"))); //-- dahi (surface) | Kuning tua
		}
		else{
			ReogHeads.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(0, -48), 100), new Color("#fe9900"))); //-- batok_circle
			ReogHeads.Add(new ObjectUtils(_bentukDasar.Elips(new Vector2(0, 0), 80, 50), new Color("#fe9900"))); //-- batok_ellipse
			ReogHeads.Add(new ObjectUtils(_bentukDasar.TrapesiumSiku(57, -165, 20, 53, 82), new Color("#fe9900"))); //-- hair_right_bottom
			ReogHeads.Add(new ObjectUtils(_bentukDasar.TrapesiumSiku(-57, -165, -20, -53, 82), new Color("#fe9900"))); //-- hair_left_bottom
			ReogHeads.Add(new ObjectUtils(_bentukDasar.TrapesiumSiku(57, -83, 53, 20, 98), new Color("#fe9900"))); //-- hair_right_top
			ReogHeads.Add(new ObjectUtils(_bentukDasar.TrapesiumSiku(-57, -83, -53, -20, 98), new Color("#fe9900"))); //-- hair_left_top
			ReogHeads.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(0, -123), 57), new Color("#fe9900"))); //-- rahang
			ReogHeads.Add(new ObjectUtils(_bentukDasar.PersegiPanjang(-57, -130, 114, 122), new Color("#fe9900"))); //-- wajah (surface)
			ReogHeads.Add(new ObjectUtils(_bentukDasar.PersegiPanjang(-57, -27, 114, 31), new Color("#fe9900"))); //-- dahi (surface)
		}
	}
	
	/// <summary>
	/// Reog Parts : Crown
	/// </summary>
	private void InisialisasiReogCrown(){
		if (EnableFill == true){
			ReogCrown.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(0, -40), 165), new Color("#d0221f"))); // Ring_XL | Merah Tua
			ReogCrown.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(0, -40), 140), new Color("#ff3131"))); // Ring_L | Merah Terang
			ReogCrown.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(-239, -62, 400, 480, 60), new Color("#d0221f"))); //-- sayap | Merah Tua
			ReogCrown.Add(new ObjectUtils(_bentukDasar.PolygonizedRightTriangle(200, -122, -200, -50), new Color("#ff3131"))); //-- ekor_sayap_kanan | Merah Teran
			ReogCrown.Add(new ObjectUtils(_bentukDasar.PolygonizedRightTriangle(-200, -122, 200, -50), new Color("#ff3131"))); //-- ekor_sayap_kiri | Merah Teran
			ReogCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(-40, 10, 80, -110, 180), new Color("#fe9900"))); //-- pita_dahi
			ReogCrown.Add(new ObjectUtils(_bentukDasar.PolygonizedEllipse(new Vector2(0, 118), 40, 7), new Color("#fe9900"))); //-- penutup_pita_dahi
			ReogCrown.Add(new ObjectUtils(_bentukDasar.Persegi(-48, -274, 94), new Color("#d0221f"))); //-- celana
			ReogCrown.Add(new ObjectUtils(_bentukDasar.PersegiPanjang(-24, -274, 47, 94), new Color("#fe9900"))); //-- motif_celana_1
			ReogCrown.Add(new ObjectUtils(_bentukDasar.PersegiPanjang(-12, -274, 22, 94), new Color("#fe9900"))); //-- motif_celana_2
			ReogCrown.Add(new ObjectUtils(_bentukDasar.TrapesiumSiku(160, -204, -20, -53, 82), new Color("#fe9900"))); //-- sayap_ekor_right | Jingga
			ReogCrown.Add(new ObjectUtils(_bentukDasar.TrapesiumSiku(-160, -204, 20, 53, 82), new Color("#fe9900"))); //-- sayap_ekor_left | Jingga
		}
		else{
			ReogCrown.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(0, -40), 165), new Color("#fe9900"))); // Ring_XL
			ReogCrown.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(0, -40), 140), new Color("#fe9900"))); // Ring_L
			ReogCrown.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(-239, -62, 400, 480, 60), new Color("#fe9900"))); //-- sayap
			ReogCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSiku(200, -122, -200, -50), new Color("#fe9900"))); //-- ekor_sayap_kanan
			ReogCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSiku(-200, -122, 200, -50), new Color("#fe9900"))); //-- ekor_sayap_kiri
			ReogCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(-40, 10, 80, -110, 180), new Color("#fe9900"))); //-- pita_dahi
			ReogCrown.Add(new ObjectUtils(_bentukDasar.Elips(new Vector2(0, 118), 40, 7), new Color("#fe9900"))); //-- penutup_pita_dahi
			ReogCrown.Add(new ObjectUtils(_bentukDasar.Persegi(-48, -274, 94), new Color("#fe9900"))); //-- celana
			ReogCrown.Add(new ObjectUtils(_bentukDasar.PersegiPanjang(-24, -274, 47, 94), new Color("#fe9900"))); //-- motif_celana_1
			ReogCrown.Add(new ObjectUtils(_bentukDasar.PersegiPanjang(-12, -274, 22, 94), new Color("#fe9900"))); //-- motif_celana_2
			ReogCrown.Add(new ObjectUtils(_bentukDasar.TrapesiumSiku(160, -204, -20, -53, 82), new Color("#fe9900"))); //-- sayap_ekor_right
			ReogCrown.Add(new ObjectUtils(_bentukDasar.TrapesiumSiku(-160, -204, 20, 53, 82), new Color("#fe9900"))); //-- sayap_ekor_left
		}
	}
	
	private void UpdateAnimasi(float delta){
		_rotationAngle = Mathf.Sin(_animationTime * AnimationSpeed) * MaxRotation;
		_verticalOffset = Mathf.Sin(_animationTime * AnimationSpeed * 1.5f) * VerticalRange;
	}
	
	private void ApplyAnimationTransform(ref System.Numerics.Matrix4x4 matrix)
	{
		_transformasi.Translation(ref matrix, -_center.X, -_center.Y); //mindahin 0,0
		_transformasi.RotationClockwise(ref matrix, _rotationAngle, Vector2.Zero); //utama
		_transformasi.Translation(ref matrix, 0, -_verticalOffset); //utama
		_transformasi.Translation(ref matrix, _center.X, _center.Y);
	}
	
	//public void ReogCaplokan()
	//{
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(47, -43), 30)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(4)); //-- daun_telinga_kanan
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(-48, -43), 30)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(4)); //-- daun_telinga_kiri
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.TrapesiumSamaKaki(-20, -78, 25, 40, -40)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(4)); //-- batang_hidung
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(-20, -78, 40, 17, 0)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(4)); //-- hidung
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.TrapesiumSamaKaki(-34, -78, 50, 69, -24)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(4)); //-- celah_hidung_bawah
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.TrapesiumSamaKaki(-30, -42, 50, 60, 12)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(4)); //-- celah_hidung_atas
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.TrapesiumSamaKaki(-20, -8, 10, 40, 12)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(4)); //-- aksesoris_dahi
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(38, -94), 18)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(4)); //-- kumis_kanan
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(-38, -94), 18)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(4)); //-- kumis_kiri
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(-45, -102, 90, 15, 180)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(4)); //-- rahang_atas
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.TrapesiumSamaKaki(-47, -112, 78, 94, 54)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(4)); //-- rahang-bawah	
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.TrapesiumSamaKaki(-35, -112, 55, 71, 54)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(4)); //-- mulut
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(-40, -160, 80, 6, 180)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(4)); //-- dagu_atas
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Elips(new Vector2(0, -169), 30, 10)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(4)); //-- batok_ellipse
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.TrapesiumSamaKaki(-29, -154, 45, 58, -37)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(4)); //-- tenggorokan
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSiku(25, -154, -12, 28)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(4)); //-- gigi_right (WHITE/YELLOW)
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSiku(-25, -154, 12, 28)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(4)); //-- gigi_left (WHITE/YELLOW)
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.PersegiPanjang(-15, -154, 30, 8)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(4)); //-- gigi_bawah (WHITE/YELLOW)
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.TrapesiumSiku(42, -28, -25, -35, -14)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(4)); //-- mata kanan
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.TrapesiumSiku(-42, -28, 25, 35, -14)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(4)); //-- mata kiri
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.TrapesiumSiku(56, -55, 7, 12, 30)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(4)); //-- telinga_kanan
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.TrapesiumSiku(-56, -55, -7, -12, 30)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(4)); //-- telinga_kiri
	//}
	
	//public void DadakMerak()
	//{
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Elips(new Vector2(0, 80), 20, 40)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(6)); //-- body_merak
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(0, 110, 150, 30, 20)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(6)); //-- sayap_kanan
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(-150, 110, 150, 30, -20)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(6)); //-- sayap_kiri	
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(-120, 85, 240, 30, 0)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(6)); //-- bagian_bawah_merak	
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(-10, 150, 20, 80, 0)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(6)); //-- leher
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(20, 200, 20, 60, 90)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(6)); //-- paruh
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(0, 168), 18)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(6)); //-- kepala
	//}	

	//public void ReogBarongan()
	//{
		///// <summary>
		///// Barongan : Level 1
		///// </summary>
		//
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(0, 0), 230)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		////GraphicsUtils.PutPixelAll(this, _bentukDasar.Lingkaran(new Vector2(0, 0), 180)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //-- off	
		//
		///// -- Circle_Lvl_1 - Kelopak
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(0, 230), 29)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(65, 220), 29)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(-65, 220), 29)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(123, 195), 29)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(-123, 195), 29)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(171, 152), 29)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(-171, 152), 29)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(205, 100), 29)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(-205, 100), 29)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(225, 37), 29)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(-225, 37), 29)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(227, -30), 29)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(-227, -30), 29)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//
		//// -- Circle_Lvl_1
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(0, 230), 20)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(65, 220), 20)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(-65, 220), 20)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(123, 195), 20)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(-123, 195), 20)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(171, 152), 20)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(-171, 152), 20)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(205, 100), 20)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(-205, 100), 20)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(225, 37), 20)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(-225, 37), 20)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(227, -30), 20)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(-227, -30), 20)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//
		//// -- Circle_Lvl_1 - Inti
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(0, 230), 10)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //-- yang ini coba
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(65, 220), 10)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(-65, 220), 10)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(123, 195), 10)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(-123, 195), 10)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(171, 152), 10)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(-171, 152), 10)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(205, 100), 10)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(-205, 100), 10)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(225, 37), 10)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(-225, 37), 10)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(227, -30), 10)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(-227, -30), 10)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//
		////SegitigaSamaKaki_Middle_Lvl_1
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(-29, 280, 58, 40, 180)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--	
		//
		////SegitigaSamaKaki_Right_Lvl_1
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(47, 267, 58, 40, 160)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(110, 236, 58, 40, 147)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(165, 190, 58, 40, 131)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(203, 133, 58, 40, 117)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(225, 60, 58, 40, 94)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(227, -15, 58, 40, 81)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//
		//// SegitigaSamaKaki_Left_Lvl_1
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(-102, 267, 58, 40, -160)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(-165, 236, 58, 40, -147)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(-220, 190, 58, 40, -131)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(-258, 133, 58, 40, -117)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(-280, 60, 58, 40, -94)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(-282, -15, 58, 40, -81)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//
		///// <summary>
		///// Barongan : Level 2
		///// </summary>
		////SegitigaSamaKaki_Middle_Lvl_2
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(-20, 200, 40, 30, 180)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--		
		//
		////SegitigaSamaKaki_Right_Lvl_2
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(39, 187, 40, 30, 160)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(87, 162, 38, 30, 140)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(123, 125, 36, 30, 130)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(155, 82, 34, 30, 117)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
//
		////SegitigaSamaKaki_Left_Lvl_2
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(-77, 187, 40, 30, -160)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(-125, 162, 38, 30, -140)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(-158, 125, 36, 30, -130)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(-190, 82, 34, 30, -117)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//
		//// -- Circle_Lvl_2 - Kelopak
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(0, 168), 20)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(53, 158), 20)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(-53, 158), 20)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(95, 135), 19)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(-95, 135), 19)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(128, 100), 18)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(-128, 100), 18)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(157, 60), 17)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(-157, 60), 17)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//
		//// -- Circle_Lvl_2 - Inti
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(0, 168), 10)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(53, 158), 10)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(-53, 158), 10)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(95, 135), 9)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(-95, 135), 9)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(128, 100), 8)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(-128, 100), 8)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(157, 60), 7)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10)); //--
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(-157, 60), 7)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(10));
	//}
	
	//public void ReogHeads()
	//{
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(0, -48), 100)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(11)); //-- batok_circle
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Elips(new Vector2(0, 0), 80, 50)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(11)); //-- batok_ellipse
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.TrapesiumSiku(57, -165, 20, 53, 82)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(11)); //-- hair_right_bottom
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.TrapesiumSiku(-57, -165, -20, -53, 82)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(11)); //-- hair_left_bottom
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.TrapesiumSiku(57, -83, 53, 20, 98)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(11)); //-- hair_right_top
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.TrapesiumSiku(-57, -83, -53, -20, 98)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(11)); //-- hair_left_top
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(0, -123), 57)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(11)); //-- rahang
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.PersegiPanjang(-57, -130, 114, 122)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(11)); //-- wajah (surface)
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.PersegiPanjang(-57, -27, 114, 31)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(11)); //-- dahi (surface)
	//}
	
	//public void ReogCrown()
	//{
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(0, -40), 165)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(5)); //Ring_XL
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Lingkaran(new Vector2(0, -40), 140)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(5)); //Ring_L
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.TrapesiumSamaKaki(-239, -62, 400, 480, 60)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(5)); //-- sayap
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSiku(200, -122, -200, -50)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(5)); //-- ekor_sayap_kanan
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSiku(-200, -122, 200, -50)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(5)); //-- ekor_sayap_kiri
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.SegitigaSamaKaki(-40, 10, 80, -110, 180)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(5)); //-- pita_dahi
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Elips(new Vector2(0, 118), 40, 7)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(5)); //-- penutup_pita_dahi
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.Persegi(-48, -274, 94)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(5)); //-- celana
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.PersegiPanjang(-24, -274, 47, 94)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(5)); //-- motif_celana_1
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.PersegiPanjang(-12, -274, 22, 94)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(5)); //-- motif_celana_2
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.TrapesiumSiku(160, -204, -20, -53, 82)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(5)); //-- sayap_ekor_right
		//GraphicsUtils.PutPixelAll(this, (_bentukDasar.TrapesiumSiku(-160, -204, 20, 53, 82)), GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(5)); //-- sayap_ekor_left
	//}
}
