namespace Godot.Motif2D;

using Godot;
using System;
using Godot.Core;
using Godot.Utils;
using System.Collections.Generic;

public partial class Klana : Node2D
{
	private BentukDasar _bentukDasar = new BentukDasar();
	private TransformasiFast _transformasi = new TransformasiFast();
	
	public bool EnableFill { get; set; } = false;
	public bool EnableAnimation { get; set; } = false;
	
	private Vector2 _center = new Vector2();
	
	private List<ObjectUtils> KlanaFaces = new List<ObjectUtils>();
	private List<ObjectUtils> KlanaCrown = new List<ObjectUtils>();
	
	// Animation parameters
	public float AnimationSpeed { get; set; } = 1f; //** Dynamic Value
	public float VerticalRange { get; set; } = 50f; //** Dynamic Value
	public float MaxRotation { get; set; } = Mathf.Pi / 30f; //** Dynamic Value Rotation
	public float ScalingSpeed { get; set; } = 1f; // Speed of scaling animation
	public float MaxScale { get; set; } = 1.3f; // Maximum scale factor

	private float _rotationAngle = 0f;
	private float _verticalOffset = 0f;
	private float _scaleFactor = 1f; // Initial scale factor (normal size)
	private float _animationTime = 0f;
	
	public override void _Ready()
	{
		int axis = (int)Math.Ceiling(DisplayServer.WindowGetSize().X / 2.0);  // Tengah sumbu X
		int ordinat = (int)Math.Ceiling(DisplayServer.WindowGetSize().Y / 2.0);  // Tengah sumbu Y

		_center.X = axis + 424;
		_center.Y = ordinat - (-232);
		
		ScreenUtils.Initialize(GetViewport());

		InisialisasiKlanaCrown();
		InisialisasiKlanaFaces();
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
		
		DrawKlana(transformMatrix);
	}
	
	private void DrawKlana(System.Numerics.Matrix4x4 transformMatrix){
		foreach (ObjectUtils component in KlanaCrown)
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
		
		foreach (ObjectUtils component in KlanaFaces)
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
	}
	
	/// <summary>
	/// Klana Sewandono Parts : Crown
	/// </summary>
	private void InisialisasiKlanaCrown(){
		if (EnableFill == true){
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.PolygonizedEllipse(new Vector2(413, 185), 84, 50), new Color("#fe9900"))); //-- tempurung_atas | Jingga
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.PolygonizedEllipse(new Vector2(413, 170), 92, 42), new Color("#fe9900"))); //-- tempurung_bawah | Jingga
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(330, 155, 152, 168, 10), new Color("#fe9900"))); //-- alas_bawah_mahkota | Jingga
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(392, 283, 45, -8, 0), new Color("#cd1d1e"))); //-- triangle_mahkota_big | Red
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.PolygonizedEllipse(new Vector2(414, 272), 32, 15), new Color("#cd1d1e"))); //-- tempurung_mahkota | Red
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(382, 230, 30, 64, -18), new Color("#cd1d1e"))); //-- | Red
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(382, 273, 30, 64, 25), new Color("#cd1d1e"))); //-- | Red
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(375, 230, 78, -15, 0), new Color("#fe9900"))); //-- triangle_mahkota_small | Jingga
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(354, 165, 120, -70, 0), new Color("#004aad"))); //-- triangle_mahkota_big | Biru Tua
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(350, 155, 40, -50, 0), new Color("#5ce1e6"))); //-- triangle_mahkota_medium | Biru Muda
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(438, 155, 40, -50, 0), new Color("#5ce1e6"))); //-- triangle_mahkota_medium | Biru Muda
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(374, 165, 80, -40, 0), new Color("#004aad"))); //-- triangle_mahkota_medium | Biru Tua
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(394, 165, 40, -20, 0), new Color("#20886c"))); //-- triangle_mahkota_small | Hijau
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(354, 165, 40, -15, 0), new Color("#20886c"))); //-- triangle_mahkota_small | Hijau
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(434, 165, 40, -15, 0), new Color("#20886c"))); //-- triangle_mahkota_small | Hijau
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(330, 155, 40, -30, 0), new Color("#20886c"))); //-- triangle_mahkota_small | Hijau
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(458, 155, 40, -30, 0), new Color("#20886c"))); //-- triangle_mahkota_small | Hijau
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTrapezoid(330, 155, 120, 168, -10), new Color("#20886c"))); //-- alas_atas_mahkota | Hijau
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(414, 272), 10), new Color("#23ffc4"))); //-- emerald_circle | Hijau Terang
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.PolygonizedEllipse(new Vector2(367, 250), 8, 23), new Color("#20886c"))); //-- daun_lvl_1_kiri | Hijau
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.PolygonizedEllipse(new Vector2(460, 250), 8, 23), new Color("#20886c"))); //-- daun_lvl_1_kanan | Hijau
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.PolygonizedEllipse(new Vector2(340, 235), 8, 23), new Color("#20886c"))); //-- daun_lvl_2_kiri | Hijau
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.PolygonizedEllipse(new Vector2(485, 235), 8, 23), new Color("#20886c"))); //-- daun_lvl_2_kanan | Hijau
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.PolygonizedEllipse(new Vector2(320, 205), 8, 23), new Color("#20886c"))); //-- daun_lvl_3_kiri | Hijau
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.PolygonizedEllipse(new Vector2(505, 205), 8, 23), new Color("#20886c"))); //-- daun_lvl_3_kanan | Hijau
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.PolygonizedEllipse(new Vector2(313, 155), 8, 23), new Color("#20886c"))); //-- daun_lvl_4_kiri | Hijau
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.PolygonizedEllipse(new Vector2(512, 155), 8, 23), new Color("#20886c"))); //-- daun_lvl_4_kanan | Hijau
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(290, 40, 40, 64, 15), new Color("#fe9900"))); //-- daun_telinga_kiri | Jingga
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(474, 40, 40, 64, 15), new Color("#fe9900"))); //-- daun_telinga_kanan | Jingga
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.PolygonizedRightTriangle(320, 80, 30, 60), new Color("#fe9900"))); //-- kuping_atas_left  | Jingga
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.PolygonizedRightTriangle(508, 80, -30, 60), new Color("#fe9900"))); //-- kuping_atas_right  | Jingga
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.PolygonizedRightTriangle(335, 40, 20, 40), new Color("#fe9900"))); //-- kuping_bawah_left  | Jingga
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.PolygonizedRightTriangle(493, 40, -20, 40), new Color("#fe9900"))); //-- kuping_bawah_right | Jingga
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.PolygonizedRightTriangle(290, 40, 30, 60), new Color("#fe9900"))); //-- kuping_bawah_ujung_left | Jingga
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.PolygonizedRightTriangle(538, 40, -30, 60), new Color("#fe9900"))); //-- kuping_bawah_ujung_right | Jingga
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(290, 110), 10), new Color("#23ffc4"))); //-- emerald_daun_telinga_kiri_circle
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(537, 110), 10), new Color("#23ffc4"))); //-- emerald_daun_telinga_kanan_circle
		}
		else{
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(330, 155, 152, 168, 15), new Color("#fe9900"))); //-- alas_bawah_mahkota
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(330, 155, 120, 168, -10), new Color("#fe9900"))); //-- alas_atas_mahkota
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(354, 165, 120, -70, 0), new Color("#fe9900"))); //-- triangle_mahkota_big
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(374, 165, 80, -40, 0), new Color("#fe9900"))); //-- triangle_mahkota_medium
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(394, 165, 40, -20, 0), new Color("#fe9900"))); //-- triangle_mahkota_small
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(354, 165, 40, -15, 0), new Color("#fe9900"))); //-- triangle_mahkota_small
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(434, 165, 40, -15, 0), new Color("#fe9900"))); //-- triangle_mahkota_small
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(330, 155, 40, -30, 0), new Color("#fe9900"))); //-- triangle_mahkota_small
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(458, 155, 40, -30, 0), new Color("#fe9900"))); //-- triangle_mahkota_small
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(350, 155, 40, -50, 0), new Color("#fe9900"))); //-- triangle_mahkota_medium
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(438, 155, 40, -50, 0), new Color("#fe9900"))); //-- triangle_mahkota_medium
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.Elips(new Vector2(413, 170), 92, 42), new Color("#fe9900"))); //-- tempurung_bawah
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.Elips(new Vector2(413, 185), 84, 50), new Color("#fe9900"))); //-- tempurung_atas
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(375, 230, 78, -15, 0), new Color("#fe9900"))); //-- triangle_mahkota_small
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(382, 230, 30, 64, -18), new Color("#fe9900"))); //-- 
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(382, 273, 30, 64, 25), new Color("#fe9900"))); //-- 
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.Elips(new Vector2(414, 272), 32, 15), new Color("#fe9900"))); //-- tempurung_mahkota
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(392, 283, 45, -8, 0), new Color("#fe9900"))); //-- triangle_mahkota_big
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(414, 272), 10), new Color("#fe9900"))); //-- emerald_circle
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.Elips(new Vector2(367, 250), 8, 23), new Color("#fe9900"))); //-- daun_lvl_1_kiri
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.Elips(new Vector2(460, 250), 8, 23), new Color("#fe9900"))); //-- daun_lvl_1_kanan
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.Elips(new Vector2(340, 235), 8, 23), new Color("#fe9900"))); //-- daun_lvl_2_kiri
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.Elips(new Vector2(485, 235), 8, 23), new Color("#fe9900"))); //-- daun_lvl_2_kanan
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.Elips(new Vector2(320, 205), 8, 23), new Color("#fe9900"))); //-- daun_lvl_3_kiri
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.Elips(new Vector2(505, 205), 8, 23), new Color("#fe9900"))); //-- daun_lvl_3_kanan
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.Elips(new Vector2(313, 155), 8, 23), new Color("#fe9900"))); //-- daun_lvl_4_kiri
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.Elips(new Vector2(512, 155), 8, 23), new Color("#fe9900"))); //-- daun_lvl_4_kanan
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSiku(320, 80, 30, 60), new Color("#fe9900"))); //-- kuping_atas_left
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSiku(508, 80, -30, 60), new Color("#fe9900"))); //-- kuping_atas_right
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSiku(335, 40, 20, 40), new Color("#fe9900"))); //-- kuping_bawah_left
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSiku(493, 40, -20, 40), new Color("#fe9900"))); //-- kuping_bawah_right
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSiku(290, 40, 30, 60), new Color("#fe9900"))); //-- kuping_bawah_ujung_left
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.SegitigaSiku(538, 40, -30, 60), new Color("#fe9900"))); //-- kuping_bawah_ujung_right
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(290, 40, 40, 64, 15), new Color("#fe9900"))); //-- daun_telinga_kiri
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(474, 40, 40, 64, 15), new Color("#fe9900"))); //-- daun_telinga_kanan
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(290, 110), 10), new Color("#fe9900"))); //-- emerald_daun_telinga_kiri_circle
			KlanaCrown.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(537, 110), 10), new Color("#fe9900"))); //-- emerald_daun_telinga_kanan_circle			
		}
	}
	
	/// <summary>
	/// Klana Sewandono Parts : Faces
	/// </summary>
	private void InisialisasiKlanaFaces(){
		if (EnableFill == true){
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(338, 140, 120, 152, 100), new Color("#cd1d1e"))); //-- wajah_surface | RED
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTrapezoid(329, 156, 144, 170, 40), new Color("#137ccf"))); //-- tempurung_dahi (lvl_2) | Biru | Fix
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.PolygonizedEllipse(new Vector2(414, 155), 86, 8), new Color("#20886c"))); //-- alas_atas_mahkota_elips | Hijau
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(343, 114, 104, 142, -15), new Color("#cd1d1e"))); //-- tempurung_dahi (lvl_1) | Red | Fix
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(362, 129, 15, -10, 0), new Color("#ffc812"))); //-- hiasan_dahi_kiri | Kuning
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(377, 129, 15, -10, 0), new Color("#ffc812"))); //-- hiasan_dahi_kiri | Kuning
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(392, 129, 15, -10, 0), new Color("#ffc812"))); //-- hiasan_dahi_kiri | Kuning
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(451, 129, 15, -10, 0), new Color("#ffc812"))); //-- hiasan_dahi_kanan | Kuning
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(436, 129, 15, -10, 0), new Color("#ffc812"))); //-- hiasan_dahi_kanan | Kuning
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(421, 129, 15, -10, 0), new Color("#ffc812"))); //-- hiasan_dahi_kanan | Kuning
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(407, 129, 15, -10, 0), new Color("#ffc812"))); //-- hiasan_dahi_inti | Kuning
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.PolygonizedEllipse(new Vector2(376, 92), 22, 10), new Color("#6a302d"))); //-- area_mata_kiri | Coklat
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.PolygonizedEllipse(new Vector2(452, 92), 22, 10), new Color("#6a302d"))); //-- area_mata_kanan | Coklat
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(376, 92), 15), new Color("#ffffff"))); //-- mata_kiri | Putih
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(452, 92), 15), new Color("#ffffff"))); //-- mata_kanan | Putih
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(376, 92), 9), new Color("#ffc812"))); //-- kornea_mata_kiri | Kuning
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(452, 92), 9), new Color("#ffc812"))); //-- kornea_mata_kanan | Kuning
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(376, 92), 5), new Color("#000000"))); //-- kornea_mata_kiri_inti | Black
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(452, 92), 5), new Color("#000000"))); //-- kornea_mata_kanan_inti | Black
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(354, 40, 60, 120, 28), new Color("#cd1d1e"))); //-- dagu | RED
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(377, 45, 75, -62, 0), new Color("#6a302d"))); //-- hidung
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(400, 59), 13), new Color("#fe9900"))); //-- lubang_hidung_kiri
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(429, 59), 13), new Color("#fe9900"))); //-- lubang_hidung_kanan
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(380, 28, 60, 68, -12), new Color("#000000"))); //-- bibir_atas | BLACK
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(380, 28, 50, 68, -8), new Color("#cd1d1e"))); //-- bibir_bawah | RED
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(369, 117), 7), new Color("#000000"))); //-- lengkung_alis_mata_kiri | Black
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.PolygonizedCircle(new Vector2(459, 117), 7), new Color("#000000"))); //-- lengkung_alis_mata_kanan | Black
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(353, 120, 13, 25, -45), new Color("#000000"))); //-- ujung_alis_kiri_bawah | Black
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(463, 120, 13, 25, 45), new Color("#000000"))); //-- ujung_alis_kanan_bawah | Black
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(380, 131, 13, 38, 75), new Color("#000000"))); //-- ujung_alis_kiri_atas | Black
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTriangle(435, 131, 13, 38, -75), new Color("#000000"))); //-- ujung_alis_kanan_atas | Black
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(399, 123, 10, 15, 148), new Color("#000000"))); //-- lancip_alis_kiri | Black
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(419, 123, 10, 15, -148), new Color("#000000"))); //-- lancip_alis_kanan | Black
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.PolygonizedParallelogram(400, 45, 40, 15, 30), new Color("#000000"))); //-- kumis_kanan | Black
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.PolygonizedParallelogram(387, 45, 40, 15, -30), new Color("#000000"))); //-- kumis_kiri | Black | Fix
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(358, 60, 10, -10, 0), new Color("#000000"))); //-- lancip_kumis_kiri | Black
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(460, 60, 10, -10, 0), new Color("#000000"))); //-- lancip_kumis_kanan | Black
			
			//KlanaFaces.Add(new ObjectUtils(_bentukDasar.PolygonizedIsoscelesTrapezoid(338, 140, 75, 152, -10), new Color("#137ccf"))); //-- tempurung_dahi (lvl_2) | Biru | Fix
		}
		else{
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(338, 140, 120, 152, 100), new Color("#fe9900"))); //-- wajah_surface
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.PolygonizedEllipse(new Vector2(414, 155), 32, 20), new Color("#ffffff"))); //-- alas_atas_mahkota_elips | Putih
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(354, 40, 60, 120, 28), new Color("#fe9900"))); //-- dagu
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(377, 45, 75, -62, 0), new Color("#fe9900"))); //-- hidung
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(400, 59), 13), new Color("#fe9900"))); //-- lubang_hidung_kiri
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(429, 59), 13), new Color("#fe9900"))); //-- lubang_hidung_kanan
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(376, 92), 15), new Color("#fe9900"))); //-- mata_kiri
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(452, 92), 15), new Color("#fe9900"))); //-- mata_kanan
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(376, 92), 5), new Color("#fe9900"))); //-- kornea_mata_kiri_inti
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(452, 92), 5), new Color("#fe9900"))); //-- kornea_mata_kanan_inti
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(376, 92), 9), new Color("#fe9900"))); //-- kornea_mata_kiri
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(452, 92), 9), new Color("#fe9900"))); //-- kornea_mata_kanan
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.Elips(new Vector2(376, 92), 22, 10), new Color("#fe9900"))); //-- area_mata_kiri
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.Elips(new Vector2(452, 92), 22, 10), new Color("#fe9900"))); //-- area_mata_kanan
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(380, 28, 60, 68, -12), new Color("#fe9900"))); //-- bibir_atas
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(380, 28, 50, 68, -8), new Color("#fe9900"))); //-- bibir_bawah
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(343, 114, 104, 142, -15), new Color("#fe9900"))); //-- tempurung_dahi (lvl_1)
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.TrapesiumSamaKaki(338, 140, 75, 152, -10), new Color("#fe9900"))); //-- tempurung_dahi (lvl_2)
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(369, 117), 7), new Color("#fe9900"))); //-- lengkung_alis_mata_kiri (BLCK)
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.Lingkaran(new Vector2(459, 117), 7), new Color("#fe9900"))); //-- lengkung_alis_mata_kanan (BLCK)
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(353, 120, 13, 25, -45), new Color("#fe9900"))); //-- ujung_alis_kiri_bawah (BLCK)
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(463, 120, 13, 25, 45), new Color("#fe9900"))); //-- ujung_alis_kanan_bawah (BLCK)
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(380, 131, 13, 38, 75), new Color("#fe9900"))); //-- ujung_alis_kiri_atas (BLCK)
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(435, 131, 13, 38, -75), new Color("#fe9900"))); //-- ujung_alis_kanan_atas (BLCK)
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(399, 123, 10, 15, 148), new Color("#fe9900"))); //-- lancip_alis_kiri (BLCK)
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(419, 123, 10, 15, -148), new Color("#fe9900"))); //-- lancip_alis_kanan (BLCK)
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.JajarGenjang(400, 45, 40, 15, 30), new Color("#fe9900"))); //-- kumis_kanan (BLCK)
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.JajarGenjang(387, 45, 40, 15, -30), new Color("#fe9900"))); //-- kumis_kiri (BLCK)
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(358, 60, 10, -10, 0), new Color("#fe9900"))); //-- lancip_kumis_kiri (BLCK)
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(460, 60, 10, -10, 0), new Color("#fe9900"))); //-- lancip_kumis_kanan (BLCK)
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(362, 129, 15, -10, 0), new Color("#fe9900"))); //-- hiasan_dahi_kiri
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(377, 129, 15, -10, 0), new Color("#fe9900"))); //-- hiasan_dahi_kiri
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(392, 129, 15, -10, 0), new Color("#fe9900"))); //-- hiasan_dahi_kiri
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(451, 129, 15, -10, 0), new Color("#fe9900"))); //-- hiasan_dahi_kanan
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(436, 129, 15, -10, 0), new Color("#fe9900"))); //-- hiasan_dahi_kanan
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(421, 129, 15, -10, 0), new Color("#fe9900"))); //-- hiasan_dahi_kanan
			KlanaFaces.Add(new ObjectUtils(_bentukDasar.SegitigaSamaKaki(407, 129, 15, -10, 0), new Color("#fe9900"))); //-- hiasan_dahi_inti
		}
	}
	
	private void UpdateAnimasi(float delta){
		_rotationAngle = Mathf.Sin(_animationTime * AnimationSpeed) * MaxRotation;
		_verticalOffset = Mathf.Sin(_animationTime * AnimationSpeed * 1.5f) * VerticalRange;
		
		// Scaling animation based on sinusoidal function
		_scaleFactor = 1 + Mathf.Sin(_animationTime * ScalingSpeed) * (MaxScale - 1); // Scale between 1 and MaxScale
	}
	
	private void ApplyAnimationTransform(ref System.Numerics.Matrix4x4 matrix)
	{
		_transformasi.Translation(ref matrix, -_center.X, -_center.Y); //mindahin 0,0
		_transformasi.RotationCounterClockwise(ref matrix, _rotationAngle, Vector2.Zero); //utama
		_transformasi.Translation(ref matrix, 0, -_verticalOffset); //utama
		_transformasi.Scaling(ref matrix, _scaleFactor, _scaleFactor, Vector2.Zero); //scaling cihuy
		_transformasi.Translation(ref matrix, _center.X, _center.Y);
	}
}
