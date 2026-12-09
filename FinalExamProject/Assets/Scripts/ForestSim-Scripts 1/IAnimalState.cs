// State pattern: every behaviour (Idle, Wander, Flee, Dying...) implements this interface.
public interface IAnimalState
{
    void Enter(Animal animal);
    void Tick(Animal animal);   // called every frame by Animal.Update
    void Exit(Animal animal);
}
