# Hospital V2 — Phase 7.2.4D.2 compatibility and fit review

## Project lead approval

**Phase 7.2.4D.2 — Completed and approved by the project lead.** The four acquired assets are approved for reuse with refinements. This section records the production direction approved after the trials. Preparation and placement remain pending.

| Candidate | Approved direction and verification still required |
| --- | --- |
| D02-C02 Stretcher | Preserve the adjustable backrest, side rails, mattress, pillow, lift mechanism, handles, wheels and clinical silhouette. Retain E1/E2 and the head-south orientation. Reduce 23,504 source triangles toward 12,000 during preparation. Verify pillow contact, wheel support, drip-pole clearance and equipment retention. |
| D05-C01 Crash Cart | Preserve red emergency styling, distinct defibrillator, five drawers, oxygen cylinder, IV pole and casters. Reduce 30,007 triangles toward 18,000. Keep E3 and its north-facing anchor. Trial the 26 mm local visual-root centering correction during preparation. Verify drawer access, equipment retention, floor contact and occupied-room clearance. Prepare a fictional static defibrillator display later. |
| D07-C01 Oxygen Cylinder | Preserve cylinder, carrier, wheels, retention straps, gauge and regulator at E12/E13. Verify parked stability, base support and retention. Differentiate cylinder, carrier, rubber, regulator and gauge finishes. Investigate texture consolidation and lower resolution. Retain original archive and CC0 record. |
| D09-C01 Fire Extinguisher | Preserve the red cylinder, handle, pin, gauge, hose and nozzle. Prepare a fictional label and slim hanger. Keep F1/F2/F3 and the 214 mm trial projection with 15 mm standoff and 6 mm nominal clearance. Verify actual mounting and door sweeps before placement. Keep geometry and textures economical. |

### D01 custom workstation requirements

D01-C02 acquisition was unavailable because Sketchfab displayed “Account creation is only available through Epic Games” and the project lead does not have an Epic Games account. Its visual and technical quality remain unevaluated. D01-C01 stays a documented reserve outside acquisition. The approved Phase 7.2.5 custom modular workstation resolves the external intake blocker.

- Realistic 19–22 inch office LCD, separate stand and base, full-size keyboard, wired optical mouse and simplified static cables.
- Matte charcoal and dark gray plastics, original fictional hospital management interface, static powered-on and powered-off variants.
- Proposed shared 1024 × 1024 atlas and approximately 1,500–3,000 triangles per assembly. Make components independently reusable where practical. Avoid unnecessary runtime scripts, animations and real-time lighting.
- Six assemblies at R1 ×2, N1 ×2, C1 ×1 and X2 ×1. Verify actual tabletop and component dimensions, cable routing and placement clearances before finalizing construction. Preserve approved coordinates.

Phase 7.2.4D.3 external asset preparation is next, awaiting separate authorization. The measured fit table and proposed directions below preserve the trial history. Existing Batch 1 decisions and all unresolved checks continue.

Four candidate sources measured in isolation. Placement plans below retain the approved centers and orientations. Total XZ margins are envelope size minus full rotated plan. These checks do not establish door sweep, patient access, drawer clearance, player travel or third-person camera fit in the occupied scene.

| Candidate | Placement / room | Approved envelope and direction | Actual oriented footprint or projection | Clearance and outcome |
| --- | --- | --- | --- | --- |
| D01-C02 | R1 ×2, Reception | Counter 0.90 × 3.20 m, faces east. Component target ~0.50 × 0.42 × 0.32 m W/H/D per set. | Package blocked. Approved custom two-station top remains to be prepared. | Worktop contact, monitor sightline, keyboard/mouse access, cable and dual-station clearance pending. |
| D01-C02 | N1 ×2, Nurse Station | Desk 0.72 × 1.90 m, faces east glazing. | Package blocked. Scheduled observation desk needs actual worktop. | Preserve glazing view and low observation profile. |
| D01-C02 | C1, Consultation | Desk 1.70 × 0.82 m, clinician north. | Package blocked. | Verify screen orientation, actual top and chair pullback later. |
| D01-C02 | X2, Examination | Desk 1.50 × 0.70 m, staff north. | Package blocked. | Verify hand/desk clearance and X1 approach later. |
| D02-C02 | E1 and E2, Emergency | 0.90 × 2.20 m each, head south. | 0.749417 × 2.086499 m world XZ both. | Total margins 150.6 / 113.5 mm. Static plan fits. Rail/door movement, patient approach, drip pole height and camera clearance pending. |
| D05-C01 | E3, Emergency | 0.90 × 0.57 m, faces north. | 0.867915 × 0.549661 m world XZ. | Total 32.1 / 20.3 mm. Source pivot puts +X at .460 m, 10 mm past a centered .450 m boundary. A 26.0 mm local visual-root centering offset is the proposed later correction, preserving the approved placement anchor and proportions. Check accessory margins and drawer pull-out. |
| D07-C01 | E12 and E13, Emergency | 0.45 × 0.45 m each, upright south of bays. | 0.198 × 0.216 m world XZ at the reference orientation. | Total 252 / 234 mm. Measured complete carrier and fittings fit. Verify restraint, parked floor contact and clearance from support/circulation. |
| D09-C01 | F1, main entrance south wall | North-facing at Y=1.15 m, max projection .220 m. | .169 m wide, .577 m tall, .214 m projection with 15 mm proxy standoff. | 6 mm projection reserve. Design slim secure bracket and check nearby door sweep and sign visibility. |
| D09-C01 | F2, Emergency north wall | South-facing at Y=1.15 m, max projection .220 m. | Same projection with reversed wall direction. | 6 mm projection reserve. Confirm hose and bracket against Emergency circulation. |
| D09-C01 | F3, Treatment south wall | North-facing at Y=1.15 m, max projection .220 m. | Same projection with north-facing wall direction. | 6 mm projection reserve. Confirm installed clearances. |

The extinguisher proxy was modeled at source-relative height. It represents all three wall directions after rotation and vertical translation to the documented 1.15 m reference. It does not resolve attachment or actual door opening. Existing EXIT and Floor 02 signage remains untouched and the approved separate F1–F3 plaques carry forward.

## Proposed production decisions

| Candidate | Outcome | Direction |
| --- | --- | --- |
| D01-C02 | **BLOCKED** | Reuse selected monitor/stand, keyboard and mouse only, subject to actual package and host fit. |
| D02-C02 | **CONDITIONAL** | Adapt the existing source, preserving functional bed, rails, grips and caster silhouettes. |
| D05-C01 | **CONDITIONAL** | Adapt the crash cart and its own defibrillator as one assembly. Retain separate movable nodes. |
| D07-C01 | **CONDITIONAL** | Reuse the existing carrier assembly with restrained preparation after retention validation. |
| D09-C01 | **CONDITIONAL** | Reuse the source with a slim custom wall bracket and original fictional label. |

Batch 1 selection remains unchanged. C01 trolley stays rejected. C02 remains conditional with custom fallback. D06 retains its 2,196-triangle reusable housing. D03 keeps its custom replacement within X1. D10 props remain separately reusable, X4 is their host, X5 remains a trolley, and the X4 ~7 mm depth discrepancy remains pending.

E16 rail overhang .77 m and fixture clearance, S1 outward chair trial .10–.15 m, D08 static curtain states, 4K atlas hold, source fidelity, monitor retention, instrument contact, couch step/access, door sweeps, player/camera clearance, final collisions and runtime profiling remain open.
