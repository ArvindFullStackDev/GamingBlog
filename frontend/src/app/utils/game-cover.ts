import { CheatGame } from '../models/gaming.models';

/**
 * Per-game thumbnail overrides.
 *
 * Drop the image in `public/images/` and reference it from the site root,
 * e.g. `public/images/gta-san-andreas.jpg` -> `/images/gta-san-andreas.jpg`.
 */
const GAME_COVER_IMAGES: Record<number, string> = {
  1: '/images/gta-san-andreas.jpg', // GTA San Andreas
  2: '/images/gta-v.jpg',           // GTA V
  3: '/images/gta-vice-city.jpg'    // GTA Vice City
};

/** True when the game has a custom thumbnail image. */
export function hasCoverImage(game: Pick<CheatGame, 'id'>): boolean {
  return Boolean(GAME_COVER_IMAGES[game.id]);
}

/** Returns a CSS `background` value: custom image when available, otherwise the seed gradient. */
export function coverBackground(game: Pick<CheatGame, 'id' | 'coverGradient'>): string {
  const image = GAME_COVER_IMAGES[game.id];
  return image
    ? `url('${image}') center / cover no-repeat, ${game.coverGradient}`
    : game.coverGradient;
}
