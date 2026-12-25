# Solar System Explorer

**Play in the browser:** https://azzaameti1.github.io/cg-unity-ameti-latifi/  
**Demo video:** https://drive.google.com/file/d/1IDU6NXlFJBRmO11pz02Jc-aYDsAD_2B6/view?usp=sharing  
**Release (Windows build):** https://github.com/azzaameti1/cg-unity-ameti-latifi/releases/tag/v1.0

Computer Graphics, Winter Semester 2026/27, International Balkan University  
Lecturer: Asst. Amra Abazi

| Team member | Student ID |
|---|---|
| Azza Ameti | 1007921 |
| Ajshe Latifi | 1009824 |

## Description

Solar System Explorer is an interactive 3D application developed in Unity. It features a glowing Sun orbited by the Earth and its Moon. The camera moves into the scene along a Bézier curve, a spaceship passes by, and an astronaut can walk and run on a space platform. Users can click the Sun, Earth or Moon to read information about each object. The project brings together concepts and techniques covered in the Computer Graphics course in one real-time interactive scene.

## Screenshots

![Overview](Screenshots/overview.png)
![Astronaut on the platform](Screenshots/astronaut.png)
![Intro camera flight](Screenshots/intro-flight.png)
![Orbit animation](Screenshots/orbit.gif)

## Controls

| Input | Action |
|---|---|
| Left click | Information about the Sun, Earth or Moon |
| C | Switch perspective / orthographic |
| Space | Skip the intro camera flight |
| WASD or arrow keys | Walk the astronaut |
| Shift | Run |
| M or Esc | Open the menu (Start / Resume, Restart, Quit) |

Quit is shown only in the desktop build.

## Topic mapping

Everything is in the scene `Assets/Scenes/SolarSystem.unity`.

| Requirement | Where | Explanation |
|---|---|---|
| Transform hierarchy | `SunSystem > EarthOrbit > Earth > MoonOrbit > Moon` | Rotating an orbit object carries its children; local positions stay the same while world positions change |
| Move, rotate, scale by script | `Sun`, `SunAnimator.cs` | Bobbing, spinning and pulsing using `Time.deltaTime` |
| Quaternions | `Rotator.cs`, `CameraRailFollower.cs`, `AstronautMovement.cs` | `AngleAxis`, `LookRotation`, `Slerp`, `RotateTowards` |
| Projection switch | `Main Camera`, `CameraSwitcher.cs` | C toggles perspective and orthographic |
| MVP explanation | This README | See below |
| Own Blender model | `ShipRoot > Spaceship`, `BlenderSource/Spaceship.blend` | Modelled in Blender, exported as FBX |
| Procedural mesh | `Asteroid`, `ProceduralAsteroid.cs` | Vertices, triangles, UVs and normals built with the Mesh API; noise makes it lumpy |
| Bézier curve | `CameraRail`, `BezierPath.cs` | Cubic curve with De Casteljau's algorithm, used as a camera rail |
| UV-unwrapped, textured model | Spaceship material | Unwrapped in Blender |
| PBR material with multiple maps | `Platform`, material `Planet_Floor` | Albedo, normal, metallic/smoothness and occlusion |
| Tiling and animated UV | `Planet_Floor` (tiling 3×3), `CloudLayer.cs` | Cloud texture offset changes every frame |
| Procedural texture | `Clouds`, `CloudLayer.cs` | Layered Perlin noise |
| Skybox | `Skybox_Space` | Panoramic star field |
| Two custom shaders | `Assets/Shaders/BlinnPhong`, `Atmosphere` | HLSL |
| Own lighting model | `EarthModel`, BlinnPhong shader | Ambient + Lambert diffuse + Blinn-Phong specular |
| Normal mapping | `Planet_Floor` | Changes the lighting normal per pixel |
| Transparent / emissive material | `Atmosphere`, `Clouds`, `Planet_Sun` | Fresnel glow, transparent clouds, emissive Sun |
| Three light types, shadows | `Directional Light`, `SunLight` (point), `ShipSpot` (spot) | Soft shadows, bias Depth 1 / Normal 1 to limit shadow acne and Peter Panning |
| Baked lighting and probes | `PlatformLamp`, `LightProbes`, `Reflection Probe` | Lamp baked into the lightmap; probes light the moving astronaut |
| Linear space and post-processing | Player Settings, `Global Volume`, `Main Camera` | ACES tonemapping, bloom, vignette, SMAA |
| Ray casting | `Main Camera`, `PlanetSelector.cs` | A ray from the camera picks the clicked collider |
| Performance | WebGL build | Frustum culling; about 60 FPS measured in Edge |
| Keyframe animation | `ShipRoot`, clip `ShipFlight` | Eased curve made in the Animation window |
| Rigged character and blend tree | `Astronaut`, `AstronautController`, `AstronautMovement.cs` | Humanoid rig; idle, walk and run blended by `Speed` |
| Physics and collision events | `Asteroid`, `AsteroidPhysics.cs` | Rigidbody, colliders and collision messages |
| Particle system | `ShipRoot > EngineExhaust`, `AsteroidExplosion` | Engine exhaust and asteroid impact explosion |
| Input System | All input scripts | Keyboard and mouse |
| Menu, instructions, restart, quit | `Main Camera`, `MainMenu.cs` | Start screen with controls |
| Audio | `Music` | Looping background music |

No bonus features are claimed.

## Model → View → Projection

Each vertex starts in **object space**. The **Model** matrix (position, rotation and scale, including all parents) places it in world space. For the Moon this chain includes the Sun system, the Earth's orbit and the Moon's orbit. The **View** matrix moves the world into the camera's space. The **Projection** matrix maps it to clip space: perspective makes distant objects smaller, orthographic does not. The vertex shader in our Blinn-Phong shader performs this transformation.

## Quaternions and gimbal lock

Euler angles rotate around three axes one after another. When two of those axes line up, one direction of rotation is lost; this is gimbal lock. A quaternion stores an orientation as a single four-number value, so it has no such chain of axes and can be interpolated smoothly.

## Texture filtering and mipmaps

The skybox uses bilinear filtering, a 2048 maximum size and no mipmaps, because it is always seen at the same distance. The generated cloud texture uses trilinear filtering with mipmaps, which reduces shimmering when the Earth is small on screen.

## How to run

- Unity **6000.3.31f1** (Unity 6.3 LTS), Universal Render Pipeline
- Clone with Git LFS installed, open the project, then open `Assets/Scenes/SolarSystem.unity` and press Play.
- To build: File → Build Profiles → Web or Windows → Build. Web uses Gzip with decompression fallback.

## Team contribution

- **Azza Ameti:** project and GitHub setup, planet hierarchy and movement scripts, camera switch, Bézier rail, procedural asteroid, spaceship model, materials, skybox, lighting, post-processing, shaders, planet selection, menu, audio, astronaut, floor, builds and release.
- **Ajshe Latifi:** spaceship UV unwrap, texture and material tint, engine particles, asteroid physics, collisions and impact explosion, presentation slides.

## Credits and licenses

- Character "Astra" and the idle, walk and run animations: [Adobe Mixamo](https://www.mixamo.com/), used under Adobe's Mixamo terms.
- Star skybox, floor textures and background music: created using Python scripts with assistance from Claude.
- Unity and the Universal Render Pipeline.

## AI-tool disclosure

We used Claude (Anthropic) as an assisting tool during the development of this project. It helped us understand computer graphics concepts, provided explanations and suggestions while we were working on the implementation, and supported us with programming guidance and troubleshooting.

We used this assistance as a reference while developing and improving parts of the project, including scripts, shaders and procedural assets. We then worked in Unity to set up the scene, integrate and configure the different elements, test the features, identify issues and make adjustments.

The project was developed collaboratively by our team. We were responsible for the project direction, design and implementation decisions, scene setup, integration, testing and final result. Claude served as a support tool during the process, rather than replacing our own work.
