namespace MForce.Unity
{
	using UnityEngine;

	/*
	 * Low-budget keyboard - uses computer keyboard to play notes
	 */
	public class LBKeyboard : MUnityComponent, IKeyboardInputListener
	{
		public string Part;
		public double Delay;
		public float Percent;

		private INotePlayer Player;

		private bool Enabled;

		private static readonly string NoteKeys = "q2w3er5t6y7ui9o0p[=]";
		private static readonly string ActionKeys = "ghvbaz>";
		private static readonly string NoteString = "CdDeEFgGaAbB";
		private static readonly string DurString = "sSeEqQhHwWd";

		private int Octave;
		private float Duration;

		private void OnValidate()
		{
		}

		// Called by Controller
		public void Initialize()
		{
			InputReader reader = FindObjectOfType<InputReader>();
			reader.AddKeyboardInputListener(this);

			Duration = 0.5f;
			Octave = 4;

			Initialized = true;
		}

		public void SetNotePlayer(INotePlayer player)
		{
			Player = player;
		}

		public void Enable()
		{
			if (Debugging) Debug.Log("LBKeyboard enabled.");
			Enabled = true;
		}

		public void Disable()
		{
			if (Debugging) Debug.Log("LBKeyboard disabled.");
			Enabled = false;
		}

		public void KeyPressed(char c)
		{
			if (Enabled)
			{
				if (Debugging) Debug.Log("Key " + c + " pressed.");

				if (NoteKeys.IndexOf(c) > -1)
				{
					HandleNoteKey(NoteKeys.IndexOf(c));
				}
				else if (ActionKeys.IndexOf(c) > -1)
				{
					HandleActionKey(c);
				}
			}
		}

		private void HandleNoteKey(int noteNum)
		{
			int absNoteNum = (Octave + 1) * 12 + noteNum;

			if (Debugging)	Debug.Log("KNP: Play note: noteNum = " + absNoteNum + ", dur = " + Duration);

			Player.PlayNote(absNoteNum, Duration);
		}

		private void HandleActionKey(char c)
		{
			if (c == 'g')
			{
				Octave--;

				if (Debugging) Debug.Log("KNP: Decrease octave to " + Octave);
			}
			else if (c == 'h')
			{
				Octave++;

				if (Debugging) Debug.Log("KNP: Increase octave to " + Octave);
			}
			else if (c == 'v')
			{
				Duration /= 2;

				if (Debugging) Debug.Log("KNP: Decrease duration to " + Duration);
			}
			else if (c == 'b')
			{
				Duration *= 2;

				if (Debugging) Debug.Log("KNP: Increase duration to " + Duration);
			}
			else if (c == 'a')
			{
				Player.NextArticulation();

				if (Debugging) Debug.Log("KNP: Next articulation");
			}
			else if (c == 'z')
			{
				Player.NextInstrument();

				if (Debugging) Debug.Log("KNP: Next instrument");
			}
			else if (c == '>')
			{
				PlayPart();
			}
		}

		public void PlayPart()
		{
			int oct = Octave;

			int noteNum;
			float duration = 0;
			double startTime = AudioSettings.dspTime + Delay;

			for (int i = 0; i < Part.Length; i += 2)
			{
				string cmd = Part.Substring(i, 2);
				if (cmd.Substring(0, 1) == "O")
				{
					if (cmd.Substring(1, 1) == "+")
					{
						Octave++;
					}
					else
					{
						Octave--;
					}
				}
				else
				{
					noteNum = (Octave + 1) * 12 + NoteString.IndexOf(cmd.Substring(0, 1));
					string durStr = cmd.Substring(1, 1);

					// TODO: Make this smart
					if (durStr == "s")
					{
						duration = 0.125f;
					}
					else if (durStr == "S")
					{
						duration = 0.18625f;
					}
					else if (durStr == "e")
					{
						duration = 0.25f;
					}
					else if (durStr == "E")
					{
						duration = 0.375f;
					}
					else if (durStr == "q")
					{
						duration = 0.5f;
					}
					else if (durStr == "Q")
					{
						duration = 0.75f;
					}
					else if (durStr == "h")
					{
						duration = 1;
					}
					else if (durStr == "H")
					{
						duration = 1.5f;
					}
					else if (durStr == "w")
					{
						duration = 2;
					}
					else if (durStr == "W")
					{
						duration = 3;
					}
					else if (durStr == "d")
					{
						duration = 4;
					}

					Player.PlayNote(noteNum, duration * Percent, startTime);
					startTime += duration;
				}
			}

			Octave = oct;
		}
	}
}