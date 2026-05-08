namespace Godot.Utils;

using Godot;
using System;
using Godot.Scene;
using Godot.Motif2D;

public partial class CheckButtonController : Node
{
	// Referensi ke objek yang akan dikendalikan
	public Jaranan jaranan;
	public Reog reog;
	public Klana klana;

	// Referensi CheckButton untuk kontrol animasi dan pengisian warna
	[Export] private CheckButton checkJarananAnimation;
	[Export] private CheckButton checkJarananFill;
	
	[Export] private CheckButton checkReogAnimation;
	[Export] private CheckButton checkReogFill;

	[Export] private CheckButton checkKlanaAnimation;
	[Export] private CheckButton checkKlanaFill;

	public override void _Ready()
	{
		// Menghubungkan sinyal 'toggled' dari CheckButton ke fungsi yang sesuai
		checkJarananAnimation.Toggled += OnCheckJarananAnimationToggled;
		checkJarananFill.Toggled += OnCheckJarananFillToggled;

		checkReogAnimation.Toggled += OnCheckReogAnimationToggled;
		checkReogFill.Toggled += OnCheckReogFillToggled;

		checkKlanaAnimation.Toggled += OnCheckKlanaAnimationToggled;
		checkKlanaFill.Toggled += OnCheckKlanaFillToggled;
	}

	// Fungsi untuk mengontrol animasi Jaranan
	private void OnCheckJarananAnimationToggled(bool isChecked)
	{
		jaranan.EnableAnimation = isChecked;
	}

	// Fungsi untuk mengontrol Fill warna Jaranan
	private void OnCheckJarananFillToggled(bool isChecked)
	{
		jaranan.EnableFill = isChecked;
	}

	// Fungsi untuk mengontrol animasi Reog
	private void OnCheckReogAnimationToggled(bool isChecked)
	{
		reog.EnableAnimation = isChecked;
	}

	// Fungsi untuk mengontrol Fill warna Reog
	private void OnCheckReogFillToggled(bool isChecked)
	{
		reog.EnableFill = isChecked;
	}

	// Fungsi untuk mengontrol animasi Klana
	private void OnCheckKlanaAnimationToggled(bool isChecked)
	{
		klana.EnableAnimation = isChecked;
	}

	// Fungsi untuk mengontrol Fill warna Klana
	private void OnCheckKlanaFillToggled(bool isChecked)
	{
		klana.EnableFill = isChecked;
	}
}
