namespace Godot.Core;

using Godot;
using Godot.Utils;
using System;
using System.Collections.Generic;

public partial class Primitif: RefCounted
{
	public Vector2 ConvertToCartesian(Vector2 point)
	{
		// Mendapatkan ukuran layar dari DisplayServer
		int axis = (int)Math.Ceiling(DisplayServer.WindowGetSize().X / 2.0);  // Tengah sumbu X
		int ordinat = (int)Math.Ceiling(DisplayServer.WindowGetSize().Y / 2.0);  // Tengah sumbu Y

		// Menghitung dan mengembalikan koordinat yang terpusat di tengah layar
		return new Vector2(axis + point.X, ordinat - point.Y); // Membalik Y agar sesuai dengan sistem koordinat kartesian
	}
	
	public List<Vector2> LineDDA(float xa, float ya, float xb, float yb)
	{
		float dx = xb - xa;
		float dy = yb - ya;
		float steps;
		float xIncrement;
		float yIncrement;
		float x = xa;
		float y = ya;

		List<Vector2> res = new List<Vector2>();

		if (Mathf.Abs(dx) > Mathf.Abs(dy))
		{
			steps = Mathf.Abs(dx);
		}
		else
		{
			steps = Mathf.Abs(dy);
		}

		xIncrement = dx / steps;
		yIncrement = dy / steps;

		res.Add(new Vector2(Mathf.Round(x), Mathf.Round(y)));

		for (int k = 0; k < steps; k++)
		{
			x += xIncrement;
			y += yIncrement;
			res.Add(new Vector2(Mathf.Round(x), Mathf.Round(y))); 
		}

		return res;
	}

	public List<Vector2> LineBresenham(float xa, float ya, float xb, float yb)
	{
		List<Vector2> res = new List<Vector2>();
		int x1 = (int)xa;
		int y1 = (int)ya;
		int x2 = (int)xb;
		int y2 = (int)yb;

		int dx = Math.Abs(x2 - x1);
		int dy = Math.Abs(y2 - y1);
		int sx = (x1 < x2) ? 1 : -1;
		int sy = (y1 < y2) ? 1 : -1;
		int err = dx - dy;

		while (true)
		{
			res.Add(new Vector2(x1, y1));
			if (x1 == x2 && y1 == y2) break;
			int e2 = 2 * err;
			if (e2 > -dy) { err -= dy; x1 += sx; }
			if (e2 < dx) { err += dx; y1 += sy; }
		}
		return res;
	}

	public List<Vector2> Margin()
	{
		List<Vector2> res = new List<Vector2>();
		res.AddRange(LineBresenham(ScreenUtils.MarginLeft, ScreenUtils.MarginTop, ScreenUtils.MarginRight, ScreenUtils.MarginTop));
		res.AddRange(LineBresenham(ScreenUtils.MarginLeft, ScreenUtils.MarginBottom, ScreenUtils.MarginRight, ScreenUtils.MarginBottom));
		res.AddRange(LineBresenham(ScreenUtils.MarginLeft, ScreenUtils.MarginTop, ScreenUtils.MarginLeft, ScreenUtils.MarginBottom));
		res.AddRange(LineBresenham(ScreenUtils.MarginRight, ScreenUtils.MarginTop, ScreenUtils.MarginRight, ScreenUtils.MarginBottom));
		return res;
	}

	public List<Vector2> Persegi(float x, float y, float ukuran)
	{
		List<Vector2> res = new List<Vector2>();

		// Menggunakan ConvertToCartesian untuk memindahkan titik ke koordinat yang terpusat
		Vector2 p1 = ConvertToCartesian(new Vector2(x, y)); // Titik kiri bawah
		Vector2 p2 = ConvertToCartesian(new Vector2(x + ukuran, y)); // Titik kanan bawah
		Vector2 p3 = ConvertToCartesian(new Vector2(x + ukuran, y + ukuran)); // Titik kanan atas
		Vector2 p4 = ConvertToCartesian(new Vector2(x, y + ukuran)); // Titik kiri atas

		// Menggambar keempat sisi persegi menggunakan LineBresenham
		res.AddRange(LineBresenham(p1.X, p1.Y, p2.X, p2.Y)); // Sisi bawah
		res.AddRange(LineBresenham(p2.X, p2.Y, p3.X, p3.Y)); // Sisi kanan
		res.AddRange(LineBresenham(p3.X, p3.Y, p4.X, p4.Y)); // Sisi atas
		res.AddRange(LineBresenham(p4.X, p4.Y, p1.X, p1.Y)); // Sisi kiri

		return res;
	}

	public List<Vector2> PersegiPanjang(float x, float y, float panjang, float lebar)
	{
		List<Vector2> res = new List<Vector2>();

		// Menggunakan ConvertToCartesian untuk memindahkan titik ke koordinat yang terpusat
		Vector2 p1 = ConvertToCartesian(new Vector2(x, y)); // Titik kiri bawah
		Vector2 p2 = ConvertToCartesian(new Vector2(x + panjang, y)); // Titik kanan bawah
		Vector2 p3 = ConvertToCartesian(new Vector2(x + panjang, y + lebar)); // Titik kanan atas
		Vector2 p4 = ConvertToCartesian(new Vector2(x, y + lebar)); // Titik kiri atas

		// Menggambar keempat sisi persegi panjang menggunakan LineBresenham
		res.AddRange(LineBresenham(p1.X, p1.Y, p2.X, p2.Y)); // Sisi bawah
		res.AddRange(LineBresenham(p2.X, p2.Y, p3.X, p3.Y)); // Sisi kanan
		res.AddRange(LineBresenham(p3.X, p3.Y, p4.X, p4.Y)); // Sisi atas
		res.AddRange(LineBresenham(p4.X, p4.Y, p1.X, p1.Y)); // Sisi kiri

		return res;
	}

	public List<Vector2> SegitigaSiku(float x, float y, float alas, float tinggi)
	{
		List<Vector2> res = new List<Vector2>();

		// Menggunakan ConvertToCartesian untuk memindahkan titik ke koordinat yang terpusat
		Vector2 p1 = ConvertToCartesian(new Vector2(x, y)); // Titik kiri bawah (titik awal)
		Vector2 p2 = ConvertToCartesian(new Vector2(x + alas, y)); // Titik kanan bawah
		Vector2 p3 = ConvertToCartesian(new Vector2(x, y + tinggi)); // Titik tinggi

		// Menggambar tiga sisi segitiga dengan LineBresenham
		res.AddRange(LineBresenham(p1.X, p1.Y, p2.X, p2.Y)); // Alas
		res.AddRange(LineBresenham(p2.X, p2.Y, p3.X, p3.Y)); // Sisi miring
		res.AddRange(LineBresenham(p3.X, p3.Y, p1.X, p1.Y)); // Sisi tinggi

		return res;
	}
	
	public List<Vector2> SegitigaSamaKaki(float x, float y, float baseLength, float tinggi, float angleDegrees = 0)
	{
		List<Vector2> res = new List<Vector2>();

		// Titik-titik segitiga sama kaki
		Vector2 p1 = new Vector2(x, y);  // Titik kiri bawah
		Vector2 p2 = new Vector2(x + baseLength, y);  // Titik kanan bawah
		Vector2 p3 = new Vector2(x + baseLength / 2, y - tinggi);  // Titik atas (puncak)

		// Rotasi titik terhadap pusat segitiga
		Vector2 center = new Vector2(x + baseLength / 2f, y - tinggi / 2f);  // Titik pusat segitiga
		float angleRad = angleDegrees * ((float)Math.PI / 180f);  // Mengubah derajat ke radian

		p1 = RotatePoint(p1, center, angleRad);
		p2 = RotatePoint(p2, center, angleRad);
		p3 = RotatePoint(p3, center, angleRad);

		// Menggunakan ConvertToCartesian untuk memindahkan koordinat segitiga ke sistem kartesian terpusat
		p1 = ConvertToCartesian(p1);
		p2 = ConvertToCartesian(p2);
		p3 = ConvertToCartesian(p3);

		// Menggambar tiga sisi segitiga dengan LineBresenham
		res.AddRange(LineBresenham(p1.X, p1.Y, p2.X, p2.Y));  // Alas
		res.AddRange(LineBresenham(p2.X, p2.Y, p3.X, p3.Y));  // Sisi kanan
		res.AddRange(LineBresenham(p3.X, p3.Y, p1.X, p1.Y));  // Sisi kiri

		return res;
	}

	// Fungsi rotasi titik
	public Vector2 RotatePoint(Vector2 point, Vector2 origin, float angleRad)
	{
		float cos = Mathf.Cos(angleRad);
		float sin = Mathf.Sin(angleRad);

		// Translasi ke origin
		float dx = point.X - origin.X;
		float dy = point.Y - origin.Y;

		// Rotasi
		float xNew = dx * cos - dy * sin;
		float yNew = dx * sin + dy * cos;

		// Translasi balik
		return new Vector2(xNew + origin.X, yNew + origin.Y);
	}

	public List<Vector2> TrapesiumSiku(float x, float y, float panjangAtas, float panjangBawah, float tinggi)
	{
		List<Vector2> res = new List<Vector2>();

		// Titik-titik sudut trapesium siku
		Vector2 p1 = ConvertToCartesian(new Vector2(x, y));  // Titik kiri bawah
		Vector2 p2 = ConvertToCartesian(new Vector2(x + panjangAtas, y));  // Titik kanan bawah
		Vector2 p3 = ConvertToCartesian(new Vector2(x + panjangBawah, y + tinggi));  // Titik kanan atas
		Vector2 p4 = ConvertToCartesian(new Vector2(x, y + tinggi));  // Titik kiri atas

		// Menggambar keempat sisi trapesium dengan LineBresenham
		res.AddRange(LineBresenham(p1.X, p1.Y, p2.X, p2.Y));  // Sisi bawah
		res.AddRange(LineBresenham(p2.X, p2.Y, p3.X, p3.Y));  // Sisi kanan
		res.AddRange(LineBresenham(p3.X, p3.Y, p4.X, p4.Y));  // Sisi atas
		res.AddRange(LineBresenham(p4.X, p4.Y, p1.X, p1.Y));  // Sisi kiri

		return res;
	}

	public List<Vector2> BelahKetupat(float xMulai, float yMulai, float diagonalX, float diagonalY)
	{
		List<Vector2> res = new List<Vector2>();
		float setengahDiagonalX = diagonalX / 2;
		float setengahDiagonalY = diagonalY / 2;
		
		// Kiri ke Atas
		res.AddRange(LineBresenham(xMulai, yMulai, xMulai + setengahDiagonalX, yMulai + setengahDiagonalY));
		// Atas ke Kanan
		res.AddRange(LineBresenham(xMulai + setengahDiagonalX, yMulai + setengahDiagonalY, xMulai + diagonalX, yMulai));
		// Kanan ke Bawah
		res.AddRange(LineBresenham(xMulai + diagonalX, yMulai, xMulai + setengahDiagonalX, yMulai - setengahDiagonalY));
		// Bawah ke Kiri
		res.AddRange(LineBresenham(xMulai + setengahDiagonalX, yMulai - setengahDiagonalY, xMulai, yMulai));

		return res;
	}

	public List<Vector2> LayangLayang(float xMulai, float yMulai, float diagonalX, float diagonalY)
	{
		List<Vector2> res = new List<Vector2>();
		float setengahDiagonalX = diagonalX / 2;
		float setengahDiagonalY1 = diagonalY * 1 / 4;
		float setengahDiagonalY2 = diagonalY - setengahDiagonalY1;

		// Kiri ke Atas
		res.AddRange(LineBresenham(xMulai, yMulai, xMulai + setengahDiagonalX, yMulai + setengahDiagonalY1));
		// Atas ke Kanan
		res.AddRange(LineBresenham(xMulai + setengahDiagonalX, yMulai + setengahDiagonalY1, xMulai + diagonalX, yMulai));
		// Kanan ke Bawah
		res.AddRange(LineBresenham(xMulai + diagonalX, yMulai, xMulai + setengahDiagonalX, yMulai - setengahDiagonalY2));
		// Bawah ke Kiri
		res.AddRange(LineBresenham(xMulai + setengahDiagonalX, yMulai - setengahDiagonalY2, xMulai, yMulai));
		return res;
	}
	
	public List<Vector2> TrapesiumSamaKaki(float x, float y, float panjangAtas, float panjangBawah, float tinggi)
	{
		List<Vector2> res = new List<Vector2>();

		// Menyesuaikan posisi titik bawah dengan panjangBawahCenter
		int selisih = (int)(x + panjangBawah / 2);

		// Titik-titik sudut trapesium sama kaki
		Vector2 p1 = new Vector2(selisih - panjangBawah / 2, y);  // Titik kiri bawah
		Vector2 p2 = new Vector2(selisih + panjangBawah / 2, y);  // Titik kanan bawah
		Vector2 p3 = new Vector2(selisih + panjangAtas / 2, y - tinggi);  // Titik kanan atas
		Vector2 p4 = new Vector2(selisih - panjangAtas / 2, y - tinggi);  // Titik kiri atas

		// Menggunakan ConvertToCartesian untuk memindahkan koordinat segitiga ke sistem kartesian terpusat
		p1 = ConvertToCartesian(p1);
		p2 = ConvertToCartesian(p2);
		p3 = ConvertToCartesian(p3);
		p4 = ConvertToCartesian(p4);

		// Menggambar keempat sisi trapesium dengan LineBresenham
		res.AddRange(LineBresenham(p1.X, p1.Y, p2.X, p2.Y));  // Sisi bawah
		res.AddRange(LineBresenham(p2.X, p2.Y, p3.X, p3.Y));  // Sisi kanan
		res.AddRange(LineBresenham(p3.X, p3.Y, p4.X, p4.Y));  // Sisi atas
		res.AddRange(LineBresenham(p4.X, p4.Y, p1.X, p1.Y));  // Sisi kiri

		return res;
	}
	
	public List<Vector2> JajarGenjang(float x, float y, float alas, float tinggi, float jarakBeda)
	{
		List<Vector2> res = new List<Vector2>();

		// Titik-titik sudut jajargenjang (dalam koordinat dunia)
		Vector2 p1 = ConvertToCartesian(new Vector2(x, y));  // Titik kiri bawah
		Vector2 p2 = ConvertToCartesian(new Vector2(x + alas, y));  // Titik kanan bawah
		Vector2 p3 = ConvertToCartesian(new Vector2(x + alas + jarakBeda, y + tinggi));  // Titik kanan atas
		Vector2 p4 = ConvertToCartesian(new Vector2(x + jarakBeda, y + tinggi));  // Titik kiri atas

		// Menggambar keempat sisi jajargenjang dengan LineDDA
		res.AddRange(LineBresenham(p1.X, p1.Y, p2.X, p2.Y));  // garis alas bawah
		res.AddRange(LineBresenham(p2.X, p2.Y, p3.X, p3.Y));  // garis sisi miring kanan
		res.AddRange(LineBresenham(p3.X, p3.Y, p4.X, p4.Y));  // garis sisi atas
		res.AddRange(LineBresenham(p4.X, p4.Y, p1.X, p1.Y));  // garis sisi miring kiri

		return res;
	}
	
	public List<Vector2> CircleMidPoint(int xCenter, int yCenter, int radius)
	{
		List<Vector2> points = new List<Vector2>();
		int x = 0;
		int y = radius;
		int p = 1 - radius;

		// Menggunakan ConvertToCartesian untuk memusatkan koordinat di layar
		Vector2 centerCircle = ConvertToCartesian(new Vector2(xCenter, yCenter));

		// Plot titik pertama
		CirclePlotPoints(centerCircle.X, centerCircle.Y, x, y, points);

		// Loop untuk menggambar titik di sepanjang lingkaran
		while (x < y)
		{
			x++;
			if (p < 0)
			{
				p += 2 * x + 1;
			}
			else
			{
				y--;
				p += 2 * (x - y) + 1;
			}
			CirclePlotPoints(centerCircle.X, centerCircle.Y, x, y, points);
		}
		return points;
	}

	// Fungsi untuk menggambar titik pada lingkaran
	private void CirclePlotPoints(float centerX, float centerY, int x, int y, List<Vector2> points)
	{
		points.Add(new Vector2(centerX + x, centerY + y));
		points.Add(new Vector2(centerX - x, centerY + y));
		points.Add(new Vector2(centerX + x, centerY - y));
		points.Add(new Vector2(centerX - x, centerY - y));
		points.Add(new Vector2(centerX + y, centerY + x));
		points.Add(new Vector2(centerX - y, centerY + x));
		points.Add(new Vector2(centerX + y, centerY - x));
		points.Add(new Vector2(centerX - y, centerY - x));
	}
	
	public List<Vector2> EllipseMidpoint(int xCenter, int yCenter, int rx, int ry)
	{
		List<Vector2> points = new List<Vector2>();

		int rx2 = rx * rx;
		int ry2 = ry * ry;
		int twoRx2 = 2 * rx2;
		int twoRy2 = 2 * ry2;
		int x = 0;
		int y = ry;
		int px = 0;
		int py = twoRx2 * y;
		int p;

		// Menggunakan ConvertToCartesian untuk memusatkan koordinat di layar
		Vector2 centerCircle = ConvertToCartesian(new Vector2(xCenter, yCenter));

		// Region 1
		p = (int)(ry2 - (rx2 * ry) + (0.25 * rx2));
		while (px < py)
		{
			EllipsePlotPoints(centerCircle.X, centerCircle.Y, x, y, points);
			x++;
			px += twoRy2;
			if (p < 0)
			{
				p += ry2 + px;
			}
			else
			{
				y--;
				py -= twoRx2;
				p += ry2 + px - py;
			}
		}

		// Region 2
		p = (int)(ry2 * (x + 0.5) * (x + 0.5) + rx2 * (y - 1) * (y - 1) - rx2 * ry2);
		while (y >= 0)
		{
			EllipsePlotPoints(centerCircle.X, centerCircle.Y, x, y, points);
			y--;
			py -= twoRx2;
			if (p > 0)
			{
				p += rx2 - py;
			}
			else
			{
				x++;
				px += twoRy2;
				p += rx2 - py + px;
			}
		}
		return points;
	}

	// Fungsi untuk menggambar titik pada elips
	private void EllipsePlotPoints(float centerX, float centerY, int x, int y, List<Vector2> points)
	{
		points.Add(new Vector2(centerX + x, centerY + y));
		points.Add(new Vector2(centerX - x, centerY + y));
		points.Add(new Vector2(centerX + x, centerY - y));
		points.Add(new Vector2(centerX - x, centerY - y));
	}
}
