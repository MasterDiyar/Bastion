using Godot;
using System;
using System.Collections.Generic;

public partial class SoundBuffer : Node2D
{
	[Export] public int BufferSize2D = 64;
	[Export] public int BufferSize = 64;

	public List<AudioStreamPlayer> Buffer = [];
	public List<AudioStreamPlayer2D> Buffer2D = [];
	
	private int _pointer = 0, _pointer2D = 0;
	
	public static SoundBuffer Instance;
	
	public override void _EnterTree()
	{
		if (Instance != null && Instance != this) {
			QueueFree();
			return;
		}
		
		if (BufferSize <= 0) BufferSize = 1;
		if (BufferSize2D <= 0) BufferSize2D = 1;

		Instance = this;
		for (int i = 0; i < BufferSize2D; i++) {
			var sound = new AudioStreamPlayer2D();
			Buffer2D.Add(sound);
			AddChild(sound);
		}

		for (int i = 0; i < BufferSize; i++) {
			var sound = new AudioStreamPlayer();
			Buffer.Add(sound);
			AddChild(sound);
		}
	}

	public void SetSound(AudioStream music)
	{
		var p = _pointer % BufferSize;
		Buffer[p].Stream = music;
		Buffer[p].Play();
		_pointer++;
	}

	public void SetSound2D(AudioStream music, Vector2 position)
	{
		var p = _pointer2D % BufferSize2D;
		Buffer2D[p].Stream = music;
		Buffer2D[p].Position = position;
		Buffer2D[p].Play();
		_pointer2D++;
	}
}