# Hospital V2 Phase 7.3.6C correction proposals

**C8 decision update.** Approval is limited to the documented C5, P25 and X4 target positions, including the three X4 prop translations. Keep N4 and all other systems as published. The project lead confirmed M1–M7 on the original configuration. Post-correction human acceptance and publication remain separate decisions. [Manual evidence](HOSPITAL_V2_PHASE_7_3_6C8_MANUAL_EVIDENCE.md)

No permanent correction was applied. The following candidates require separate project-lead approval.

| Proposal | Preferred next action | Alternative and benefit | Risks and regression checks |
|---|---|---|---|
| C-P01 Upper stair framing | Review capsule obstruction with final or representative character art, then test a reversible camera framing alternative if still needed. | Retain production setup if human testing is satisfactory. Compare low-arm visibility and neutral-pitch recovery. | Camera changes affect every room. Recheck threshold, stair rails, ceiling, turning and closure views for all characters. |
| C-P02 Lounge | Retain existing floor and controller. | Collect a higher-resolution movement/contact trace if human play shows a sustained issue. | Controller or floor changes risk traversal everywhere. Reproduce the same coordinates in both directions. |
| C-P03 Doors and routes | Preserve all locks, opens and current furnishing anchors. Use the documented wider routes. | Consider a scoped adjustment only if an intended approach fails manually. | Run a full two-sided E, prompt, latch, swing and camera regression before changing anything. |
| C-P04 C5 and P25 | Compare approval of C5 (18.5500, 0, 1.4355) and P25 (−16.6000, 0, 12.5645), maintaining their original rotations. | Retain their current anchors if bedside or operator access is reduced. Trial B gives closer wall alignment. | Check trim, foot support, drawer reach, normal player access and all door swings. |
| C-P05 X4 and N4 | Consider X4 (18.5600, 0, −6.5645) as an assembly. Retain N4 (−7.3700, 0, −2.4500). | Keep X4 original if nearby equipment access worsens. N4's 114.5 mm move gave little visual benefit. | Preserve all X4 accessory poses in host space and check component support and room access. |
| C-P06 IV and Nurse Station | Preserve materials and architecture. Complete moving-view verification and determine whether seated corridor observation is a design requirement. | Trial a narrow visual change only if a repeatable, material-specific problem persists. | Any change can affect IV appearances throughout Hospital V2. Verify all five installed bags and matched Nurse Station eye positions. |
| C-P07 NavMesh | Leave Hospital V2 production unbaked until the lead identifies AI routes. | If necessary, compare narrow, explicit door links or doorway settings in isolation. | Keep story closures closed. Do not treat the elevator as a vertical link. Test doors under both states and reverify temporary-data cleanup. |
