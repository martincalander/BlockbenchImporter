# Changelog

Changes are listed here by release. Versions follow [Semantic Versioning](https://semver.org/) where practical.

## [Unreleased]

### Changed

- Show only the front of faces in Java block models whose textures use automatic render sides, as Blockbench and Minecraft do. Set a texture's render sides to double in Blockbench to keep both.
- Replace the same characters in generated names on every operating system, so a model has the same asset identifiers everywhere. On macOS and Linux, names that contain `"`, `<`, `>`, `|`, `:`, `*`, `?`, or a backslash change once, and references to those generated assets need to be assigned again.
- Build sampled rotation curves in bulk and skip held time before and after their keys, reducing import work and clip size for sparse animations.
- Use 16-bit index buffers for small meshes, avoid temporary arrays when merging meshes, and collect rest-pose metadata once for each animation build.
- Parse ordinary JSON strings without temporary character buffers and remove redundant triangulation loop counters.
- Renamed the package ID to `com.martincalander.blockbenchimporter` and public namespaces and assembly names to `MartinCalander.BlockbenchImporter`.
- Replaced custom README artwork with the standard Blockbench and Unity logos.
- Replaced the root package icon with Blockbench's standard application icon.
- Rewrote the public and UPM documentation in a shorter, more direct maintainer voice.
- Moved GitHub community files under `.github/` and package guidance under `Documentation~/` so Unity ignores them.
- Moved governance, maintainer, and release-process documents under `.github/`.
- Renamed **Units Per Pixel** to **Import Scale** and baked the conversion into generated spatial data so prefab roots keep unit scale.
- Reduced import allocations when applying Bezier tangents, checking texture transparency, and assigning armature weights to vertices shared by multiple faces.
- Reused mesh-building buffers and cached rotation keyframe values to reduce repeated allocations and parsing during import.
- Removed unused private helpers and repeated camera lookups while preserving public APIs.
- Excluded repository automation files from npm package archives.

### Added

- Turn sound, particle, and instruction keyframes into animation events received by a `BlockbenchAnimationEvents` component on the model root. **Import Effect Events** controls this, and clips with only effect keyframes are now created.
- Play animated textures with a `BlockbenchTextureAnimation` component, following Blockbench's frame count, frame rate, and loop, backwards, back-and-forth, or custom order. Materials show the first frame instead of the whole strip. **Animate Textures** controls playback.
- Combine PBR material texture groups into one Lit material with normal, metallic-smoothness, and emission maps for URP and the built-in pipeline. Height maps become normal maps, Bedrock normal maps are flipped, and constant MER values apply when no MER texture exists.
- Added `BlockbenchImporter.OnPostBlockbenchImport` for deterministic scripted customization of generated roots and sub-assets during import.
- Added a Package Manager sample demonstrating opt-in post-import component, material, and sub-asset customization.
- Give Lit materials an emission map for textures whose Blockbench render mode is emissive, so they stay at full brightness in URP and with the Standard shader.
- Added coverage for two consecutive Play sessions with domain reload disabled, including billboard camera changes and stable model reimports, and documented the package's lifecycle behavior.

### Fixed

- Import armatures saved by Blockbench 5. Their bones and meshes are nested in the outliner like groups, and the importer turned them into empty groups without skinning.
- Sort the corners of mesh quads around their outline as Blockbench does, so faces no longer cross themselves. Quads are also split along the same diagonal as in Blockbench.
- Use the project's UV size for Java block, Bedrock, modded entity, and skin projects. The size saved with each texture applies only to formats that support it. Formats without animated textures no longer create flipbooks.
- Give flat cubes the same small thickness as Blockbench, so their two sides do not flicker, and keep cubes with a negative size inside out.
- Keep visible elements inside a hidden group. The group is still skipped when nothing in it is visible.
- Read the position of locators and null objects from older project files.
- Keep the file order of effects that share a time.
- Stop warning about supported armature bone and null object tracks, report expressions once for each track, and explain why a skin with a built-in player model has no geometry.
- Declare the Unity animation, physics, and image conversion modules that the package uses.
- Reimport models automatically when the active render pipeline changes, including per-quality-level pipelines, so generated materials always use matching shaders.
- Skip animation tracks for hidden or non-exported nodes that are left out on purpose without a Console warning. Tracks for truly unknown nodes are reported as import warnings that name the animation.
- Preserve the first incoming and last outgoing position or scale value at duplicate keyframe times, including separate interpolation modes. Equal-time keys retain their file order when sorting.
- Generate mesh tangents when a material uses a normal map, including normal maps converted from height textures. Unlit meshes retain their smaller vertex layout.
- Reject rotation baking above 100,000 samples per track or 1,000,000 per clip with an actionable error, before excessive allocation. Large snapping values no longer overflow the sampling rate.
- Reject flipbook UV dimensions that imply more frames than image rows before allocating frame arrays.
- Compute polygon face normals from the whole outline, so a concave face whose reflex corner comes second keeps its outward winding.
- Report short geometry arrays and mesh vertex coordinates as import errors instead of index exceptions, and skip null mesh-face vertex ids.
- Skip mesh sub-assets for cubes whose faces are all disabled or missing.
- Express skinned mesh bounds in the armature's space, so offset meshes are not culled early.
- Reject malformed JSON, excessive nesting, cyclic child references, and geometry numbers outside the finite float range with clear import errors. Import Scale also rejects NaN and infinity.
- Preserve inline groups without UUIDs and ignore repeated outliner references with a warning to prevent duplicate hierarchy expansion.
- Release generated objects when an import fails before Unity takes ownership of them.
- Keep importing from the embedded image when an external texture path contains characters the runtime cannot resolve, instead of failing the whole import.
- Parse integer fields stored as strings, such as face rotation, independently of the system culture.
- Declare `2021.3.0f1` as the minimum Unity release, matching the documented requirement.
- Normalize negative cube UV rotations and nonpositive texture dimensions, and omit unused material slots from discarded mesh faces.
- Treat non-finite animation values like unsupported expressions, with a warning and a zero value.
- Stopped empty and unsupported animations from leaving unregistered animation clips in memory.
- Corrected mixed-axis rotations, polygon front faces, nested armature pivots, rotated cube rescaling, and mirrored billboard textures.
- Preserved animation duration, split keyframe values, stepped rotations, independent Bezier handles, Catmull-Rom overshoot, and global rotations under animated parents.
- Corrected animation axis conversion for older projects and defaults for omitted scale axes, texture UV dimensions, and default face textures.
- Updated external textures now take precedence over embedded snapshots. Adding, changing, or deleting a referenced texture inside the Unity project triggers a model reimport.
- Detect transparency in every texture pixel and preserve marker colors, alpha cutout, and face culling with dedicated Built-in render pipeline shaders.

## [1.0.0] - 2026-07-12

### Added

- Blockbench project format 5 import through Unity's Scripted Importer.
- Shared-space pivot hierarchy construction, cube inflate/stretch, face enablement, face UV rotation, and concave polygon triangulation.
- Embedded and external texture import, unlit fidelity materials, alpha controls, per-face assignments, and double-sided handling.
- Weighted armature skinning, camera-facing billboards, marker-color materials, locator/null preservation, and optional bounding-box colliders.
- Position, rotation, and scale animation clips with linear, stepped, Catmull-Rom, and Bezier interpolation plus optional Animator Controller generation.
- Parser, geometry, and full importer EditMode regression tests.
- UPM manual, contribution guide, support notes, and security reporting instructions.
- GitHub issue forms, pull-request template, package checks, Dependabot, and tagged release archives with checksums.

### Changed

- Renamed public namespaces and the assembly root namespace to `MartinCalander.BlockbenchImporter`.
- Replaced the former proprietary terms with the Apache License 2.0 and a retained attribution notice for Martin Calander.
- Unknown or plugin-defined element types now remain visible as transforms and produce contextual warnings instead of being silently discarded.

### Fixed

- Corrected coordinate handedness across transforms, vertices, normals, winding, pivots, skinning, and animation values.
- Corrected stable hierarchy naming and animation bindings for duplicate source names.
- Suppressed Unity serialization analyzer warnings for manually parsed Blockbench dictionary data.

## [0.1.0] - 2026-01-16

### Added

- Initial `.bbmodel` Scripted Importer with hierarchy, cube and mesh elements, embedded textures, materials, and basic animation generation.

[Unreleased]: https://github.com/martincalander/BlockbenchImporter/compare/v1.0.0...HEAD
[1.0.0]: https://github.com/martincalander/BlockbenchImporter/releases/tag/v1.0.0
[0.1.0]: https://github.com/martincalander/BlockbenchImporter/releases/tag/v0.1.0
