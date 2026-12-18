# Art notes: the Nasa frontier, c. 1035

This camp is a composite on the northern edge of Khorasan, not a reconstruction of Nishapur or a surveyed site. Preserve the existing felt households. Treat the contrast between watered ground, gravel, dry grazing and the mountain front as the visual signature. The broader landscape reference is the frontier belt of Nasa, Abivard and Farava near the Kopet Dagh; [Bosworth, *Farāva*](https://www.iranicaonline.org/articles/farava/) describes its relationship to the mountains and desert. The creek, hill shapes, household arrangement and palette are invented.

| Subject | Historical anchor | Art decision and limit |
|---|---|---|
| Mounted archers | [Bosworth, *Army in Islamic Iran*](https://www.iranicaonline.org/articles/army-ii/) describes mobile Turkmen mounted archers. | Give the archer a distinct curved bow and separate quiver silhouette. Three archers in this five-person party is a playtest choice, not a historical ratio. |
| Riders’ clothing | [Bayhaqi’s account of Tughril at Nishapur](https://ganjoor.net/beyhaghi/tarikh/jeld9/sh6) describes a coat, head wrap and felt boots for a named leader in 1038. [Bosworth on court appearance](https://www.iranicaonline.org/articles/courts-and-courtiers-iii/) discusses Tughril’s bow and arrows. | Use belted, overlapping coats, boots and varied headwear rather than five matching uniforms. Do not present the leader’s outfit as normal dress for every household. Dyes and individual costumes here are artistic choices. |
| Swords and fittings | [Excavated sword from Nishapur, The Met](https://www.metmuseum.org/art/collection/search/449855), **9th century**, and [local belt fitting](https://www.metmuseum.org/art/collection/search/449960), **10th–11th century**. | The earlier sword is a reference for contrasting metal and scabbard surfaces, not a model attributable to the 1035 party. Retainers have readable swords, crossguards and scabbards; no claim of a single Seljuk pattern. |

All meshes are original stylized game assets. No museum images or third-party models are included. These are visual and geographic references, not evidence of this exact camp, troop composition or equipment set.

## Regional map relief

The regional map's terrain is real elevation, not drawn. `Tools/build_relief.py` downloads [Mapzen Terrain Tiles from the AWS Open Data registry](https://registry.opendata.aws/terrain-tiles/) (a blend of SRTM, GMTED2010 and ETOPO1), samples longitude 38–68°E and latitude 29.5–43°N on a 350 × 196 grid, and writes `Assets/WarsOfTheNomads/Campaign/UI/Resources/KhorasanRelief.bytes`. Run `python3 Tools/build_relief.py` to rebuild it; it needs only the Python standard library and network access.

Ground colour comes from the same script: it samples [NASA Blue Marble Next Generation imagery from NASA GIBS](https://gibs.earthdata.nasa.gov/) for the same area, so deserts, salt flats, steppe and the Caspian forests have their real colours. Cells that read as dense green get small tree markers; these mark woodland in general, not surveyed forest.

The relief and the colours are modern: today's irrigation, reservoirs and dried lakes are in the image. Shorelines, rivers and the Caspian's level differed in the 11th century, and the map does not show them. City markers use the modern coordinates of the medieval sites. The camp's pasture, meadow and market are game places set near Nasa, not located sites. Realm borders and their sources are described in [realms-1035.md](realms-1035.md).
