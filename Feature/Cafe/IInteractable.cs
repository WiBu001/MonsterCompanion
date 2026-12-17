using Godot;

// Anything in the café that can be clicked: residents now, gifts and the mailbox later
public interface IInteractable
{
    bool Contains(Vector2 point);
    void Interact();
}
