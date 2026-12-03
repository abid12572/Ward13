# Ward 13 project context

Ward 13 is an existing single-player survival horror semester project in Unity 6000.6.2f1. It uses C#, URP, the Unity Input System, Git, and GitHub. The expected development branch is `ward13_ai_development`. Individual GitHub contributions are required for assessment.

| Team member | Responsibility |
|---|---|
| Syed Abid Raza | Project lead, core gameplay, environment development, and system integration |
| Areeba Zeb | UI design and development |
| Syed Zill e Haider Abbas | AI, audio, and assigned gameplay development |

## Active development hardware

The project lead upgraded the development laptop to 16 GB RAM. The target remains eighth-generation Intel Core i5 with Intel UHD Graphics 620 and nominal 256 GB SSD, assuming storage is unchanged. Use 16 GB for future development benchmarks and preserve original hardware records for historical measurements. Continue profiling CPU, GPU, render submissions and texture memory on integrated graphics.

## Story and progression

The player chooses Abid, Areeba, or Haider. After an accident, the selected character is admitted to a hospital and hears rumours about Ward 13. A security guard warns them against selecting floor 13. At night they select it in the elevator, the lights go out, and they become trapped. They must uncover what happened, survive encounters with Dr. Hale, and escape. Preserve the ward's isolation and avoid introducing friendly NPCs inside it.

Main Menu → Character Selection → Normal Hospital → Elevator → Ward 13 → Core Puzzles → Dr. Hale Encounters → Final Escape.

Normal exploration is third-person, with first-person document reading and inspection. The main route uses walking and running, interactive doors and key locks, inventory and pickups, documents and environmental storytelling, puzzle progression, enemy patrol and detection, chasing and searching, hiding, atmospheric events, and a final escape. Optional rooms, documents, scares, and secondary enemy complexity follow the main playable route.

## Hospital V2 design

The normal hospital should initially feel believable and operational. Reserve the stronger horror atmosphere for Ward 13. The approved layout includes a reception and waiting lobby, main lobby, central junction, patient and clinical wings, emergency department, nurse station, staff area, storage, treatment wing, patient rooms, stairwell, elevator, and connecting corridors.

Reuse suitable assets, textures, materials, and architectural prefabs from the imported MadDuck Modular 3D Hospital Environment pack and the existing project. Use the approved design for construction. The handover supplies the department list and construction sequence. The audit did not locate a separate dimensioned floor plan in the workspace.

Hospital V2 uses clean white tile in its approved public and clinical zones, green tile in the approved patient and staff zones, and separate finishes for the elevator and stairs. Keep normal-hospital grading and local reflection probes scoped to Hospital V2. Preserve the project’s shared development and gameplay quality options, and assess visual quality on the intended dedicated-GPU laptop.

The south entrance and the Floor 02 stair door are permanent story closures in Hospital V2. Both retain solid double doors without an interaction component. The numbered D08 doorway at the bottom of the stairwell still works normally. Future Ward 13 locks and keys use their existing gameplay systems.
