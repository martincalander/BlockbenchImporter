# Troubleshooting

## The model is pink

Unity cannot find the shader used by the generated material. Check **Material Mode** and reimport the `.bbmodel`. Models reimport on their own when the active render pipeline changes; if the new pipeline's shaders were not ready yet, reimport once they are.

## The scale is wrong

Check **Import Scale**. The default is `0.0625`, or sixteen Blockbench model units per Unity unit. Texture resolution does not determine model scale.

## A texture is missing

- Check the Console for a `Could not load texture data` warning naming the texture.
- Make sure an external texture moved with the `.bbmodel`.
- Reimport after moving either file.
- Embed the texture in Blockbench if the project needs to move between machines often.

## An element is missing

Was it hidden or marked not to export in Blockbench? Enable **Include Hidden Elements** or **Include Non Exported Elements** if you want it anyway.

Plugin-defined elements may only appear as transforms for now. The Console warning will say so.

## An animation targets the wrong object

Use unique names in the Blockbench outliner and avoid renaming generated children in a scene instance. Make sure **Import Animations** is enabled.

If the clips exist but nothing plays them, enable **Create Animator Controller** or add the clips to your own controller.

## It looks different from Blockbench

Try **Unlit** first. Unity lighting, color space, tone mapping, fog, post-processing, texture filtering, and camera projection can all change the result even when the mesh and UVs are correct.

Also check alpha mode and billboard mode.

## The importer reports invalid model data

The Console identifies malformed JSON, cyclic child references, excessive nesting, or geometry values that cannot be represented as finite Unity coordinates. JSON nesting and hierarchy depth are limited to 128 levels. Open the model in Blockbench, correct the affected data, and save it again.

A duplicate outliner reference is imported once and produces a warning. Inline groups without UUIDs remain in the hierarchy, but cannot be animation targets without an identifier.

For a rotation baking limit error, reduce the time range between rotation keys or the animation snapping rate in Blockbench. The limits are 100,000 samples per track and 1,000,000 per clip. A long clip with a short animated section is fine; held time outside that section is not sampled continuously.

If a texture reports more animation frames than image rows, correct its UV width and height in Blockbench. Every frame of a vertical strip needs at least one image row.

## Molang or unknown-element warnings

The importer does not run expressions from asset files. Bake expression-driven animation to numeric keyframes in Blockbench. Unknown plugin geometry needs a dedicated importer implementation before Unity can render it.

## Still stuck?

Search the [issues](https://github.com/martincalander/BlockbenchImporter/issues), then open a bug report. A tiny model you can legally share, the relevant Console lines, and matching Blockbench/Unity screenshots are ideal.
