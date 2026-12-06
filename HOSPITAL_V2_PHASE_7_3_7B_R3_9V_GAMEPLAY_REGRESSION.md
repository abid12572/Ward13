# Gameplay regression

Production runs used the existing Character Selection UI button callbacks and scene loading. The isolated runs used the real Editor launcher. Door tests were positioned diagnostics: after an initial setup pose, actual E and W input opened and crossed doors. These samples do not represent continuous hospital navigation. Door rotations are sampled, so small residual angles at close show the animation nearing its endpoint. The earlier R3.9 D02 sample reached 0°. Running and sustained camera recovery remain human or later technical checks.

The first R3.9V Abid trial sample had no Game View focus and produced no movement. The focused post-fix retry verified D02 and both D06 leaves and traversal. The initial name lookup sometimes listed D08 because the diagnostic selected from multiple nearby double-door roots. Fresh runs explicitly looked up D06 Treatment and measured both leaf pivots. D08 itself was not exercised.

D02 range and obstruction observations used the live private fallback query to identify the target. Each player prefab's general SphereCast distance is 6 m. Doors take the independent nearby fallback path, limited to 2.1 m with body/orbit facing and line-of-sight checks. When in range and unobstructed this fallback selected D02. At Z 8.500, the headings were maintained, the target cleared and the HUD hid. At the closer unchanged pose, a Play Mode-only invisible collider blocked the same target. Removing it restored the prompt. Switching between distinct diagnostic poses and pressing E moved D03 only. A continuous input-driven D02-to-D03 target-switch sample remains pending. No locked door component was active in the inspected scenes. Story closures and full document-inspection gameplay were not replayed.

## Targeting and display telemetry

```text
D02 visible=True target=D02_Patient_Room_1/Door_Hinge p=(-8.700, 1.050, 11.650) camera=(-8.367, 2.124, 9.996) aim=(0.000, 0.000, 1.000) screen=944x414
Obstruction visible=False target=none p=(-8.700, 1.050, 11.650) camera=(-8.367, 2.124, 9.996) aim=(0.000, 0.000, 1.000) screen=944x414
Restored visible=True target=D02_Patient_Room_1/Door_Hinge p=(-8.700, 1.050, 11.650) camera=(-8.367, 2.124, 9.996) aim=(0.000, 0.000, 1.000) screen=944x414
Range visible=False target=none p=(-8.700, 1.050, 8.500) camera=(-7.995, 2.318, 4.996) aim=(0.000, 0.000, 1.000) screen=944x414
Target A visible=True target=D02_Patient_Room_1/Door_Hinge p=(-8.700, 1.050, 11.650) camera=(-8.367, 2.124, 9.996) aim=(0.000, 0.000, 1.000) screen=944x414
Target B visible=True target=D03_Patient_Room_2/Door_Hinge p=(-5.700, 1.050, 7.000) camera=(-1.722, 2.368, 7.800) aim=(-1.000, 0.000, 0.000) screen=944x414
A rotation=0 B rotation=89.48548 focus=True
16:9 visible visible=True target=D02_Patient_Room_1/Door_Hinge p=(-8.700, 1.050, 11.650) camera=(-8.367, 2.124, 9.996) aim=(0.000, 0.000, 1.000) screen=736x414
16:9 hidden visible=False target=none p=(-8.700, 1.050, 8.500) camera=(-7.995, 2.318, 4.996) aim=(0.000, 0.000, 1.000) screen=736x414
16:10 visible visible=True target=D02_Patient_Room_1/Door_Hinge p=(-8.700, 1.050, 11.650) camera=(-8.367, 2.124, 9.996) aim=(0.000, 0.000, 1.000) screen=662x414
16:10 hidden visible=False target=none p=(-8.700, 1.050, 8.500) camera=(-7.995, 2.318, 4.996) aim=(0.000, 0.000, 1.000) screen=662x414
```

## Production · Abid

```text
AbidPlaceholder(Clone) focus=True cam=True HUD=True hidden=True
D02 target=True
Turn hidden=True
Disable hidden=True
Enable reacquired=True
Camera loss hidden=True
Camera restore visible=True
Null HUD D02 leaf=89.50274
D02 crossing=(-8.700, 1.050, 14.900) grounded=True
D06 target=True
D06 leaves=89.51307,89.51307
D06 crossing=(0.500, 1.050, 14.863) grounded=True
After crossing visible=False
```

## Isolated trial · Abid

```text
AbidPlaceholder(Clone) focus=True cam=True HUD=True hidden=True
D02 target=True
D02 leaf=89.50548
D02 crossing=(-8.700, 1.050, 14.870) grounded=True
D06 target=True
D06 leaves=89.49953,89.49953
D06 crossing=(0.500, 1.050, 14.859) grounded=True
After crossing visible=False
```

## Production · Areeba

```text
AreebaPlaceholder(Clone) focus=True cam=True HUD=True hidden=True
D02 target=True
Turn hidden=True
Disable hidden=True
Enable reacquired=True
Camera loss hidden=True
Camera restore visible=True
Null HUD D02 leaf=89.5048
D02 crossing=(-8.700, 1.050, 14.867) grounded=True
D06 target=True
D06 leaves=89.49866,89.49866
D06 crossing=(0.500, 1.050, 14.883) grounded=True
After crossing visible=False
```

## Isolated trial · Areeba

```text
AreebaPlaceholder(Clone) focus=True cam=True HUD=True hidden=True
D02 target=True
D02 leaf=89.50746
D02 crossing=(-8.700, 1.050, 14.879) grounded=True
D06 target=True
D06 leaves=89.52846,89.52846
D06 crossing=(0.500, 1.050, 14.896) grounded=True
After crossing visible=False
```

## Production · Haider

```text
HaiderPlaceholder(Clone) focus=True cam=True HUD=True hidden=True
D02 target=True
Turn hidden=True
Disable hidden=True
Enable reacquired=True
Camera loss hidden=True
Camera restore visible=True
Null HUD D02 leaf=89.48045
D02 crossing=(-8.700, 1.050, 14.892) grounded=True
D06 target=True
D06 leaves=89.55671,89.55671
D06 crossing=(0.500, 1.050, 14.875) grounded=True
After crossing visible=False
```

## Isolated trial · Haider

```text
HaiderPlaceholder(Clone) focus=True cam=True HUD=True hidden=True
D02 target=True
D02 leaf=89.50176
D02 crossing=(-8.700, 1.050, 14.867) grounded=True
D06 target=True
D06 leaves=89.51963,89.51963
D06 crossing=(0.500, 1.050, 14.914) grounded=True
After crossing visible=False
```

## Earlier R3.9V diagnostic attempts

### Trial_Abid

```text
spawn:AbidPlaceholder(Clone) (0.00, 1.05, -4.00) hidden=True focus=False count=1
single acquired=True grounded=True
single open=0
single close=0
range hidden=True pos=(-8.70, 1.05, 8.50) camera=(-8.35, 2.87, 7.01) heading=(0.00, 0.00, 1.00)
reacquired=True
double acquired=True target=D08_Stairwell
double end=(0.50, 1.05, 11.65) grounded=True
clear=True
```

### Trial_Areeba

```text
spawn:AreebaPlaceholder(Clone) (0.00, 1.05, -4.00) hidden=True focus=True count=1
single acquired=True grounded=True
single open=89.18898
single close=0.8731186
range hidden=True pos=(-8.70, 1.05, 8.50) camera=(-7.98, 2.89, 5.00) heading=(0.00, 0.00, 1.00)
reacquired=True
double acquired=True target=D06_Treatment
double end=(0.50, 1.05, 14.94) grounded=True
clear=True
```

### Trial_Haider

```text
spawn:HaiderPlaceholder(Clone) (0.00, 1.05, -4.00) hidden=True focus=True count=1
single acquired=True grounded=True
single open=89.09831
single close=0.9108498
range hidden=True pos=(-8.70, 1.05, 8.50) camera=(-7.98, 2.89, 5.00) heading=(0.00, 0.00, 1.00)
reacquired=True
double acquired=True target=D08_Stairwell
double end=(0.50, 1.05, 14.97) grounded=True
clear=True
```

### Production_Abid

```text
spawn:AbidPlaceholder(Clone) (0.00, 1.05, -4.00) hidden=True focus=True count=1
single acquired=True grounded=True
single open=89.0735
single close=0.8811495
range hidden=True pos=(-8.70, 1.05, 8.50) camera=(-7.97, 2.89, 5.00) heading=(0.00, 0.00, 1.00)
reacquired=True
double acquired=True target=D06_Treatment
double end=(0.50, 1.05, 14.96) grounded=True
clear=True
```

### Production_Areeba

```text
spawn:AreebaPlaceholder(Clone) (0.00, 1.05, -4.00) hidden=True focus=True count=1
single acquired=True grounded=True
single open=89.09547
single close=0.9056793
range hidden=True pos=(-8.70, 1.05, 8.50) camera=(-7.98, 2.89, 5.00) heading=(0.00, 0.00, 1.00)
reacquired=True
double acquired=True target=D08_Stairwell
double end=(0.50, 1.05, 14.96) grounded=True
clear=True
```

### Production_Haider

```text
spawn:HaiderPlaceholder(Clone) (0.00, 1.05, -4.00) hidden=True focus=True count=1
single acquired=True grounded=True
single open=89.06267
single close=0.9228016
range hidden=True pos=(-8.70, 1.05, 8.50) camera=(-7.98, 2.89, 5.00) heading=(0.00, 0.00, 1.00)
reacquired=True
double acquired=True target=D08_Stairwell
double end=(0.50, 1.05, 14.96) grounded=True
clear=True
```
