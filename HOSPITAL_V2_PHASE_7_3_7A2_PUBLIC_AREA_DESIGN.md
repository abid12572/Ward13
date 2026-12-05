# Phase 7.3.7A2 — Public area design

B concentrates usable furniture at perimeter destinations. Keep the active centreline legible, give the south lobby a focal edge, and use selective wall content to mark junctions. Use the [placement register](HOSPITAL_V2_PHASE_7_3_7A2_CANDIDATE_PLACEMENT_REGISTER.csv) for exact trial anchors and [shared evidence](HOSPITAL_V2_PHASE_7_3_7A2_VISUAL_REVIEW.html) for views. Proposed floor anchors use Y=0 at seven sampled centres.

| Area | Existing arrangement and architectural reading | Proposed treatment and protected space |
|---|---|---|
| Main Lobby | D01 and EXIT anchor the south wall, four freestanding piers create rhythm, and G1 marks the east side. The central tile field is visually empty and supports the spine. F1 remains accessible. | Three plants: south-side focal edge, east inner pier outside its active lane, and west perimeter transition. Add a south wall clock and enlarge G1 hierarchy in place. Keep through lane, D01 approach, F1 and all pier turns clear. |
| Reception | Counter fascia, two workstations and working-side seating establish the destination. The counter and pier define a queue and staff entry that remain open. | One bin at the perimeter near the west lobby pier. No counter-top clutter or queue divider. Test player/camera line to public fascia and staff-side route before exact placement approval. |
| Waiting | Two oriented benches, adjacent service and G3. East backing supports the seating line. W3 is intentionally open. | One bin at south service perimeter separated from W3. Preserve seat approach, W3 companion bay and turning room. No benches in the W3 wall run. |
| Lobby Overflow | O1/O2 and O3 use the southwest perimeter. South wall G10 can visually anchor an extended seating group. | One bench at X−9.60 and a hygiene panel above the seating zone, plus one plant on west perimeter away from O3. Preserve O1/O2 seating approaches and meaningful spacing. Keep open transition toward lobby. |
| Central Junction | G4 is the main decision surface at the corridor branch. Open tile field and sightlines to both wings are functional. | Preserve zero floor additions at the junction. Refresh typography in the signage design scope and keep the visible turn open. |

## Corridors and approaches

| Route | Width or evidence | Design disposition |
|---|---|---|
| Core spine | 6.8 m historical clear. Open intersection inflates individual rays. | Keep all floor area free. G1 and G4 carry the decisions. |
| North Gallery | 3.8 m plan section. At X7.50 the Y1.75 ray hit north backing Z12.90. | One appointment/hygiene panel where it does not compete with G5/D07. No bench or freestanding plant. |
| Patient approach | 4.3 m plan, D03 on west side. | Add the required header. Preserve passage to both patient destinations and keep capacity for companion movement. |
| Patient Room 01 spur | 3.2 m plan. D02 opening is much narrower. | Reserve for turning and door access. Room sign only. |
| West cross | Two opposing Y1.0 rays at X−10 total 3.8 m. A separate Y0.9 rail backing point hit Z−3.10 at X−18. | Investigate one short rail west of D04. Up to 100 mm projection shrinks a nominal 3.80 m section to 3.70 m locally. Omit unless approved walking clearance is shown to remain fully available. |
| Clinical concourse | 5.8 m plan. Glazing, D05 and clinical turns are functional sightlines. | Keep floor and glazing clear. Add required room headers. A separate directional repeater requires evidence of missed turns. |
| South clinical cross | Live measured 3.8 m at X13 along Z, backing at mount Y1.75. | One health information panel off the doorway centreline; D12/D13 approach and G9 retain priority. |
| Treatment approach | Junction with a double door and broad intersecting gallery; capped lateral rays did not establish closure width. | Room header only, preserve equipment movement and parked/swept door area. |
| Elevator approach | Live apron cross section 5.30 m at Z15.20. | One wall clock. Keep call button, entry apron, pockets and potential queue clear. |
| Stairwell approach | One live lateral boundary 3.05 m from sampled centre; opposite ray reached cap. | Stairwell ID only. Maintain handrail, landing and sightline. |
| Emergency approach | Cross-corridor routes and D11 double door; existing G7 side identification. | No floor objects. Add threshold ID and preserve emergency route. |
| Staff approach | Open intersection, two capped lateral rays. | Add D12 ID. No furnishing that legitimizes the previously unsuitable pier shortcut. |
| Storage approach | Right-side sample hit 2.05 m, other ray capped. | D13 ID only. Keep stock movement and hinge sweep clear. |

## What the probes establish

Seven Unity collider overlap boxes approximate the floor assets at their candidate positions and intended yaw. They exclude triggers and leave a 15 mm floor gap in the query volume. All returned zero hits and floor Y0.000 at their centres. Four lateral rays per region sampled current obstacles at Y0.45; a miss means farther than 8 m on that ray. Six wall centre samples found backing at nominal mount height. These checks exclude installed-object behavior, seated space, actual bounds after prefab instantiation, full rails/end caps, doors moving, eye/camera sweeps and continuous route clearances. For B01, the first north hit was 4.55 m from centre. About 4.23 m remains from its proposed front along that sampled line. This does not capture leg room or side approaches.

```text
P01 overlap=0 floorY=0.000 >8 | 4.100 Staff_Lobby_01 | 0.600 Wall_12 | >8 |
P02 overlap=0 floorY=0.000 >8 | 0.750 Lobby_East_Inner_Pier | >8 | >8 |
P03 overlap=0 floorY=0.000 >8 | >8 | 0.600 Wall_08 | >8 |
P04 overlap=0 floorY=0.000 0.800 Wall_02 | >8 | 1.600 Wall_01 | 3.600 Emergency_South_01 |
B01 overlap=0 floorY=0.000 2.020 O2_Waiting_Bench | >8 | 0.650 Wall_06 | 4.550 Emergency_South_06 |
W01 overlap=0 floorY=0.000 0.750 West_Lobby_Pier | >8 | 1.600 Wall_08 | >8 |
W02 overlap=0 floorY=0.000 >8 | 0.600 Staff_Lobby_01 | 0.600 Wall_14 | >8 |
```

See the [alternative review](HOSPITAL_V2_PHASE_7_3_7A2_DESIGN_ALTERNATIVES.md) for rejected candidates. Validate all candidate polygons against approved clear widths, door arcs and production capsule/camera paths after authorization.
