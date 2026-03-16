using UnityEngine;
using FMODUnity;

public class FMODEvents : Singleton<FMODEvents> {
	[field: Header("Music")]
	[field: SerializeField] public EventReference Menu_Track { get; private set; }
	[field: SerializeField] public EventReference Sunflower_Track { get; private set; }
	[field: SerializeField] public EventReference Lavender_Track { get; private set; }
	[field: SerializeField] public EventReference Rose_Track { get; private set; }

	[field: Header("Level Sounds")]
	[field: SerializeField] public EventReference Metronome_sfx { get; private set; }
	[field: SerializeField] public EventReference DropletCatch_sfx { get; private set; }
	[field: SerializeField] public EventReference DropletFall_sfx { get; private set; }
	[field: SerializeField] public EventReference DropletMiss_sfx { get; private set; }
	[field: SerializeField] public EventReference FlyHurt_sfx { get; private set; }
	[field: SerializeField] public EventReference Lose_sfx { get; private set; }
	[field: SerializeField] public EventReference Pause_sfx { get; private set; }
	[field: SerializeField] public EventReference Unpause_sfx { get; private set; }
	[field: SerializeField] public EventReference Win_sfx { get; private set; }

	[field: Header("Menu Sounds")]
	[field: SerializeField] public EventReference Click_sfx { get; private set; }
	[field: SerializeField] public EventReference LavenderTransition_sfx { get; private set; }
	[field: SerializeField] public EventReference RoseTransition_sfx { get; private set; }
	[field: SerializeField] public EventReference SunflowerTransition_sfx { get; private set; }
	[field: SerializeField] public EventReference ScribbleTransition_sfx { get; private set; }
}