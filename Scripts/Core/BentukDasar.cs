namespace Godot.Core;

using Godot;
using Godot.Utils;
using System;
using System.Collections.Generic;

public partial class BentukDasar: RefCounted, IDisposable
{
	private Primitif _primitif = new Primitif();
	
	public List<Vector2> Margin(){
		return CheckPrimitifAndCall(() => _primitif.Margin());
	}    
	public List<Vector2> Persegi(float x, float y, float ukuran)
	{
		return CheckPrimitifAndCall(() => _primitif.Persegi(x, y, ukuran));
	}

	public List<Vector2> PersegiPanjang(float x, float y, float panjang, float lebar)
	{
		return CheckPrimitifAndCall(() => _primitif.PersegiPanjang(x, y, panjang, lebar));
	}

	//public List<Vector2> SegitigaSiku(Vector2 titikAwal, int alas, int tinggi)
	//{
		//return CheckPrimitifAndCall(() => _primitif.SegitigaSiku(titikAwal, alas, tinggi));
	//}

	public List<Vector2> SegitigaSiku(float x, float y, float alas, float tinggi)
	{
		return CheckPrimitifAndCall(() => _primitif.SegitigaSiku(x, y, alas, tinggi));
	}
	
	public List<Vector2> SegitigaSamaKaki(float x, float y, float baseLength, float height, float angleDegrees = 0)
	{
		return CheckPrimitifAndCall(() => _primitif.SegitigaSamaKaki(x, y, baseLength, height, angleDegrees));
	}

	//public List<Vector2> TrapesiumSiku(Vector2 titikAwal, int panjangAtas, int panjangBawah, int tinggi)
	//{
		//return CheckPrimitifAndCall(() => _primitif.TrapesiumSiku(titikAwal, panjangAtas, panjangBawah, tinggi));
	//}

	public List<Vector2> TrapesiumSiku(float x, float y, float panjangAtas, float panjangBawah, float tinggi)
	{
		return CheckPrimitifAndCall(() => _primitif.TrapesiumSiku(x, y, panjangAtas, panjangBawah, tinggi));
	}	

	//public List<Vector2> TrapesiumSamaKaki(Vector2 titikAwal, int panjangAtas, int panjangBawah, int tinggi)
	//{
		//return CheckPrimitifAndCall(() => _primitif.TrapesiumSamaKaki(titikAwal, panjangAtas, panjangBawah, tinggi));
	//}
	
	public List<Vector2> TrapesiumSamaKaki(float x, float y, float panjangAtas, float panjangBawah, float tinggi)
	{
		return CheckPrimitifAndCall(() => _primitif.TrapesiumSamaKaki(x, y, panjangAtas, panjangBawah, tinggi));
	}

	//public List<Vector2> JajarGenjang(Vector2 titikAwal, int alas, int tinggi, int jarakBeda)
	//{
		//return CheckPrimitifAndCall(() => _primitif.JajarGenjang(titikAwal, alas, tinggi, jarakBeda));
	//}
	
	public List<Vector2> JajarGenjang(float x, float y, float alas, float tinggi, float jarakBeda)
	{
		return CheckPrimitifAndCall(() => _primitif.JajarGenjang(x, y, alas, tinggi, jarakBeda));
	}
	
	// New Circle and Ellipse Methods
	public List<Vector2> Lingkaran(Vector2 titikAwal, int radius)
	{
		return CheckPrimitifAndCall(() => _primitif.CircleMidPoint((int)titikAwal.X, (int)titikAwal.Y, radius));
	}

	public List<Vector2> Elips(Vector2 titikAwal, int radiusX, int radiusY)
	{
		return CheckPrimitifAndCall(() => _primitif.EllipseMidpoint((int)titikAwal.X, (int)titikAwal.Y, radiusX, radiusY));
	}
	
	
	public List<Vector2> PolygonizedCircle(Vector2 center, int radius, int sides = 128)
	{
		List<Vector2> points = new();
		
		center = _primitif.ConvertToCartesian(center);
		
		for (int i = 0; i < sides; i++)
		{
			float angle = i * Mathf.Tau / sides; // Tau = 2 * PI
			points.Add(
				new Vector2(
					center.X + Mathf.Cos(angle) * radius,
					center.Y + Mathf.Sin(angle) * radius
				)
			);
		}
		return points;
	}
	
	public List<Vector2> PolygonizedEllipse(Vector2 center, float radiusX, float radiusY, int sides = 32)
	{
		List<Vector2> points = new List<Vector2>();

		center = _primitif.ConvertToCartesian(center);

		for (int i = 0; i < sides; i++)
		{
			float angle = i * Mathf.Tau / sides; // Mathf.Tau = 2 * PI
			points.Add(
				new Vector2(
					center.X + Mathf.Cos(angle) * radiusX, // radiusX untuk sumbu horizontal
					center.Y + Mathf.Sin(angle) * radiusY // radiusY untuk sumbu vertikal
				)
			);
		}
		return points;
	}

	private List<Vector2> CheckPrimitifAndCall(Func<List<Vector2>> action)
	{
		List<Vector2> checkResult = NodeUtils.CheckPrimitif(_primitif);
		if (checkResult != null) return checkResult;
		return action();
	}
	
	/// <summary>
	/// Polygon untuk menangani issue : Coloring in Rotate Point
	/// </summary>
	
	public List <Vector2> PolygonizedParallelogram(float x, float y, float alas, float tinggi, float jarakBeda)
	{
		Vector2 p1 = _primitif.ConvertToCartesian(new Vector2(x, y));
		Vector2 p2 = _primitif.ConvertToCartesian(new Vector2(x + alas, y));
		Vector2 p3 = _primitif.ConvertToCartesian(new Vector2(x + alas + jarakBeda, y + tinggi));
		Vector2 p4 = _primitif.ConvertToCartesian(new Vector2(x + jarakBeda, y + tinggi));
		
		List<Vector2> res = new List<Vector2>();
		
		res.Add(p1);
		res.Add(p2);
		res.Add(p3);
		res.Add(p4);
		
		return res;
	}
	
	public List<Vector2> PolygonizedRightTrapezoid(float x, float y, float panjangAtas, float panjangBawah, float tinggi)
	{
		Vector2 p1 = _primitif.ConvertToCartesian(new Vector2(x, y));  // Titik kiri bawah
		Vector2 p2 = _primitif.ConvertToCartesian(new Vector2(x + panjangAtas, y));  // Titik kanan bawah
		Vector2 p3 = _primitif.ConvertToCartesian(new Vector2(x + panjangBawah, y + tinggi));  // Titik kanan atas
		Vector2 p4 = _primitif.ConvertToCartesian(new Vector2(x, y + tinggi));  // Titik kiri atas
		
		List<Vector2> res = new List<Vector2>();
		
		res.Add(p1);
		res.Add(p2);
		res.Add(p3);
		res.Add(p4);
		
		return res;
		
	}
	
	public List<Vector2> PolygonizedIsoscelesTrapezoid(float x, float y, float panjangAtas, float panjangBawah, float tinggi)
	{
		// Menyesuaikan posisi titik bawah dengan panjangBawahCenter
		int selisih = (int)(x + panjangBawah / 2);

		// Titik-titik sudut trapesium sama kaki
		Vector2 p1 = new Vector2(selisih - panjangBawah / 2, y);  // Titik kiri bawah
		Vector2 p2 = new Vector2(selisih + panjangBawah / 2, y);  // Titik kanan bawah
		Vector2 p3 = new Vector2(selisih + panjangAtas / 2, y - tinggi);  // Titik kanan atas
		Vector2 p4 = new Vector2(selisih - panjangAtas / 2, y - tinggi);  // Titik kiri atas

		// Menggunakan ConvertToCartesian untuk memindahkan koordinat segitiga ke sistem kartesian terpusat
		p1 = _primitif.ConvertToCartesian(p1);
		p2 = _primitif.ConvertToCartesian(p2);
		p3 = _primitif.ConvertToCartesian(p3);
		p4 = _primitif.ConvertToCartesian(p4);
		
		List<Vector2> res = new List<Vector2>();
		
		res.Add(p1);
		res.Add(p2);
		res.Add(p3);
		res.Add(p4);
		
		return res;
	}
	
	public List<Vector2> PolygonizedRightTriangle(float x, float y, float alas, float tinggi)
	{
		Vector2 p1 = _primitif.ConvertToCartesian(new Vector2(x, y)); // Titik kiri bawah (titik awal)
		Vector2 p2 = _primitif.ConvertToCartesian(new Vector2(x + alas, y)); // Titik kanan bawah
		Vector2 p3 = _primitif.ConvertToCartesian(new Vector2(x, y + tinggi)); // Titik tinggi
		
		List<Vector2> res = new List<Vector2>();
		
		res.Add(p1);
		res.Add(p2);
		res.Add(p3);
		
		return res;
	}
	
	public List<Vector2> PolygonizedRectangle(float x, float y, float panjang, float lebar){
		Vector2 p1 = _primitif.ConvertToCartesian(new Vector2(x, y)); // Titik kiri bawah
		Vector2 p2 = _primitif.ConvertToCartesian(new Vector2(x + panjang, y)); // Titik kanan bawah
		Vector2 p3 = _primitif.ConvertToCartesian(new Vector2(x + panjang, y + lebar)); // Titik kanan atas
		Vector2 p4 = _primitif.ConvertToCartesian(new Vector2(x, y + lebar)); // Titik kiri atas
		
		List<Vector2> res = new List<Vector2>();
		
		res.Add(p1);
		res.Add(p2);
		res.Add(p3);
		res.Add(p4);
		
		return res;
	}
	
	public List<Vector2> PolygonizedIsoscelesTriangle(float x, float y, float baseLength, float tinggi, float angleDegrees = 0)
	{
		// Titik-titik segitiga sama kaki
		Vector2 p1 = new Vector2(x, y);  // Titik kiri bawah
		Vector2 p2 = new Vector2(x + baseLength, y);  // Titik kanan bawah
		Vector2 p3 = new Vector2(x + baseLength / 2, y - tinggi);  // Titik atas (puncak)

		// Rotasi titik terhadap pusat segitiga
		Vector2 center = new Vector2(x + baseLength / 2f, y - tinggi / 2f);  // Titik pusat segitiga
		float angleRad = angleDegrees * ((float)Math.PI / 180f);  // Mengubah derajat ke radian

		p1 = _primitif.RotatePoint(p1, center, angleRad);
		p2 = _primitif.RotatePoint(p2, center, angleRad);
		p3 = _primitif.RotatePoint(p3, center, angleRad);

		// Menggunakan ConvertToCartesian untuk memindahkan koordinat segitiga ke sistem kartesian terpusat
		p1 = _primitif.ConvertToCartesian(p1);
		p2 = _primitif.ConvertToCartesian(p2);
		p3 = _primitif.ConvertToCartesian(p3);
		
		List<Vector2> res = new List<Vector2>();
		
		res.Add(p1);
		res.Add(p2);
		res.Add(p3);
		
		return res;
	}

	//public List<Vector2> Polygon(List<Vector2> points)
	//{
		//List<Vector2> checkResult = NodeUtils.CheckPrimitif(_primitif);
		//if (checkResult != null) return checkResult;
//
		//List<Vector2> polygonPoints = new List<Vector2>();
		//for (int i = 0; i < points.Count; i++)
		//{
			//int nextIndex = (i + 1) % points.Count; // Wrap around to the first point for the last line
			//polygonPoints.AddRange(_primitif.LineBresenham(points[i].X, points[i].Y, points[nextIndex].X, points[nextIndex].Y));
		//}
		//return polygonPoints;
	//}

	public new void Dispose()
	{
		Dispose(true);
		GC.SuppressFinalize(this);
	}

	protected new virtual void Dispose(bool disposing) // Fungsi Dispose() yang sebenarnya
	{
		if (disposing)
		{
			NodeUtils.DisposeAndNull(_primitif, "_primitif");
		}
	}
}
