namespace MForce.Unity
{
	public interface INotePlayer
	{
		void PlayNote(int noteNum, float duration);
		void PlayNote(int noteNum, float duration, double startTime);
		void NextArticulation();
		void NextInstrument();
		void SelectInstrument(int index);
	}
}