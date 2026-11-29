# 方块卡通风格重绘提示词

使用 Codex 内置 image_gen 工具逐张重绘，日期为 2026-11-09。风格参考来自本地 CC0 素材包 `D:\game-assets\rgs-square-characters\Square characters animated 8 directions top down free cc0.zip` 中的 Hero 待机帧。

本次范围为地面、木箱、岩石、六种药水和两种弹药袋，共十一张 PNG。以原图作为内容参考，采用粗黑描边、圆角轮廓、简化色块和少量阴影。图片覆盖原资源路径，沿用原尺寸、GUID、中心点和 Pixels Per Unit。

除地面为不透明图外，其余十张均通过内置工具生成真实透明背景。药水沿用原有的颜色与图案，弹药袋保留青绿色圆形补充袋和紫色宽型容量袋的区别。

## 输入图片

每个提示词中的 Image 1 为该项原图，Image 2 为 CC0 素材中的 Hero 角色风格参考。带有 Image 3 的任务还使用已生成的红色药水作为配套造型参考，容量袋使用已生成的青绿色补充袋作为配套参考。

## 原始提示词

### Environment/Crate_Wood.png

`transparent_background=true`

```text
Use case: style-transfer. Asset type: a production PNG sprite for an existing Unity 2D top-down game. Image 1 is the EDIT TARGET, preserve its exact semantic identity, composition, orientation, dominant colors, transparent padding, occupied silhouette size and canvas aspect ratio. Image 2 is the sole ART STYLE reference (a CC0 square ninja game character). Completely redraw the edit target into the reference's ultra-simple charming hand-drawn cartoon style. Broad smooth slightly irregular near-black outlines, small rounded chunky forms, flat matte solid colors with only one simple shadow tone, extremely sparse internal lines, readability at 32-64px. The reference's simple black outline, rounded square shapes, flat coloring and restrained drawing detail are essential. Remove painted texture, material grain, metallic rendering, glow and complex highlights from the target. Use only the requested single subject. No text, lettering, watermark, extra items, face, or eyes. Keep the target's content/function, NOT its painterly finish. Draw ONE squat warm brown wooden crate, rounded-square outline, thick simple dark edging, a few broad wooden boards and one diagonal brace, minimal gray corner fasteners. Mild top-down three-quarter front view like target. True transparent background. Entire crate visible, centered, approximately 88% canvas width and height. Preserve square canvas. It should look as simple as a single object from the square-character asset pack.
```

### Environment/Rock_Moss.png

`transparent_background=true`

```text
Use case: style-transfer. Asset type: a production PNG sprite for an existing Unity 2D top-down game. Image 1 is the EDIT TARGET, preserve its exact semantic identity, composition, orientation, dominant colors, transparent padding, occupied silhouette size and canvas aspect ratio. Image 2 is the sole ART STYLE reference (a CC0 square ninja game character). Completely redraw the edit target into the reference's ultra-simple charming hand-drawn cartoon style. Broad smooth slightly irregular near-black outlines, small rounded chunky forms, flat matte solid colors with only one simple shadow tone, extremely sparse internal lines, readability at 32-64px. The reference's simple black outline, rounded square shapes, flat coloring and restrained drawing detail are essential. Remove painted texture, material grain, metallic rendering, glow and complex highlights from the target. Use only the requested single subject. No text, lettering, watermark, extra items, face, or eyes. Keep the target's content/function, NOT its painterly finish. Draw ONE squat wide gray mossy rock, softly angular rounded boulder silhouette, just 3-5 large flat gray polygon planes and 2-3 simple muted olive moss patches. Preserve target wide canvas aspect ratio 1434:1097 and its broad horizontal rock silhouette. Mild top-down view. Entire rock centered with similar 8% transparent margins, true transparent background. Thick simple near-black outside contour, sparse interior lines.
```

### Backgrounds/Arena_Ground.png

`transparent_background=false`

```text
Use case: style-transfer. Asset type: a production PNG sprite for an existing Unity 2D top-down game. Image 1 is the EDIT TARGET, preserve its exact semantic identity, composition, orientation, dominant colors, transparent padding, occupied silhouette size and canvas aspect ratio. Image 2 is the sole ART STYLE reference (a CC0 square ninja game character). Completely redraw the edit target into the reference's ultra-simple charming hand-drawn cartoon style. Broad smooth slightly irregular near-black outlines, small rounded chunky forms, flat matte solid colors with only one simple shadow tone, extremely sparse internal lines, readability at 32-64px. The reference's simple black outline, rounded square shapes, flat coloring and restrained drawing detail are essential. Remove painted texture, material grain, metallic rendering, glow and complex highlights from the target. Use only the requested single subject. No text, lettering, watermark, extra items, face, or eyes. Keep the target's content/function, NOT its painterly finish. Redraw the target as a quiet EMPTY top-down stone-and-moss courtyard FLOOR TEXTURE for gameplay. Preserve landscape aspect 1536:1024, full bleed opaque canvas. Restrained desaturated olive and gray-green base, a small number of broad rounded irregular gray flagstones with thin very dark muted gray contours and a few simple sparse grass marks, muted brown earth. Flat colors only, extremely simple hand-drawn cartoon style consistent with the reference. Most floor low-contrast and open, texture detail much less dominant than foreground sprites. Orthographic straight overhead XY plane. Floor continues to every edge. No horizon, perspective vanishing point, border, walls, character, gun, bullet, crate, boulder, vignette, lighting gradient, noise or realistic texture. A floor texture, not an illustration of a floating platform.
```

### Potions/Potion_HealthUp.png

`transparent_background=true`

```text
Use case: style-transfer. Asset type: a production PNG sprite for an existing Unity 2D top-down game. Image 1 is the EDIT TARGET, preserve its exact semantic identity, composition, orientation, dominant colors, transparent padding, occupied silhouette size and canvas aspect ratio. Image 2 is the sole ART STYLE reference (a CC0 square ninja game character). Completely redraw the edit target into the reference's ultra-simple charming hand-drawn cartoon style. Broad smooth slightly irregular near-black outlines, small rounded chunky forms, flat matte solid colors with only one simple shadow tone, extremely sparse internal lines, readability at 32-64px. The reference's simple black outline, rounded square shapes, flat coloring and restrained drawing detail are essential. Remove painted texture, material grain, metallic rendering, glow and complex highlights from the target. Use only the requested single subject. No text, lettering, watermark, extra items, face, or eyes. Keep the target's content/function, NOT its painterly finish. Draw ONE squat rounded potion bottle with warm brown cork, pale cool-gray glass rim and broad flat RED liquid. A single large simple pale cream HEART emblem on a dark brown hanging tag distinguishes MAXIMUM HEALTH UPGRADE. Minimal outline details and one simple shadow shape. Keep original rounded bottle silhouette and approximately 80% canvas-height coverage, square canvas, centered, true transparent background. No cross and no plus symbol.
```

### Potions/Potion_SpeedUp.png

`transparent_background=true`

```text
Use case: style-transfer. Asset type: a production PNG sprite for an existing Unity 2D top-down game. Image 1 is the EDIT TARGET, preserve its exact semantic identity, composition, orientation, dominant colors, transparent padding, occupied silhouette size and canvas aspect ratio. Image 2 is the sole ART STYLE reference (a CC0 square ninja game character). Completely redraw the edit target into the reference's ultra-simple charming hand-drawn cartoon style. Broad smooth slightly irregular near-black outlines, small rounded chunky forms, flat matte solid colors with only one simple shadow tone, extremely sparse internal lines, readability at 32-64px. The reference's simple black outline, rounded square shapes, flat coloring and restrained drawing detail are essential. Remove painted texture, material grain, metallic rendering, glow and complex highlights from the target. Use only the requested single subject. No text, lettering, watermark, extra items, face, or eyes. Keep the target's content/function, NOT its painterly finish. Draw ONE squat rounded potion bottle with warm brown cork, pale cool-gray glass rim and broad flat GREEN liquid. A single large simple pale cream WING emblem on a dark brown hanging tag distinguishes MOVEMENT SPEED UPGRADE. Minimal outline details and one simple shadow shape. Keep original rounded bottle silhouette and approximately 80% canvas-height coverage, square canvas, centered, true transparent background. Image 3 is the already-redrawn red companion potion. Match its exact simple bottle drawing language, cork, rim, chunky outline, tag and level of detail, while keeping this potion green with a wing emblem.
```

### Potions/Potion_DamageUp.png

`transparent_background=true`

```text
Use case: style-transfer. Asset type: a production PNG sprite for an existing Unity 2D top-down game. Image 1 is the EDIT TARGET, preserve its exact semantic identity, composition, orientation, dominant colors, transparent padding, occupied silhouette size and canvas aspect ratio. Image 2 is the sole ART STYLE reference (a CC0 square ninja game character). Completely redraw the edit target into the reference's ultra-simple charming hand-drawn cartoon style. Broad smooth slightly irregular near-black outlines, small rounded chunky forms, flat matte solid colors with only one simple shadow tone, extremely sparse internal lines, readability at 32-64px. The reference's simple black outline, rounded square shapes, flat coloring and restrained drawing detail are essential. Remove painted texture, material grain, metallic rendering, glow and complex highlights from the target. Use only the requested single subject. No text, lettering, watermark, extra items, face, or eyes. Keep the target's content/function, NOT its painterly finish. Draw ONE squat rounded potion bottle with warm brown cork, pale cool-gray glass rim and broad flat ORANGE liquid. A single large simple pale cream SWORD silhouette on a dark brown hanging tag distinguishes DAMAGE UPGRADE. Minimal outline details and one simple shadow shape. Keep original rounded bottle silhouette and approximately 80% canvas-height coverage, square canvas, centered, true transparent background. Image 3 is the already-redrawn red companion potion. Match its exact simple bottle drawing language, cork, rim, chunky outline, tag and level of detail, while keeping this potion orange with a sword emblem.
```

### Potions/Potion_InvulnerableDurationUp.png

`transparent_background=true`

```text
Use case: style-transfer. Asset type: a production PNG sprite for an existing Unity 2D top-down game. Image 1 is the EDIT TARGET, preserve its exact semantic identity, composition, orientation, dominant colors, transparent padding, occupied silhouette size and canvas aspect ratio. Image 2 is the sole ART STYLE reference (a CC0 square ninja game character). Completely redraw the edit target into the reference's ultra-simple charming hand-drawn cartoon style. Broad smooth slightly irregular near-black outlines, small rounded chunky forms, flat matte solid colors with only one simple shadow tone, extremely sparse internal lines, readability at 32-64px. The reference's simple black outline, rounded square shapes, flat coloring and restrained drawing detail are essential. Remove painted texture, material grain, metallic rendering, glow and complex highlights from the target. Use only the requested single subject. No text, lettering, watermark, extra items, face, or eyes. Keep the target's content/function, NOT its painterly finish. Draw ONE squat rounded potion bottle with warm brown cork, pale cool-gray glass rim and broad flat BLUE liquid. A single large simple pale cream SHIELD emblem on a dark brown hanging tag distinguishes POST-HIT INVULNERABILITY DURATION UPGRADE. Minimal outline details and one simple shadow shape. Keep original rounded bottle silhouette and approximately 80% canvas-height coverage, square canvas, centered, true transparent background. Image 3 is the already-redrawn red companion potion. Match its exact simple bottle drawing language, cork, rim, chunky outline, tag and level of detail, while keeping this potion blue with a shield emblem.
```

### Potions/Potion_FireCoolDownUp.png

`transparent_background=true`

```text
Use case: style-transfer. Asset type: a production PNG sprite for an existing Unity 2D top-down game. Image 1 is the EDIT TARGET, preserve its exact semantic identity, composition, orientation, dominant colors, transparent padding, occupied silhouette size and canvas aspect ratio. Image 2 is the sole ART STYLE reference (a CC0 square ninja game character). Completely redraw the edit target into the reference's ultra-simple charming hand-drawn cartoon style. Broad smooth slightly irregular near-black outlines, small rounded chunky forms, flat matte solid colors with only one simple shadow tone, extremely sparse internal lines, readability at 32-64px. The reference's simple black outline, rounded square shapes, flat coloring and restrained drawing detail are essential. Remove painted texture, material grain, metallic rendering, glow and complex highlights from the target. Use only the requested single subject. No text, lettering, watermark, extra items, face, or eyes. Keep the target's content/function, NOT its painterly finish. Draw ONE squat rounded potion bottle with warm brown cork, pale cool-gray glass rim and broad flat PURPLE liquid. A single large simple pale cream HOURGLASS silhouette on a dark brown hanging tag distinguishes FIRE COOLDOWN UPGRADE. Minimal outline details and one simple shadow shape. Keep original rounded bottle silhouette and approximately 80% canvas-height coverage, square canvas, centered, true transparent background. Image 3 is the already-redrawn red companion potion. Match its exact simple bottle drawing language, cork, rim, chunky outline, tag and level of detail, while keeping this potion purple with an hourglass emblem.
```

### Potions/Potion_RestoreHealth.png

`transparent_background=true`

```text
Use case: style-transfer. Asset type: a production PNG sprite for an existing Unity 2D top-down game. Image 1 is the EDIT TARGET, preserve its exact semantic identity, composition, orientation, dominant colors, transparent padding, occupied silhouette size and canvas aspect ratio. Image 2 is the sole ART STYLE reference (a CC0 square ninja game character). Completely redraw the edit target into the reference's ultra-simple charming hand-drawn cartoon style. Broad smooth slightly irregular near-black outlines, small rounded chunky forms, flat matte solid colors with only one simple shadow tone, extremely sparse internal lines, readability at 32-64px. The reference's simple black outline, rounded square shapes, flat coloring and restrained drawing detail are essential. Remove painted texture, material grain, metallic rendering, glow and complex highlights from the target. Use only the requested single subject. No text, lettering, watermark, extra items, face, or eyes. Keep the target's content/function, NOT its painterly finish. Draw ONE small tall straight-sided cylindrical potion bottle with softly rounded corners, warm brown cork, pale cool-gray glass rim and broad flat PINK liquid. A single large simple pale cream PLUS/CROSS emblem on a dark brown hanging tag distinguishes INSTANT HEALTH RESTORATION. Preserve the target narrower taller bottle silhouette, different from the squat round upgrade potions. Minimal outline details and one simple shadow shape. Approximately 80% canvas-height coverage, square canvas, centered, true transparent background. No heart. Image 3 is the already-redrawn red companion potion. Match its exact simple drawing language, cork, rim, chunky outline, tag and level of detail, while keeping this potion pink with a plus emblem and a distinctly narrow cylindrical bottle.
```

### Ammo/Ammo_Restore.png

`transparent_background=true`

```text
Use case: style-transfer. Asset type: a production PNG sprite for an existing Unity 2D top-down game. Image 1 is the EDIT TARGET, preserve its exact semantic identity, composition, orientation, dominant colors, transparent padding, occupied silhouette size and canvas aspect ratio. Image 2 is the sole ART STYLE reference (a CC0 square ninja game character). Completely redraw the edit target into the reference's ultra-simple charming hand-drawn cartoon style. Broad smooth slightly irregular near-black outlines, small rounded chunky forms, flat matte solid colors with only one simple shadow tone, extremely sparse internal lines, readability at 32-64px. The reference's simple black outline, rounded square shapes, flat coloring and restrained drawing detail are essential. Remove painted texture, material grain, metallic rendering, glow and complex highlights from the target. Use only the requested single subject. No text, lettering, watermark, extra items, face, or eyes. Keep the target's content/function, NOT its painterly finish. Draw ONE squat round TEAL ammunition drawstring pouch with dark brown base and a simple tan tied cord. THREE short chunky gold-and-gray cartridges visible in its opening. ONE large pale cream CIRCULAR REFILL ARROW on its front, extremely readable small. True transparent background, square canvas, isolated centered compact round silhouette approximately 80% canvas-height coverage. Very sparse seams, simple flat colors, no metallic reflections. No health cross or upward arrow. Image 3 is an already-redrawn companion pickup. Match its simple chunky ink contour, broad flat colors and very limited shading.
```

### Ammo/Ammo_CapacityUp.png

`transparent_background=true`

```text
Use case: style-transfer. Asset type: a production PNG sprite for an existing Unity 2D top-down game. Image 1 is the EDIT TARGET, preserve its exact semantic identity, composition, orientation, dominant colors, transparent padding, occupied silhouette size and canvas aspect ratio. Image 2 is the sole ART STYLE reference (a CC0 square ninja game character). Completely redraw the edit target into the reference's ultra-simple charming hand-drawn cartoon style. Broad smooth slightly irregular near-black outlines, small rounded chunky forms, flat matte solid colors with only one simple shadow tone, extremely sparse internal lines, readability at 32-64px. The reference's simple black outline, rounded square shapes, flat coloring and restrained drawing detail are essential. Remove painted texture, material grain, metallic rendering, glow and complex highlights from the target. Use only the requested single subject. No text, lettering, watermark, extra items, face, or eyes. Keep the target's content/function, NOT its painterly finish. Draw ONE WIDE rounded-rectangular PURPLE ammunition satchel with TWO clearly stacked expanding compartments, a small dark brown handle, two simple dark brown straps. FIVE short chunky gold-and-gray cartridges visible in the top. ONE large pale cream UPWARD ARROW centered on its front, extremely readable small. True transparent background, square canvas, isolated centered wide boxy silhouette approximately 80% canvas-height coverage. Sparse seams, simple flat colors, no metallic reflections. Distinguish from a round teal refill bag. No circular arrow or health cross. Image 3 is the already-redrawn companion teal ammo refill pouch. Match its thick rounded ink contour, simple cartridges, cream symbol and flat color language, while keeping this capacity bag purple, wider, twin-compartment, with FIVE cartridges and an UPWARD ARROW.
```

