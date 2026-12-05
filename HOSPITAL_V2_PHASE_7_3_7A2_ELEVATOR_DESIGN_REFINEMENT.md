# Phase 7.3.7A2 — Elevator design refinement

| Baseline carried from live A1 verification | Dimension |
|---|---:|
| Cabin opening (X9.800–11.700) | 1.900 m |
| Clear opening height | 2.5216 m |
| Each existing parked leaf | 0.960 × 2.490 × 0.065 m |
| Proposed per-leaf travel | 0.975 m |
| Frame-to-leaf collider depth gap | 2.5 mm |
| Parked horizontal margin at either opening edge | 25 mm |

Prefer both previously measured sliding panels, installed metal finish, external CALL control and indicator, and the existing interior faceplate. Confirm reference materials and actual collider/renderer sweep before any interaction change. Initial trials remain parked open. Normal gameplay targets **initially closed**, with an external call and safe interior exit. The closed bodies fill the doorway; synchronized leaf motions update collision throughout. The right/left visual trim and pocket envelope need continuous swept-volume tests. The 2.5 mm gap is a geometric measurement only.

Proposed operational states are Closed, Opening, Open, Closing, Held or Reversing, and a separate Restricted story control state. A detected occupant holds open. An obstruction during closing reverses both leaves, with cooldown and a new clear check before closing resumes. Repeated calls should coalesce and leave interaction state predictable. Verify engagement and safe exit from both sides with existing Input System and all three production controllers, no forced displacement, crushing or entrapment. Use the existing IInteractable pattern and adapt only elevator-specific targeting by approval. Preserve hinged-door behavior.

Existing Floor 02 remains restricted. The Floor 13 control and Ward 13 scene loading remain gated by separately approved narrative state. Ordinary call, crossing and exit should never invoke a scene transition. A complete gate covers opening and closing render/collider envelopes, fixtures, guidance, player occupancy, camera recovery, closed-default save/reload, repeat interaction and available interior exit. No motion, trigger or contact trial ran in A2. Reference [A1 measurements](HOSPITAL_V2_PHASE_7_3_7A_ENVIRONMENTAL_AUDIT.md) and [visual evidence](HOSPITAL_V2_PHASE_7_3_7A2_VISUAL_REVIEW.html).
