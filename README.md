# Maui Eats - Locally Owned Restaurant Map

A React web app that displays locally owned restaurants on the island of Maui on Google Maps. Works in any browser (including iOS Safari) and can be wrapped as a native iOS/Android app with Capacitor.

## Features

- **Interactive Google Map** centered on Maui with restaurant pins
- **Restaurant profiles** with swipeable food image carousel
- **View Menu** button opens the restaurant's menu
- **Get Directions** links to Google Maps navigation
- **Call** and **Visit Website** actions
- **Responsive** mobile-first design optimized for iOS Safari
- **PWA** support — add to home screen for app-like experience
- **Capacitor** ready — wrap as a native iOS/Android app

## Quick Start

```bash
# 1. Install dependencies
npm install

# 2. Add your Google Maps API key
cp .env.example .env
# Edit .env and add your key

# 3. Run the dev server
npm run dev

# 4. Open http://localhost:3000 in your browser
```

## Google Maps API Key

1. Go to [Google Cloud Console](https://console.cloud.google.com/)
2. Create a project and enable **Maps JavaScript API**
3. Create an API key under **Credentials**
4. Add it to your `.env` file:
   ```
   VITE_GOOGLE_MAPS_API_KEY=AIzaSy...
   ```

> The app works without an API key too — it falls back to a scrollable restaurant list.

## Build for Production

```bash
npm run build    # outputs to dist/
npm run preview  # preview the production build
```

## Wrap as Native App (iOS / Android)

```bash
npm install @capacitor/core @capacitor/cli
npx cap init
npm run build
npx cap add ios      # or: npx cap add android
npx cap open ios     # opens in Xcode
```

## Restaurants Included

12 locally owned Maui restaurants:

| Restaurant | Location | Cuisine |
|---|---|---|
| Mama's Fish House | Paia | Hawaiian Seafood |
| Tin Roof Maui | Kahului | Local Plate Lunch |
| Leoda's Kitchen & Pie Shop | Olowalu | Comfort / Bakery |
| Hali'imaile General Store | Makawao | Hawaiian Regional |
| Sam Sato's | Wailuku | Japanese-Hawaiian |
| Grandma's Coffee House | Kula | Cafe / Breakfast |
| Paia Fish Market | Paia | Seafood |
| Ululani's Hawaiian Shave Ice | Lahaina | Shave Ice |
| Nuka | Haiku | Japanese / Sushi |
| T. Komoda Store & Bakery | Makawao | Bakery |
| Kula Bistro | Kula | Italian-Hawaiian |
| Da Kitchen | Kahului | Hawaiian Plate Lunch |

## Tech Stack

- **React 19** with React Router
- **Vite** for fast builds
- **@react-google-maps/api** for Google Maps
- **Swiper** for the image carousel
- **Capacitor** for native app wrapping (optional)
