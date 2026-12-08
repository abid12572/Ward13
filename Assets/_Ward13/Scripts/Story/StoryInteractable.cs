using UnityEngine;

namespace Ward13.Story
{
    /// <summary>
    /// Marker for the hospital story's interactables (NPCs, easter eggs, the bed, door hints). Abid's
    /// PlayerInteraction also finds these by proximity (like doors), so the E prompt appears when you stand
    /// next to them and face them – no need to aim the camera exactly.
    /// </summary>
    public interface IStoryInteractable : IInteractable { }
}
