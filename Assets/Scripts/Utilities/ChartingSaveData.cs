using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

public class ChartingSaveData : PersistantSingleton<ChartingSaveData> {
	[Header("Data")]
	// private List<bool> GenerateNewCharting = new List<bool>(3);
	[HideInInspector] public List<Charting> ChartingList = new List<Charting>(3);
	// [SerializeField] private bool _useManuelCharting = true;
	// [ShowIf("_useManuelCharting")]
	// [SerializeField] public List<TextAsset> ChartingListManuel = new List<TextAsset>(3);

	protected override void Awake() {
		base.Awake();

		for (int i = 0; i < ChartingList.Count; i++) {
			// If the charting is marked to generate a new charting or if the file doesn't exist, generate a new charting
			// if (!System.IO.File.Exists(GetFilePathName(i))) {
			// 	ChartingList[i].ChartingData = Charting.GenerateRandomizedCharting(GameManager.Instance.GetMaxLanes, GameManager.Instance.GetDropletGoal, GameManager.Instance.GetTicksInSong);
			// 	SaveToJson(i);
			// }
			// else {
			// 	LoadFromJson(i);
			// }

			LoadFromJson(i);
		}
	}

	public void SaveToJson(int chartingNum) {
		string chartingData = JsonUtility.ToJson(ChartingList[chartingNum]);
		string filePath = GetFilePathName(chartingNum);
		Debug.Log(filePath);
		System.IO.File.WriteAllText(filePath, chartingData);
	}

	public void LoadFromJson(int chartingNum) {
		string filePath = GetFilePathName(chartingNum);
		TextAsset myFile = Resources.Load<TextAsset>(filePath);
		string chartingData = myFile.text;

		ChartingList[chartingNum] = JsonUtility.FromJson<Charting>(chartingData);
	}

	public void LoadFromJson(int chartingNum, TextAsset textAsset) {
		string chartingData = textAsset.text;

		ChartingList[chartingNum] = JsonUtility.FromJson<Charting>(chartingData);
	}

	public List<int> GetChartingData(LevelManager.Levels level) {
		if (level == LevelManager.Levels.level1) {
			return ChartingList[0].ChartingData;
		}
		else if (level == LevelManager.Levels.level2) {
			return ChartingList[1].ChartingData;
		}
		else if (level == LevelManager.Levels.level3) {
			return ChartingList[2].ChartingData;
		}
		else {
			Debug.LogError("Tried to load charting data for main menu");
			return new List<int>();
		}
	}

	private string GetFilePathName(int chartingNum) {
		return "ChartingData" + chartingNum;
	}
}

[System.Serializable]
public class Charting {
	public List<int> ChartingData;

	public static List<int> GenerateRandomizedCharting(int maxLanes, int numDroplets, int ticksInSong) {
		List<int> charting = new List<int>();
		int numFlies = ticksInSong - numDroplets;

		// Spawn Water
		for (int i = 0; i < ticksInSong; i++) {
			charting.Add(Random.Range(0, maxLanes));
		}

		// Spawn Flies
		List<int> chartingCopy = Enumerable.Range(0, ticksInSong).ToList();
		for (int i = 0; i < numFlies; i++) {
			int flyLane = Random.Range(maxLanes, maxLanes + maxLanes);
			int chartingCopyIndex = Random.Range(0, chartingCopy.Count);
			int indexToReplace = chartingCopy[chartingCopyIndex];
			chartingCopy.RemoveAt(chartingCopyIndex);
			charting[indexToReplace] = flyLane;
		}

		return charting;
	}

	public static List<int> GenerateRandomizedChartingLined(int maxLanes, int numDroplets, int ticksInSong) {
		List<int> charting = new List<int>();
		int numFlies = ticksInSong - numDroplets;
		int[] subtractOrAddArr = { -1, 1 };
		int lastLane = 0;

		// Spawn Water
		for (int i = 0; i < ticksInSong; i++) {
			int modifier = subtractOrAddArr[Random.Range(0, 2)];
			lastLane = Mathf.Clamp(lastLane + modifier, 0, maxLanes - 1);
			charting.Add(lastLane);
		}

		// Spawn Flies
		List<int> chartingCopy = Enumerable.Range(0, ticksInSong).ToList();
		for (int i = 0; i < numFlies; i++) {
			int flyLane = Random.Range(maxLanes, maxLanes + maxLanes);
			int chartingCopyIndex = Random.Range(0, chartingCopy.Count);
			int indexToReplace = chartingCopy[chartingCopyIndex];
			chartingCopy.RemoveAt(chartingCopyIndex);
			charting[indexToReplace] = flyLane;
		}

		return charting;
	}
}

