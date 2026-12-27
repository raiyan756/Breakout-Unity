# Breakout · World models

37 models from six Kenney packages. The included files in [Licenses](Licenses) carry each package's notice. Each package specifies [CC0](https://creativecommons.org/publicdomain/zero/1.0/). The character rig and clips already in the project retain their existing notices.

## [Nature Kit 2.1](https://kenney.nl/assets/nature-kit)

[License](Licenses/nature-kit.txt)

`tree_palmDetailedTall`, `tree_palmDetailedShort`, `tree_pineTallA_detailed`, `tree_pineRoundC`, `tree_oak`, `tree_detailed_dark`, `grass_leafsLarge`, `plant_bushDetailed`, `flower_purpleA`, `grass_large`, `rock_largeA`, `stone_tallB`, `cactus_tall`, `cactus_short`, `tent_detailedOpen`, `log_stackLarge`

## [City Kit Industrial 2.0](https://kenney.nl/assets/city-kit-industrial)

[License](Licenses/city-kit-industrial.txt)

`water-tower`, `detail-tank`, `chimney-medium`, `solar-panel-landscape`, `building-p`

## [City Kit Commercial 2.1](https://kenney.nl/assets/city-kit-commercial)

[License](Licenses/city-kit-commercial.txt)

`building-skyscraper-a`, `building-skyscraper-b`, `building-skyscraper-d`, `detail-parasol-a`, `building-d`

## [City Kit Roads 2.2](https://kenney.nl/assets/city-kit-roads)

[License](Licenses/city-kit-roads.txt)

`light-curved`, `traffic-light`, `construction-barrier`

## [Car Kit 3.1](https://kenney.nl/assets/car-kit)

[License](Licenses/car-kit.txt)

`truck`, `suv`, `taxi`

## [Watercraft Kit 2.1](https://kenney.nl/assets/watercraft-kit)

[License](Licenses/watercraft-kit.txt)

`boat-speed-a`, `boat-speed-d`, `ship-cargo-a`, `buoy-flag`, `boat-tug-a`

## Import

The offline converter reads the OBJ positions, face indices and material assignments. It samples each kit's palette at the supplied UV coordinates where applicable. It stores normalized vertex positions, colors, ambient shading and indices in a single WorldModels.bytes resource. The Unity runtime caches the meshes and reconstructs normals. The scale and heading at each placement match the scene. The source packages are outside the Android player.

To regenerate, extract each package at its original version under the folder names in the license links, without the .txt extension. Run Prepare.ps1 from this directory with the parent folder of the six packages and a destination file as arguments. Node.js and Windows PowerShell or PowerShell on Windows are required.
