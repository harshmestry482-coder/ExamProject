2D Pixel Animals
Free edition, version 1.0
by Mythryl Studio

2D isometric animal sprites: land, sea, air and dinosaurs. 8 directions, 32px and 64px.

DOCUMENTATION

This file is the pack's documentation: its sizes, how it works and how it's set up in Unity.

SIZES

32px/ and 64px/: the same pack at each size, each with its own example scene.

HOW THIS PACK WORKS

Animal sprites at 32px, for 32x32 isometric tiles (a 32 x 16 ground diamond), the same scale as a 32 px tall character, in 8 directions, to play at 10 frames a second. Every frame of an animal is the same size, with its feet (the ground under its middle) on the same pixel: 64 x 64 px with the feet at x 32, y 44 from the top left. Put that pixel where the animal stands and every clip and direction lines up, and every animal stays to scale.

UNITY

Each sheet is sliced into sprites with the pivot at the feet, one unit to the standard frame's width, so every animal stays to scale. Each coat has an animation clip for every clip and direction, which switches the animal's sprite and its Shadow child's (where it has one) together, an animator controller with a state for each one named clip_direction (walk_sw, idle_n), and a prefab. Call Play on the Animator with a state's name to change clip or direction. The example scene shows every animal. The loose sheets beside the package are the same sprites, for other uses.

All images are PNG with transparency. Scale by whole numbers
(2x, 3x, 4x) with nearest-neighbour filtering to keep pixels crisp.

This is the free edition. The full pack is available at
https://mythrylstudio.itch.io/pixel-animals

SUPPORT

hello@mythryl.com
https://mythryl.com

LICENCE

Unity Asset Store EULA.
