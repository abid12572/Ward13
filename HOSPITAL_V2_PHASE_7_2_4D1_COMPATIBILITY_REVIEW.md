# Hospital V2 — Phase 7.2.4D.1 compatibility and fit review

## Project lead approval

**Phase 7.2.4D.1 — Completed and approved by project lead.** This checkpoint approves the technical investigation and the decisions below. Production preparation, placement, runtime verification and Batch 2 each await the appropriate authorization. The trial findings below remain historical evidence.

| Candidate | Approved production direction |
| --- | --- |
| D04-C01 Instrument Trolley | Rejected. Inadequate floor support, missing credible casters and monitor interference. Preserve the original and all evidence. |
| D04-C02 Medical Cart | Conditional adaptation. Add credible swivel casters and a push handle. Refine protruding posts and shelf edges while preserving usable tray space. Aim for approximately 6,000 triangles or fewer where practical. Retain the custom trolley fallback and recommend it for separate approval if adaptation proves inefficient or inferior. |
| D06-C01 Patient Monitor | Reuse the 2,196-triangle head and shared materials for wall and trolley variants. Prepare credible mounts later within the approximately 4,000-triangle complete assembly budget where practical. Use original fictional powered-on, powered-off and abnormal screens. Prefer lightweight static textures with controlled emission. Permanent attachment, retention and in-room visibility remain pending. |
| D03-C01 Examination Couch | Custom replacement preferred for production. Preserve the GLB and both original and fitted-step trials as references. Carry over recognizable clinical features within X1’s 2.05 × 0.78 m envelope, with credible step support and usable patient access. Preserve architecture and coordinates. |
| D10-C01 Blood Pressure Monitor | Refine or recreate. Improve housing, recognizable cuff, flexible tubing and display. Resolve the measured cuff contact issue. Aim for 1,500–2,500 triangles. |
| D10-C02 Stethoscope | Refine or recreate. Improve tubing curvature, metal ear tubes, earpieces and chestpiece. Aim for 800–1,500 triangles. |
| D10-C03 Pulse Oximeter | Refine or recreate. Improve the rounded clamshell, finger opening and display. Aim for 500–1,000 triangles. |

The diagnostic targets are optimization goals. Preserve recognizable silhouettes and acceptable visual quality. X4 clinical cabinet is the approved host for the complete set. Keep its three instruments independently reusable and retain the 7 mm cabinet depth discrepancy for placement verification. X5 retains the medical trolley role. Preserve the X5 staggered and rotated captures. Installation remains pending.

## Outstanding verification

- E16’s 0.77 m unsupported overhang, fluorescent fixture and mounting clearance.
- S1’s 0.10–0.15 m outward chair trial and D08’s custom static gathered and deployed curtain states.
- Retain the 4K shared furnishing atlas until optimization profiling. Verify source materials and textures and profile runtime performance.
- Verify monitor mounting, retention and in-room visibility, diagnostic surface contact, couch patient approach and step usability, door sweeps, player clearance and third-person camera clearance.
- Complete final collision setup and verification at the authorized optimization stage.

## Resumed comparison and recommendations

| Check | D04-C01 Instrument Trolley | D04-C02 Medical Cart |
| --- | --- | --- |
| Gross W × H × D | .400 × .720 × .280 m | .420 × .730 × .300 m |
| Trays | Upper Y=.621, slab 22 mm, depth .262 behind lip. Lower Y=.220, gross .360 × .240. Both interrupted by centerline posts. Central width .302 m. | Upper Y=.572, lower Y=.192, slabs 24 mm. Each .420 × .286 m behind lip before posts, with a .350 × .230 m central corridor clear of corner posts. |
| Support and appearance | One grip, two small wheel discs on a single contact line. Weak rolling support. | Four ground contacts with .370 × .250 m center spacing. Grounded, though discs resemble feet and the cart lacks a dedicated handle. |
| Monitor | Centered head overlaps the centerline posts. | Centered head rests on tray, with ≥14 mm to the inner X post faces. |
| Decision | **FAIL** for the scheduled clinical rolling role. | **CONDITIONAL** preferred. Verify casters and handle and reduce geometry during authorized preparation. Keep custom narrow trolley fallback. |

Both gross plans fit the .55 × .55 m common envelope. Loaded monitor bounds are .400 × .942 × .280 and .420 × .893 × .300 m. North/south world XZ plans stay .400 × .280 or .420 × .300 at T3/T4 and E4/E9. West at X5 swaps axes to .280 × .400 or .300 × .420. C02 leaves total X/Z margins of .260/.250 m at T3/T4, .300/.270 at E4/E9 and .330/.130 at X5. The 1/2/4 m comparison uses matching neutral light and camera settings. These are static geometry envelopes. Actual circulation, camera clearance and clinical stability remain pending.

**D06.** Recommend one conditional .322 × .321 × .164 m, 2,196-triangle reusable head, with distinct wall and tray mounts. The diagnostic A1 plate is .340 × .200 m with its top at Y=1.55 m and the screen outward, representing the east-facing reference. It supports the feet and leaves room at the wall proxy. Structural fasteners, real viewing angles and load rating remain unverified. A6/E4, A7/E9, T3 and T4 share the C02 support geometry with the approved orientation. The 4,000-triangle prepared monitor and mount budget still applies. Stock display and labels remain unapproved.

**D10.** A 5 mm translation grid used measured instrument bounding boxes and post and lip obstructions. The direct side-by-side arrangement did not clear the tested bounds. Staggered and 90° BP-rotated arrangements both fit C02 without resizing. The staggered version leaves about 9.5 mm left, 57 mm right, 9 mm front and 6 mm back. The rotated version has roughly 6 mm narrowest edge clearance. Both preserve all three instruments. These are static fits, and the cuff still needs contact refinement. The X4 fallback was tested with the actual approved clinical cabinet mesh. Near-top vertices span 1.66388 × .63176 m including bevel, at Y=.70947–.71158. Centered layout has over .16 m nominal depth clearance on both sides. The cabinet body is .64696 m deep, about 7 mm over its approved .64 m floor plan, so existing standoff verification carries forward. **Recommend X4 for the complete set** subject to cabinet placement and cuff contact. X5 stays conditional if the cart is prepared and tighter display is approved.

**D03.** The complete step was retained and moved inward 40 mm in a diagnostic copy. The measured east-facing trial footprint is 1.869968 × .760000 m inside X1’s 2.05 × .78 m allowance. Centered clearance is about 90 mm at each end and 10 mm per side. Raised head remains 1.139722 m. Only .140 m of tread projects past the body, and the isolated trial does not verify step loading, patient approach, door sweep, or player and third-person camera clearance. **Recommend the approved fitted custom couch** unless a further supported-step and access trial is approved. Original assembly remains 20 mm too wide. Neither source was altered and no furnishing was placed.

## Initial partial results

This earlier comparison was recorded before the manual downloads.

## Trolley dependency group

| Check | D04-C01 Instrument Trolley | D04-C02 Medical Cart |
| --- | --- | --- |
| Actual dimensions, floor contact and usable tray | BLOCKED. GLB and STEP unavailable from publisher. | BLOCKED. GLB and STEP unavailable from publisher. |
| Posts, lips, upper/lower shelf, handles, casters, geometry and visual comparison at 1/2/4 m | BLOCKED. No actual geometry. | BLOCKED. No actual geometry. |
| Combined D06 mount or D10 set, tray support, gaps and interference | BLOCKED. | BLOCKED. |

The common plan remains .55 × .55 m with protrusions. The five required world XZ checks remain T3 and T4 .68 × .55 m south, X5 .63 × .55 m west, E4 and E9 .72 × .57 m north. World bounds, assembly envelopes and circulation cannot be measured from publisher tray figures. No trolley winner is justified. Keep the custom narrow trolley fallback available if the candidates later fail, and do not convert lack of source evidence into a fit failure.

D06 can proceed as a **conditional reusable housing** for measurements later. Bare housing fits the approximate size target with +10 mm height; the retained handle makes the complete stripped head taller. The display mesh and cables are separable. A1 is east-facing at Y=1.55 m. The independently measured housing does not establish bracket attachment or wall clearance. The four tabletop contexts are A6/E4, A7/E9, T3 and T4, all blocked without working trolley geometry. No bracket or proxy was placed in the hospital.

D10 remains one three-instrument set. All three originals were unavailable. Side-by-side, staggered and rotated tests, accessory completeness, contact, edge margins and interference cannot be validated on X5. X4 remains the fallback, with no verified usable-top or loaded-set fit in this trial. Keep the host undecided and preserve both coordinates.

## Examination couch X1

Full assembly in approved east-facing orientation presents 1.869968 × .800000 m in world XZ against 2.05 × .78 m. It has about .180 m total length slack and fails width by .020 m. With the measured step islands excluded for diagnosis only, body has .180 m total clearance in each plan axis if centered. The source pivot is not centered in the full width. Relative to the source pivot, the step reaches .50 m on its side. Translation within an envelope cannot cure the full .800 m width.

The step can be isolated geometrically but is not a source scene component, and its current offset brings the original assembly outside the envelope. There is no validated fitted step arrangement, patient side access or loaded camera/door sweep result. The elevated head is .289722 m above the .85 m planning height. The fixed platform is .13009 m below that planning height. This warrants assessment of patient use, not geometrical distortion.

**Recommendation** Retain Vinish as conditional only if the lead authorizes a credible fitted step and verifies access in the next appropriate trial. The full original fails. If preserving a safe step inside the layout is essential and cannot be demonstrated, prefer the approved fitted custom couch. Do not change X1, delete a functional step from a production asset, or flatten the raised head.

The zero-cost strategy, E16 .77 m unsupported overhang and fluorescent clearance, S1 outward .10–.15 m chair trial and 4K atlas hold carry forward. The original D2–D8 and historical Patient Room 2 schedule remain unavailable. D08 custom static curtain states remain Phase 7.2.5. Physical fit and runtime performance are still open wherever the scope or missing source geometry prevented tests.

[Measured X1 footprint diagram](Captures/Hospital_V2_724D1/X1_measured_footprint.svg) · [Technical report](HOSPITAL_V2_PHASE_7_2_4D1_TECHNICAL_TRIALS.md)
