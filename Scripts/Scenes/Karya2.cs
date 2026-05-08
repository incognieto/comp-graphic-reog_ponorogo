namespace Godot.Scene;

using Godot;
using Godot.Core;
using Godot.Utils;
using Godot.Motif2D;

using System;
using System.Collections.Generic;
using System.Numerics; // Import System.Numerics for Matrix4x4

public partial class Karya2 : Node2D
{
	private BentukDasar _bentukDasar = new BentukDasar();

	public Klana klana = new Klana();
	public Reog reog = new Reog();
	public Jaranan jaranan = new Jaranan();

	public override void _Ready()
	{
		ScreenUtils.Initialize(GetViewport()); // Initialize ScreenUtils
			
		//jaranan.EnableAnimation = false;
		jaranan.EnableFill = true;
		
		//reog.EnableAnimation = false;
		reog.EnableFill = true;
		
		//klana.EnableAnimation = false;
		klana.EnableFill = true;
	
		//Addchild (object praktikum)
		AddChild(klana);
		AddChild(reog);
		AddChild(jaranan);
		
		// Menyambungkan CheckButton dengan metode pengendalian
		var checkButtonJarananAnimation = GetNode<CheckButton>("checkJarananAnimation");
		var checkButtonReogAnimation = GetNode<CheckButton>("checkReogAnimation");
		var checkButtonKlanaAnimation = GetNode<CheckButton>("checkKlanaAnimation");

		// Menyambungkan signal untuk animasi
		checkButtonJarananAnimation.Toggled += (bool buttonPressed) =>
		{
			jaranan.EnableAnimation = buttonPressed;
		};

		// Menyambungkan signal untuk Reog
		checkButtonReogAnimation.Toggled += (bool buttonPressed) =>
		{
			reog.EnableAnimation = buttonPressed;
		};

		// Menyambungkan signal untuk Klana
		checkButtonKlanaAnimation.Toggled += (bool buttonPressed) =>
		{
			klana.EnableAnimation = buttonPressed;
		};
		
		//QueueRedraw();
	}
	
	public override void _Process(double delta)
	{
		// summary : Slider Animation - Speed
		klana.AnimationSpeed = (float)GetNode<Slider>("sliderAnimationSpeed").Value;
		reog.AnimationSpeed = (float)GetNode<Slider>("sliderAnimationSpeed").Value;
		jaranan.AnimationSpeed = (float)GetNode<Slider>("sliderAnimationSpeed").Value;
		
		//summary : Slider Animation - Vertical
		klana.VerticalRange = (float)GetNode<Slider>("sliderVerticalRange").Value;
		reog.VerticalRange = (float)GetNode<Slider>("sliderVerticalRange").Value;
		jaranan.VerticalRange = (float)GetNode<Slider>("sliderVerticalRange").Value;
		
		// summary : Slider Animation - Scaling
		klana.ScalingSpeed = (float)GetNode<Slider>("sliderScalingSpeed").Value;
		
		//UpdateScalingAnimation(delta);
		QueueRedraw(); // Memastikan tampilan diperbarui setiap frame
	}

	public override void _Draw()
	{
		//Objek : Margin
		//MarginPixel();
	}

	private void MarginPixel(){
		var margin = _bentukDasar.Margin();
		GraphicsUtils.PutPixelAll(this, margin, GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(0));
	}
		
	public override void _ExitTree()
	{
		NodeUtils.DisposeAndNull(_bentukDasar, "_bentukDasar");
		//NodeUtils.DisposeAndNull(_transformasi, "_transformasi");
		base._ExitTree();
	}
}	
