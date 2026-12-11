public interface IStage
{
	bool isFinished { get; }

	void begin();

	void operate();

	void end();
}
