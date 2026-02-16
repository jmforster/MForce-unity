namespace MForce.Unity
{
	using UnityEngine;

	using System;
	using System.Collections.Generic;
	using System.Numerics;

	using MForce.Base;
	using MForce.Sound;
	using MForce.Utility;
	using MForce.Sound.Instrument;
	using MForce.Music;
	using MForce.Music.Figure;
	using MForce.Music.Compose;

	using MForce.Unity.Audio;
	using MForce.Unity.Graph;
	using MForce.Unity.UI;
	using MForce.Unity.Wrapper;

	using MathNet.Numerics.IntegralTransforms;

	public class SoundController : MUnityComponent, INotePlayer
	{
		public AudioAdapter Audio_Adapter;

		[Header("Single_Note")]
		public float Note;
		public float Duration;

		[Header("Passage")]
		public string Passage_String;
		public int Octave;
		public float Bpm;

		[Header("Chords")]
		public string Chords_String;
		public string Def_Chord_Grp;
		public string Figure;
		public int Inversion = 0;
		public int Spread = 0;
		public float Chord_Delay = 0;

		[Header("Drums")]
		public string Pattern;
		public int Repeats;

		[Header("Piece")]
		public string Key_Name;
		public string Meter;
		public string Composer;

		public string FileName;

		private ISoundSource Source;
		private ValueCacheManager CacheMgr;

		private VMeterDisplay Display;
		private LBKeyboard KPlayer;
		private TimeSync Sync;

		private bool Playing, Recording, Note_Mode;

		private int ChannelNum;

		private Articulation Articulation;

		private float[] Samples;

		private EqualTemperament ET = new EqualTemperament();

		private float Rate = MConfig.VALUES_PER_SECOND;

		private static readonly string NoteString = "CdDeEFgGaAbB";
		private static readonly string DurString = "tseqhwdf";
		private static readonly float[] Durations = new float[] { 0.125f, 0.25f, 0.5f, 1, 2, 4, 8, 16 };

		private void Start()
		{
			Initialize();
		}

		private void OnValidate()
		{
		}

		private void Initialize()
		{
			Audio_Adapter.Initialize();

			Source = Audio_Adapter.GetSource();
			if (Debugging) MDebug.Log("SC.Init - Set Source to AA.Source, source = " + Source);

			// Display
			Display = FindObjectOfType<VMeterDisplay>();
			if (Display == null)
			{
				Debug.LogWarning("Missing VMeterDisplay - source values will not display unless added to Hierarchy!");
			}

			// Key note player
			KPlayer = FindObjectOfType<LBKeyboard>();
			if (KPlayer != null)
			{
				KPlayer.Initialize();
				KPlayer.SetNotePlayer(this);
			}
			else
			{
				Debug.LogWarning("Missing LBKeyboard - realtime event playing will fail unless added to Hierarchy!");
			}

			// Time sync
			TimeSyncWrapper tsWrapper = FindObjectOfType<TimeSyncWrapper>();
			if (tsWrapper != null)
			{
				Sync = tsWrapper.GetTimeSync();
			}
			else
			{
				Debug.LogWarning("Missing TimeSyncWrapper - realtime event playing will fail unless added to Hierarchy!");
			}

			if (Display != null)
			{
				CacheMgr = new ValueCacheManager(Source);
				Display.Initialize(CacheMgr);

				Display.DrawMeters();
			}

			Initialized = true;
		}

		public void Generate()
		{
			if (Debugging) Debug.Log("Generate clicked.");

			Audio_Adapter.Stop();

			// Exit note mode
			if (Note_Mode) SetNoteMode(false);

			CacheMgr.Reset();

			if (!Composer.Equals(""))
			{
				GeneratePiece();
			}
			else if (!Passage_String.Equals(""))
			{
				GeneratePassage();
			}
			else if (!Chords_String.Equals(""))
			{
				GenerateChordSequence();
			}
			else if (!Pattern.Equals(""))
			{
				GenerateDrumSequence();
			}
			else
			{
				GenerateNote();
			}
		}

		private void GenerateNote()
		{
			MNote note = new MNote(Note, 1, Duration);

			GenerateNotes(new MNote[] { note });
		}

		private void GeneratePassage()
		{
			int octave = Octave;
			int noteNum;
			float duration = 0;

			List<MNote> notes = new List<MNote>();

			// Be kind to users forgetting trailing space
			if (!(Passage_String.Substring(Passage_String.Length - 1, 1).Equals(" ") || Passage_String.Substring(Passage_String.Length - 1, 1).Equals(".")))
			{
				Passage_String += " ";
			}

			for (int i = 0; i < Passage_String.Length; i += 3)
			{
				if (Debugging) Debug.Log("SC.GenerateNotes: Passage_String = " + Passage_String + " [" + Passage_String.Length + "]");
				string cmd = Passage_String.Substring(i, 3);

				if (cmd.Substring(0, 1) == "O")
				{
					// Change octave
					if (cmd.Substring(1, 1) == "+")
					{
						octave++;
					}
					else
					{
						octave--;
					}
				}
				else
				{
					// Play note
					noteNum = (octave + 1) * 12 + NoteString.IndexOf(cmd.Substring(0, 1));

					duration = CalcDuration(cmd.Substring(1), Bpm);

					notes.Add(new MNote(noteNum, 1, duration));
				}
			}

			GenerateNotes(notes.ToArray());
		}

		private void GenerateNotes(MNote[] notes)
		{
			ISoundSource source = Source;

			List<float[]> samples = new List<float[]>();

			int sampleCount = 0;

			if (Debugging) Debug.Log("SC.GenerateNotes: Notes.Length = " + notes.Length);

			for (int i = 0; i < notes.Length; i++)
			{
				if (Debugging) Debug.Log("SC.GenerateNotes: Note " + i + ": " + notes[i].GetNoteNumber() + " / " + notes[i].GetDuration());

				// TODO: Cleanup pending, for now let's be explicit!
				if (source is StereoMixer)
				{
					StereoMixer mixer = (StereoMixer) source;

					for (int j = 0; j < mixer.GetInputChannelCount(); j++)
					{
						// TODO: Settle this! Can a channel have anything other than an Instrument plugged into it?
						IInstrument inst = (IInstrument) mixer.GetInputChannel(j).GetSource();

						PrepareNoteSource(inst, notes[i]);
					}
				}
				else if (source is IInstrument)
				{
					PrepareNoteSource((IInstrument) source, notes[i]);
				}
				else if (source is SimpleSoundSource)
				{
					source = new SimpleInstrument(((SimpleSoundSource) source).GetValueSource());
				}

				samples.Add(Source.GetNextSamples((int) Mathf.Round(notes[i].GetDuration() * Rate)));
				sampleCount += samples[samples.Count - 1].Length;
			}

			Samples = new float[sampleCount];
			sampleCount = 0;

			for (int i = 0; i < samples.Count; i++)
			{
				Array.Copy(samples[i], 0, Samples, sampleCount, samples[i].Length);
				sampleCount += samples[i].Length;
			}

			if (Display != null)
			{
				Display.ClearAll();
				Display.DrawValues();
			}

			// Some kinda testing???
			// CalcFFT();
		}

		// TODO: So much cleanup
		private void PrepareNoteSource(IInstrument source, MNote note)
		{
			source.SetEvent(note);
		}

		private void GenerateChordSequence()
		{
			int octave = Octave;

			List<Chord> chords = new List<Chord>();

			// Be kind to users forgetting trailing space
			/*
			if (!(Chords_String.Substring(Chords_String.Length - 1, 1).Equals(" ") || Chords_String.Substring(Chords_String.Length - 1, 1).Equals(".")))
			{
				Chords_String += " ";
			}
			*/

			string[] tokens = Chords_String.Split(' ');

			if (Debugging) Debug.Log("SC.GenerateChordSequence: Chords_String = " + Chords_String + " [" + Chords_String.Length + "]");

			string chordName, chordGrp, durStr;

			Chord chord;

			for (int i = 0; i < tokens.Length; i++)
			{
				if (Debugging) Debug.Log("}}} SC Parsing chords string, i = " + i + ", token = " + tokens[i]);

				if (tokens[i].Substring(0, 1) == "O")
				{
					// Change octave
					if (tokens[i].Substring(1, 1) == "+")
					{
						octave++;
					}
					else
					{
						octave--;
					}
				}
				else
				{
					// Play chord

					string[] subtokens = tokens[i].Split('_');

					chordName = subtokens[0];

					if (subtokens.Length == 3)
					{
						chordGrp = subtokens[1];
						durStr = subtokens[2];
					}
					else
					{
						// use default
						chordGrp = Def_Chord_Grp;
						durStr = subtokens[1];
					}

					// TODO: Temporary, translate short chord group to dictName
					switch (chordGrp)
					{
						case "g4":
							chordGrp = "Guitar-Bar-4";
							break;
						case "g5":
							chordGrp = "Guitar-Bar-5";
							break;
						case "g6":
							chordGrp = "Guitar-Bar-6";
							break;
					}
					chord = ChordUtil.GetChord(chordGrp, chordName, octave, Inversion, CalcBeats(durStr)); ;

					chords.Add(chord);
				}
			}

			GenerateChords(chords.ToArray());
		}

		private void GenerateChords(Chord[] chords)
		{
			List<float[]> samples = new List<float[]>();

			int sampleCount = 0;

			if (Debugging) Debug.Log("SC.GenerateChords: Chords.Length = " + chords.Length);

			for (int i = 0; i < chords.Length; i++)
			{
				if (Debugging) Debug.Log("SC.GenerateChords: Chord " + i + ": " + chords[i].GetRoot() + " / " + chords[i].GetChordDef() + " / " + chords[i].GetDuration());

				// TODO: Same "settle this" as noted everywhere...
				if (Source is StereoMixer)
				{
					StereoMixer mixer = (StereoMixer) Source;

					for (int j = 0; j < mixer.GetInputChannelCount(); j++)
					{
						IInstrument inst = (IInstrument) mixer.GetInputChannel(j).GetSource();

						PrepareChordSource(inst, chords[i]);
					}
				}
				else
				{
					PrepareChordSource((IInstrument) Source, chords[i]);
				}

				samples.Add(Source.GetNextSamples((int) Mathf.Round(chords[i].GetDuration() * 60 / Bpm * Rate)));

				if (Debugging) Debug.Log("}}} samples count now " + samples.Count + ", samples[" + (samples.Count - 1) + "].length = " + samples[samples.Count - 1].Length);
				sampleCount += samples[samples.Count - 1].Length;
			}

			Samples = new float[sampleCount];
			sampleCount = 0;

			for (int i = 0; i < samples.Count; i++)
			{
				Array.Copy(samples[i], 0, Samples, sampleCount, samples[i].Length);
				sampleCount += samples[i].Length;
			}

			if (Display != null)
			{
				Display.ClearAll();
				Display.DrawValues();
			}

			// Some kinda testing???
			// CalcFFT();
		}

		// TODO: So much cleanup
		private void PrepareChordSource(IInstrument inst, Chord chord)
		{
			if (Debugging) Debug.Log("SC.PrepareSource, call MEventPlayer.SetEvent with " + chord);
			// EventSequence sequence = (new ChordPlayer()).GetNoteSequence(chord, Chord_Delay);
			// NOTE: Bpm is ignored currently

			EventSequence sequence;

			if (!Figure.Equals(""))
			{
				string figure = Figure;

				if (figure.Equals("Josie")) figure += chord.GetDuration().ToString();

				sequence = (new ChordPlayer()).GetNoteSequence(chord, ChordFigure.GetChordFigure(figure), Bpm);
			}
			else
			{
				sequence = (new ChordPlayer()).GetNoteSequence(chord, Chord_Delay);
			}

			inst.SetEventSequence(sequence);
		}

		private void GenerateDrumSequence()
		{
			int sampleCount = 0;

			DrumFigure drumFigure = DrumFigure.GetDrumFigure(Pattern);

			EventSequence sequence = (new DrumPlayer()).GetHitSequence(drumFigure, Repeats, Bpm);

			// temp
			for (int i = 0; i < sequence.GetEventCount(); i++)
			{
				SequencedEvent ev = sequence.GetEvent(i);
				DrumHit hit = (DrumHit) ev.GetEvent();
				Debug.Log("Hit #" + i + ": startTime = " + ev.GetStartTime() + ", drumNum = " + hit.GetDrumNumber() + ", dur = " + hit.GetDuration() + ", vel = " + hit.GetVelocity());
			}

			((MonoInstrument) Source).SetDrumSequence(sequence);

			Samples = Source.GetNextSamples((int) Mathf.Round(drumFigure.GetTotalTime().GetValue() * 60 / Bpm * Rate));

			if (Display != null)
			{
				Display.ClearAll();
				Display.DrawValues();
			}

			// Some kinda testing???
			// CalcFFT();
		}

		private void GeneratePiece()
		{
			// TODO: Reflect Composer from name
			IComposer composer = new ClassicalComposer();

			Piece piece = new Piece();
			piece.SetKey(Key.GetKey(Key_Name));

			Part part = new Part(MTimeUnit.Beats);
			part.SetName("Melody");
			piece.AddPart(part);

			composer.Compose(piece);

			Passage passage = piece.GetPart(0).GetPassage(0);

			if (Debugging) Debug.Log("SC.GeneratePiece - passing = " + passage.ToString());

			IElementCollection coll = piece.GetPart(0).GetElements();

			if (Debugging) Debug.Log("  element count = " + coll.GetCount());

			MNote[] notes = new MNote[coll.GetCount()];
			INote note;

			for (int i = 0; i < coll.GetCount(); i++)
			{
				note = (INote) coll.GetElement(i).GetElementDef();
				notes[i] = new MNote(note.GetPitch().GetNoteNumber(), 1, note.GetLength().GetValue() * 60 / Bpm);
			}

			MNote note1 = notes[0];

			if (Debugging) Debug.Log("  note 1: pitch = " + note1.GetNoteNumber() + ", vel = " + note1.GetVelocity() + " dur = " + note1.GetDuration());

			GenerateNotes(notes);
		}

		public void Play()
		{
			if (Debugging) Debug.Log("Play clicked.");

			if (Note_Mode)
			{
				if (Debugging) Debug.Log("  ... in Note Mode, so, ignored!");
				return;
			}

			PlaySamples();
		}

		private void PlaySamples()
		{
			Audio_Adapter.SetSource(new ClipSoundSource(Source is StereoMixer ? 2 : 1, Samples));
			Audio_Adapter.Play();
		}

		public void Save()
		{
			if (Debugging) Debug.Log("Save clicked");

			AudioClip clip = AudioClip.Create("Clip", (int) Mathf.Round(Duration * Rate) * 2, 2, (int) Rate, false);
			clip.SetData(Samples, 0);

			string fName = "audio/" + FileName + AudioSettings.dspTime + ".wav";
			WavUtil.FromAudioClip(clip, (fName), true);

			Debug.Log("Saved " + fName);
		}

		public void TogglePlay()
		{
			if (Debugging)	Debug.Log("Toggle Play clicked, source = " + Source);

			// Only works for SimpleSoundSource for now
			if (Source is SimpleSoundSource)
			{
				if (Playing)
				{
					Audio_Adapter.Stop();
					Playing = false;
					if (Display != null)
					{
						Display.Enable();
					}
				}
				else
				{
					if (Display != null)
					{
						Display.Disable();
					}
					Audio_Adapter.SetSource(Source);
					Audio_Adapter.Play();
					Playing = true;
				}
			}
		}

		public void ToggleRecord()
		{
			if (Note_Mode)
			{
				SetRecord(!Recording);
			}
		}

		// TODO: Evaluate + check Display stuff
		private void SetRecord(bool recording)
		{
			if (Debugging) Debug.Log("Set record mode to " + recording);

			if (Display != null)
			{
				if (recording)
				{
					Display.Disable();
				}
				else
				{
					Display.Enable();
					Display.DrawValues();
				}
			}

			Recording = recording;
		}

		private void SetNoteMode(bool mode)
		{
			//if (Debugging)
				Debug.Log("Set note mode to " + mode);

			Note_Mode = mode;

			if (KPlayer != null)
			{
				if (Note_Mode)
				{
					Audio_Adapter.SetSource(Source);

					Source.SetTimeSync(Sync);

					//if (Debugging)
						Debug.Log("Note mode, source = " + Source);

					KPlayer.Enable();
					//CacheMgr.Reset();
					if (Display != null)
					{
						Display.Disable();
					}

					Note_Mode = true;
					// SetRecord(false);

					Audio_Adapter.Play();
				}
				else
				{
					KPlayer.Disable();
					Note_Mode = false;
					if (Display != null)
					{
						Display.Enable();
					}
				}
			}
		}

		public void NextInstrument()
		{
			// Does nothing if source is not a mixer
			if (Source is StereoMixer)
			{
				ChannelNum = (ChannelNum + 1) % ((StereoMixer) Source).GetInputChannelCount();
			}
		}

		public void SelectInstrument(int index)
		{
			// Does nothing if source is not a mixer
			if (Source is StereoMixer)
			{
				if (index >= 0 && index < ((StereoMixer) Source).GetInputChannelCount())
				{
					ChannelNum = index;
				}
			}
		}

		public void NextArticulation()
		{
			// TODO: Make it an INT?
			Articulation = Articulation == Articulation.Pick ? Articulation.Pluck : Articulation.Pick;
		}

		public void PlayNote(int noteNum, float duration)
		{
			PlayNote(noteNum, duration, AudioSettings.dspTime);
		}

		public void PlayNote(int noteNum, float duration, double startTime)
		{
			//if (Debugging)
				Debug.Log("Controller.PlayNote, noteNum = " + noteNum + ", freq = " + ET.GetFrequency(noteNum) + ", duration = " + duration);

			MNote note = new MNote(noteNum, 1, duration, Articulation);

			if (Source is StereoMixer)
			{
				IInstrument inst = (IInstrument) ((StereoMixer) Source).GetInputChannel(ChannelNum).GetSource();

				inst.ScheduleEvent(note, startTime);
			}
			else if (Source is IInstrument)
			{
				IInstrument inst = (IInstrument) Source;

				inst.ScheduleEvent(note, startTime);
			}
			else
			{
				// TODO: uh.. what is all this?
				CacheMgr.Reset();

				PrepareNoteSource((IInstrument) Source, note);

				Samples = Source.GetNextSamples((int) Mathf.Round(duration * Rate));

				if (Display != null)
				{
					Display.ClearAll();
					Display.DrawValues();
				}

				PlaySamples();
			}
		}

		public void DisplayValues()
		{
			if (Display != null)
			{
				Display.ClearAll();
				Display.DrawValues();
			}
		}

		public void ZoomIn()
		{
			if (Display != null)
			{
				Display.ZoomIn();
			}
		}

		public void ZoomOut()
		{
			if (Display != null)
			{
				Display.ZoomOut();
			}
		}

		public void ScrollLeft()
		{
			if (Display != null)
			{
				Display.ScrollLeft();
			}
		}

		public void ScrollRight()
		{
			if (Display != null)
			{
				Display.ScrollRight();
			}
		}

		public void Roll()
		{
			Display.Roll();
		}

		public void ToggleNoteMode()
		{
			if (Debugging) Debug.Log("SC ToggleNoteMode...");
			SetNoteMode(!Note_Mode);
		}

		public void Log(String msg)
		{
			Debug.Log(msg);
		}

		private float CalcDuration(string noteStr, float bpm)
		{
			float dur = Durations[DurString.IndexOf(noteStr.Substring(0, 1))] * 60 / bpm;

			if (noteStr.Length == 2)
			{
				dur *= noteStr.Substring(2, 1).Equals(".") ? 1.5f : 1.25f;
			}

			return dur;
		}

		private float CalcBeats(string durStr)
		{
			float beats = Durations[DurString.IndexOf(durStr.Substring(0, 1))];

			if (durStr.Length == 2)
			{
				beats *= durStr.Substring(1, 1).Equals(".") ? 1.5f : 1.25f;
			}

			return beats;
		}


		public void CalcFFT()
		{
			//Complex[] cSamples = new Complex[Samples.Length];
			Complex[] cSamples = new Complex[400];
			//		for (int i = 0; i < Samples.Length; i++)
			for (int i = 4000; i < 4400; i++)
			{
				//			cSamples[i] = new Complex(Samples[i], 0);
				cSamples[i - 4000] = new Complex(Samples[i], 0);
			}
			Fourier.Forward(cSamples, FourierOptions.NoScaling);
			for (int i = 0; i < cSamples.Length / 2; i++)
			{
				Debug.Log(i + " >" + Samples[4000 + i] + " / " + ((double) 2 / cSamples.Length) * Math.Abs(Math.Sqrt(Math.Pow(cSamples[i].Real, 2) + Math.Pow(cSamples[i].Imaginary, 2))));
			}
		}
		/*
		public override void Test()
		{
			if (Test_Component != null)
			{
				Test_Component.Test();
			}
		}
		*/
	}
}