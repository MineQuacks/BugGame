using Godot;
using System;
using System.Text.Json;


public class GameData
{
	public bool UnlockedShrimpPunch{get;set;}
}

public sealed class SaveDataManager
{
	private readonly string _savePath = "user://savedata.json";
	public GameData Data = new GameData(); 
	private static readonly Lazy<SaveDataManager> _instance = 
		new Lazy<SaveDataManager>(() => new SaveDataManager());

	// Global access point
	public static SaveDataManager Instance => _instance.Value;

	private SaveDataManager()
	{
		LoadGame();
	}

	public void SaveGame()
	{
		string jsonString = JsonSerializer.Serialize(Data);
		using var file = FileAccess.Open(_savePath, FileAccess.ModeFlags.Write);
		file.StoreString(jsonString);
		GD.Print("Game Saved!");
	}

	private void LoadGame()
	{
		if (FileAccess.FileExists(_savePath))
		{
			using var file = FileAccess.Open(_savePath, FileAccess.ModeFlags.Read);
			string jsonString = file.GetAsText();
			Data = JsonSerializer.Deserialize<GameData>(jsonString);
			GD.Print("Game Loaded!");
		}else
		{
			GD.Print("No save file found. Creating a new one with default values...");
			SaveGame(); 
		}
	}
}
