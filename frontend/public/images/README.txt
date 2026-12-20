Place game thumbnail images in this folder.

Required file names:

    gta-san-andreas.jpg   -> GTA San Andreas (id 1)
    gta-v.jpg             -> GTA V (id 2)
    gta-vice-city.jpg     -> GTA Vice City (id 3)

They are served from the site root, for example:

    /images/gta-v.jpg

After adding a NEW image file, restart the Angular dev server so it registers
the new public asset.

To add another game, add an entry to:
    frontend/src/app/utils/game-cover.ts

    GAME_COVER_IMAGES[gameId] = '/images/file-name.jpg';
