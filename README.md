# The Final Draw

---

```md
Imagine that you're the owner of a MAJORLY POPULAR Casino in {somewhere}. You're so rich that everyone wants to steal from you. TODAY is your lucky day! You just managed to catch a cheater try to embezzele YOUR Casino out of 10 million dollars. Now they have to play you in a game of life or death. This is The Final Draw!
```

---

## Game Description

---

## Workflow



+ STEP 1: Flash code into Raspberry Pi Pico in WSL
   1) Clone the Raspberry Pi Pico-SDK into WSL
   2) Set ENV var to the Pico-SDK
   3) Build Commands to create .uf2
      - `cmake -S . -B build`
      - `cmake --build build`
   4) Hold down Bootsel and plug Pico into device to enter Boot Drive
   5) Drag the .uf2 file from WSL to Pico Boot Drive to flash
+ STEP 2: Run udp.py in Windows
   1) Use Python command below to run udp.py
      - `py -3.xx udp.py`
        - Note: `xx` refers to the version of python you have installed, so if you have python 3.14, `xx = 14`
   2) Use command above to run the udp.py
      - Change interpreter based on installed interpreter in PATH
+ STEP 3: Run game in Godot

## Game Mechanics

